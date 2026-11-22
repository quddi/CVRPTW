using CVRPTW;
using ILGPU;
using ILGPU.Runtime;
using ILGPU.Runtime.Cuda;
using ILGPU.Runtime.OpenCL;
using static DistanceMatrixComputing.Roads.RoadGraphKernelConstants;

namespace DistanceMatrixComputing.Roads;

internal sealed class IlgpuRoadGraphBackend : IRoadGraphBackend
{
    private readonly Context _context;
    private readonly Accelerator _accelerator;
    private readonly int _gridThreads;

    private readonly Action<Index1D, ArrayView<uint>, int, int> _fill;

    private readonly Action<Index1D, ArrayView<uint>, ArrayView<uint>, ArrayView<int>, ArrayView<int>,
        ArrayView<int>, ArrayView<int>, ArrayView<float>, int> _seed;

    private readonly Action<Index1D, ArrayView<int>, ArrayView<int>, ArrayView<float>, ArrayView<uint>, ArrayView<uint>,
        ArrayView<uint>, ArrayView<int>, ArrayView<int>, ArrayView<int>, ArrayView<uint>, ArrayView<int>, int, int, int> _relax;

    private readonly Action<Index1D, ArrayView<int>, int, float> _control;

    private readonly Action<Index1D, ArrayView<int>, ArrayView<uint>, ArrayView<int>, ArrayView<uint>, ArrayView<int>, int, int> _move;

    private readonly Action<Index1D, ArrayView<uint>, ArrayView<int>, ArrayView<float>, int> _gather;

    private MemoryBuffer1D<int, Stride1D.Dense>? _offsets, _targets, _list0, _list1, _farList, _state;
    private MemoryBuffer1D<float, Stride1D.Dense>? _weights;
    private MemoryBuffer1D<uint, Stride1D.Dense>? _dist, _flags0, _flags1, _farFlags;
    private int _vertexCount = -1;

    public IlgpuRoadGraphBackend(bool preferCpu = false)
    {
        _context = Context.Create(builder => builder.AllAccelerators().Optimize(OptimizationLevel.O2));
        _accelerator = SelectDevice(_context, preferCpu).CreateAccelerator(_context);
        _gridThreads = _accelerator.AcceleratorType == AcceleratorType.CPU ? CpuGridThreads : GpuGridThreads;

        _fill = _accelerator.LoadAutoGroupedStreamKernel<Index1D, ArrayView<uint>, int, int>(FillKernel);
        _seed = _accelerator.LoadAutoGroupedStreamKernel<Index1D, ArrayView<uint>, ArrayView<uint>, ArrayView<int>, ArrayView<int>,
            ArrayView<int>, ArrayView<int>, ArrayView<float>, int>(SeedKernel);
        _relax = _accelerator.LoadAutoGroupedStreamKernel<Index1D, ArrayView<int>, ArrayView<int>, ArrayView<float>, ArrayView<uint>,
            ArrayView<uint>, ArrayView<uint>, ArrayView<int>, ArrayView<int>, ArrayView<int>, ArrayView<uint>, ArrayView<int>,
            int, int, int>(RelaxKernel);
        _control = _accelerator.LoadAutoGroupedStreamKernel<Index1D, ArrayView<int>, int, float>(ControlKernel);
        _move = _accelerator.LoadAutoGroupedStreamKernel<Index1D, ArrayView<int>, ArrayView<uint>, ArrayView<int>, ArrayView<uint>,
            ArrayView<int>, int, int>(MoveKernel);
        _gather = _accelerator.LoadAutoGroupedStreamKernel<Index1D, ArrayView<uint>, ArrayView<int>, ArrayView<float>, int>(GatherKernel);
    }

    public string DeviceName => $"{_accelerator.Name} ({_accelerator.AcceleratorType})";

    public long MemoryBudgetBytes => _accelerator.AcceleratorType == AcceleratorType.CPU ? 4L << 30 : _accelerator.MemorySize / 2;

    private static Device SelectDevice(Context context, bool preferCpu)
    {
        if (preferCpu) return context.GetPreferredDevice(preferCPU: true);

        var cuda = context.GetCudaDevices();
        if (cuda.Count > 0) return cuda[0];

        var openCl = context.GetCLDevices();
        if (openCl.Count > 0) return openCl[0];

        return context.GetPreferredDevice(preferCPU: false);
    }

    public void Upload(RoadSubgraph graph, int maxBatch)
    {
        ReleaseGraph();

        var count = Math.Max(graph.VertexCount, 1);

        _offsets = _accelerator.Allocate1D(graph.Offsets);
        _targets = _accelerator.Allocate1D(graph.Targets.Length == 0 ? new int[1] : graph.Targets);
        _weights = _accelerator.Allocate1D(graph.Weights.Length == 0 ? new float[1] : graph.Weights);
        _dist = _accelerator.Allocate1D<uint>((long)count * maxBatch);
        _flags0 = _accelerator.Allocate1D<uint>(count);
        _flags1 = _accelerator.Allocate1D<uint>(count);
        _farFlags = _accelerator.Allocate1D<uint>(count);
        _list0 = _accelerator.Allocate1D<int>(count);
        _list1 = _accelerator.Allocate1D<int>(count);
        _farList = _accelerator.Allocate1D<int>(count);
        _state = _accelerator.Allocate1D<int>(StateLength);

        _flags0.MemSetToZero();
        _flags1.MemSetToZero();
        _farFlags.MemSetToZero();
        _accelerator.Synchronize();

        _vertexCount = graph.VertexCount;
    }

    public float[] Run(int batch, float delta, int[] seedVertices, int[] seedSlots, float[] seedValues, int[] gatherVertices,
        out int iterations, out long processed)
    {
        if (_vertexCount < 0) throw new InvalidOperationException("Graph is not uploaded.");

        var dist = _dist!.View;
        var state = _state!;
        var host = new int[StateLength];
        host[StateThreshold] = InitialThreshold(delta);
        state.CopyFromCPU(host);

        _fill(_gridThreads, dist, _vertexCount * batch, _gridThreads);

        if (seedVertices.Length > 0)
        {
            using var seedVertexBuffer = _accelerator.Allocate1D(seedVertices);
            using var seedSlotBuffer = _accelerator.Allocate1D(seedSlots);
            using var seedValueBuffer = _accelerator.Allocate1D(seedValues);

            _seed(seedVertices.Length, dist, _flags0!.View, _list0!.View, state.View,
                seedVertexBuffer.View, seedSlotBuffer.View, seedValueBuffer.View, batch);
            _accelerator.Synchronize();
        }

        iterations = 0;
        processed = 0;

        while (true)
        {
            for (var slot = 0; slot < ChunkIterations; slot++)
            {
                var even = slot % 2 == 0;
                var nextFlags = (even ? _flags1 : _flags0)!.View;
                var nextList = (even ? _list1 : _list0)!.View;

                _relax(_gridThreads, _offsets!.View, _targets!.View, _weights!.View, dist,
                    (even ? _flags0 : _flags1)!.View, nextFlags, (even ? _list0 : _list1)!.View, nextList,
                    state.View, _farFlags!.View, _farList!.View, slot, batch, _gridThreads);

                if (delta <= 0) continue;

                _control(1, state.View, slot, delta);
                _move(_gridThreads, state.View, _farFlags.View, _farList.View, nextFlags, nextList, slot, _gridThreads);
            }

            _accelerator.Synchronize();
            state.CopyToCPU(host);

            var empty = Array.IndexOf(host, 0, 0, ChunkIterations + 1);
            for (var i = 0; i < (empty >= 0 ? empty : ChunkIterations); i++) processed += host[i];

            if (empty >= 0)
            {
                iterations += empty;
                break;
            }

            iterations += ChunkIterations;

            var carried = host[ChunkIterations];
            Array.Clear(host, 0, ChunkIterations + 1);
            host[0] = carried;
            state.CopyFromCPU(host);
        }

        var outputLength = gatherVertices.Length * batch;
        if (outputLength == 0) return [];

        using var gatherBuffer = _accelerator.Allocate1D(gatherVertices);
        using var outputBuffer = _accelerator.Allocate1D<float>(outputLength);

        _gather(outputLength, dist, gatherBuffer.View, outputBuffer.View, batch);
        _accelerator.Synchronize();

        return outputBuffer.GetAsArray1D();
    }

    private static void FillKernel(Index1D index, ArrayView<uint> dist, int total, int grid)
    {
        for (var i = index.X; i < total; i += grid) dist[i] = InfinityBits;
    }

    private static void SeedKernel(Index1D index, ArrayView<uint> dist, ArrayView<uint> flags, ArrayView<int> list, ArrayView<int> state,
        ArrayView<int> seedVertices, ArrayView<int> seedSlots, ArrayView<float> seedValues, int batch)
    {
        var v = seedVertices[index];
        Atomic.Min(ref dist[v * batch + seedSlots[index]], Interop.FloatAsInt(seedValues[index]));

        if (Atomic.Exchange(ref flags[v], 1u) == 0u) list[Atomic.Add(ref state[0], 1)] = v;
    }

    private static void RelaxKernel(Index1D index, ArrayView<int> offsets, ArrayView<int> targets, ArrayView<float> weights,
        ArrayView<uint> dist, ArrayView<uint> curFlags, ArrayView<uint> nextFlags, ArrayView<int> curList, ArrayView<int> nextList,
        ArrayView<int> state, ArrayView<uint> farFlags, ArrayView<int> farList, int slot, int batch, int grid)
    {
        var count = state[slot];
        var threshold = Interop.IntAsFloat((uint)state[StateThreshold]);

        var total = count * batch;

        for (var k = index.X; k < total; k += grid)
        {
            var i = k / batch;
            var s = k - i * batch;
            var v = curList[i];
            if (s == 0) curFlags[v] = 0u;

            var dv = dist[v * batch + s];
            if (dv >= InfinityBits) continue;

            var d = Interop.IntAsFloat(dv);

            if (d >= threshold)
            {
                if (Atomic.Exchange(ref farFlags[v], 1u) == 0u) farList[Atomic.Add(ref state[StateFarCount], 1)] = v;
                continue;
            }

            var candidate = d + weights[v];
            var nd = Interop.FloatAsInt(candidate);
            var end = offsets[v + 1];

            for (var t = offsets[v]; t < end; t++)
            {
                var u = targets[t];
                var next = u * batch + s;

                if (nd >= dist[next]) continue;
                if (nd >= Atomic.Min(ref dist[next], nd)) continue;

                if (candidate < threshold)
                {
                    if (Atomic.Exchange(ref nextFlags[u], 1u) == 0u) nextList[Atomic.Add(ref state[slot + 1], 1)] = u;
                }
                else if (Atomic.Exchange(ref farFlags[u], 1u) == 0u)
                {
                    farList[Atomic.Add(ref state[StateFarCount], 1)] = u;
                }
            }
        }
    }

    private static void ControlKernel(Index1D index, ArrayView<int> state, int slot, float delta)
    {
        var far = state[StateFarCount];

        if (state[slot + 1] == 0 && far > 0)
        {
            state[StateThreshold] = (int)Interop.FloatAsInt(Interop.IntAsFloat((uint)state[StateThreshold]) + delta);
            state[StateMoveCount] = far;
            state[StateFarCount] = 0;
        }
        else
        {
            state[StateMoveCount] = 0;
        }
    }

    private static void MoveKernel(Index1D index, ArrayView<int> state, ArrayView<uint> farFlags, ArrayView<int> farList,
        ArrayView<uint> nextFlags, ArrayView<int> nextList, int slot, int grid)
    {
        var count = state[StateMoveCount];

        for (var i = index.X; i < count; i += grid)
        {
            var v = farList[i];
            farFlags[v] = 0u;

            if (Atomic.Exchange(ref nextFlags[v], 1u) == 0u) nextList[Atomic.Add(ref state[slot + 1], 1)] = v;
        }
    }

    private static void GatherKernel(Index1D index, ArrayView<uint> dist, ArrayView<int> vertices, ArrayView<float> output, int batch)
    {
        var g = index.X / batch;
        var s = index.X % batch;
        output[index] = Interop.IntAsFloat(dist[vertices[g] * batch + s]);
    }

    private void ReleaseGraph()
    {
        if (_vertexCount < 0) return;

        _offsets!.Dispose();
        _targets!.Dispose();
        _weights!.Dispose();
        _dist!.Dispose();
        _flags0!.Dispose();
        _flags1!.Dispose();
        _farFlags!.Dispose();
        _list0!.Dispose();
        _list1!.Dispose();
        _farList!.Dispose();
        _state!.Dispose();

        _vertexCount = -1;
    }

    public void Dispose()
    {
        ReleaseGraph();
        _accelerator.Dispose();
        _context.Dispose();
    }
}
