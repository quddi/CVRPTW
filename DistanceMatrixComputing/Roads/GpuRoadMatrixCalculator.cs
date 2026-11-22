using System.Diagnostics;
using CVRPTW;
using DistanceMatrixComputing.Gpu;

namespace DistanceMatrixComputing.Roads;

public sealed record GpuRoadMatrixRunInfo(
    string Device,
    int SubgraphVertices,
    int SubgraphTransitions,
    int BatchSize,
    int Batches,
    int Iterations,
    long ProcessedVertices,
    TimeSpan PrepareTime,
    TimeSpan UploadTime,
    TimeSpan SearchTime);

public sealed class GpuRoadMatrixCalculator : IRoadMatrixCalculator, IDisposable
{
    private const long BytesPerVertexAndSource = sizeof(uint);

    private readonly RoadMatrixCalculator _cpu;
    private readonly RoadLineGraph _graph;
    private readonly IRoadGraphBackend _backend;
    private readonly object _lock = new();

    private RoadSubgraph? _full;
    private RoadSubgraph? _uploaded;
    private int _uploadedBatch;

    public GpuRoadMatrixCalculator(RoadLineGraph graph, RoadSpatialIndex index, GpuBackend backend = GpuBackend.Auto, bool preferCpu = false)
    {
        _graph = graph;
        _cpu = new RoadMatrixCalculator(graph, index);

        if (backend == GpuBackend.Metal || backend == GpuBackend.Auto && OperatingSystem.IsMacOS() && !preferCpu)
        {
            if (!OperatingSystem.IsMacOS()) throw new PlatformNotSupportedException("Metal backend is only supported on macOS.");

            _backend = new MetalRoadGraphBackend();
            ActiveBackend = GpuBackend.Metal;
        }
        else
        {
            _backend = new IlgpuRoadGraphBackend(preferCpu);
            ActiveBackend = GpuBackend.Ilgpu;
        }
    }

    public GpuBackend ActiveBackend { get; }

    public string DeviceName => _backend.DeviceName;

    public bool RestrictToBoundingBox { get; init; } = true;

    public double MarginFraction { get; init; } = 0.25;

    public double MinMarginMeters { get; init; } = 10_000;

    public int MaxBatchSize { get; init; } = 64;

    public float DeltaMeters { get; init; } = 8_000;

    public GpuRoadMatrixRunInfo? LastRun { get; private set; }

    public RoadDistanceMatrix Calculate(IReadOnlyList<RoadMatrixPoint> points)
    {
        lock (_lock) return CalculateLocked(points);
    }

    private RoadDistanceMatrix CalculateLocked(IReadOnlyList<RoadMatrixPoint> points)
    {
        var count = points.Count;
        var network = _graph.Network;
        var values = new double?[count, count];

        if (count == 0) return RoadMatrixCalculator.CreateMatrix(points, values);

        var stopwatch = Stopwatch.StartNew();

        var positions = _cpu.SnapPoints(points);
        var subgraph = RestrictToBoundingBox
            ? RoadSubgraph.Restrict(_graph, points, positions.SelectMany(list => list.Select(position => position.Edge)), MarginFraction, MinMarginMeters)
            : _full ??= RoadSubgraph.Full(_graph);

        var budgetBatch = (int)Math.Clamp(_backend.MemoryBudgetBytes / Math.Max(BytesPerVertexAndSource * subgraph.VertexCount, 1), 1, int.MaxValue);
        var batch = Math.Min(Math.Min(MaxBatchSize, count), Math.Min(budgetBatch, int.MaxValue / Math.Max(subgraph.VertexCount, 1)));

        var gatherIndex = new Dictionary<int, int>();
        var gatherVertices = new List<int>();

        foreach (var list in positions)
        foreach (var position in list)
        {
            var local = subgraph.ToLocal(position.Edge);
            if (gatherIndex.TryAdd(local, gatherVertices.Count)) gatherVertices.Add(local);
        }

        var prepareTime = stopwatch.Elapsed;
        stopwatch.Restart();

        if (!ReferenceEquals(subgraph, _uploaded) || _uploadedBatch < batch)
        {
            _backend.Upload(subgraph, batch);
            _uploaded = subgraph;
            _uploadedBatch = batch;
        }

        var uploadTime = stopwatch.Elapsed;
        stopwatch.Restart();

        var gatherArray = gatherVertices.ToArray();
        var totalIterations = 0;
        var totalProcessed = 0L;
        var batches = 0;

        for (var first = 0; first < count; first += batch)
        {
            var size = Math.Min(batch, count - first);
            var best = new double[size][];
            var seedVertices = new List<int>();
            var seedSlots = new List<int>();
            var seedValues = new List<float>();

            for (var slot = 0; slot < size; slot++)
            {
                best[slot] = new double[count];
                Array.Fill(best[slot], double.PositiveInfinity);

                var currentSlot = slot;
                _cpu.SeedSource(positions[first + slot], positions, best[slot], (vertex, value) =>
                {
                    var local = subgraph.ToLocal(vertex);
                    if (local < 0) return;

                    seedVertices.Add(local);
                    seedSlots.Add(currentSlot);
                    seedValues.Add((float)value);
                });
            }

            var gathered = _backend.Run(size, DeltaMeters, seedVertices.ToArray(), seedSlots.ToArray(), seedValues.ToArray(), gatherArray, out var iterations, out var processed);
            totalIterations += iterations;
            totalProcessed += processed;
            batches++;

            for (var slot = 0; slot < size; slot++)
            {
                for (var target = 0; target < count; target++)
                {
                    foreach (var position in positions[target])
                    {
                        var distance = gathered[gatherIndex[subgraph.ToLocal(position.Edge)] * size + slot];
                        if (float.IsPositiveInfinity(distance)) continue;

                        best[slot][target] = Math.Min(best[slot][target], distance + position.Fraction * network.EdgeLength[position.Edge]);
                    }

                    values[first + slot, target] = double.IsPositiveInfinity(best[slot][target]) ? null : best[slot][target];
                }
            }
        }

        LastRun = new GpuRoadMatrixRunInfo(DeviceName, subgraph.VertexCount, subgraph.TransitionCount, batch, batches, totalIterations, totalProcessed,
            prepareTime, uploadTime, stopwatch.Elapsed);

        return RoadMatrixCalculator.CreateMatrix(points, values);
    }

    public void Dispose() => _backend.Dispose();
}
