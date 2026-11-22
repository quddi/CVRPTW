using BenchmarkDotNet.Attributes;
using Benchmarks.Common;
using CVRPTW;
using DistanceMatrixComputing.Roads;

namespace Benchmarks.Cases;

[SimpleJob(warmupCount: 1, iterationCount: 3, invocationCount: 1)]
public class RoadMatrixGpuBenchmark : BenchmarkBase
{
    private RoadMatrixPoint[] _points = null!;
    private RoadMatrixCalculator _cpu = null!;
    private GpuRoadMatrixCalculator _nearFar = null!;
    private GpuRoadMatrixCalculator _bellmanFord = null!;
    private GpuRoadMatrixCalculator _fullGraph = null!;

    [Params("Kyiv", "Ukraine")]
    public string Area { get; set; } = "";

    [Params(100, 500, 1000)]
    public int PointsCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var graph = RoadBenchmarkData.Graph;
        var index = RoadBenchmarkData.ComponentIndex;

        _points = RoadBenchmarkData.GeneratePoints(Area, PointsCount);
        _cpu = new RoadMatrixCalculator(graph, index);
        _nearFar = new GpuRoadMatrixCalculator(graph, index);
        _bellmanFord = new GpuRoadMatrixCalculator(graph, index) { DeltaMeters = 0 };
        _fullGraph = new GpuRoadMatrixCalculator(graph, index) { RestrictToBoundingBox = false };

        var expected = _cpu.Calculate(_points);
        RoadBenchmarkData.PrintComparison($"{_nearFar.DeviceName}, near-far", expected, _nearFar.Calculate(_points));
        Console.WriteLine($"// {_nearFar.LastRun}");
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _nearFar.Dispose();
        _bellmanFord.Dispose();
        _fullGraph.Dispose();
    }

    [Benchmark(Baseline = true)]
    public RoadDistanceMatrix CpuDijkstra() => _cpu.Calculate(_points);

    [Benchmark]
    public RoadDistanceMatrix GpuNearFar() => _nearFar.Calculate(_points);

    [Benchmark]
    public RoadDistanceMatrix GpuBellmanFord() => _bellmanFord.Calculate(_points);

    [Benchmark]
    public RoadDistanceMatrix GpuNearFarWholeGraph() => _fullGraph.Calculate(_points);
}
