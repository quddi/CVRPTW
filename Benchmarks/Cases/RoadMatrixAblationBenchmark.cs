using BenchmarkDotNet.Attributes;
using Benchmarks.Common;
using CVRPTW;

namespace Benchmarks.Cases;

[SimpleJob(warmupCount: 0, iterationCount: 3, invocationCount: 1)]
public class RoadMatrixAblationBenchmark : BenchmarkBase
{
    private RoadMatrixPoint[] _points = null!;
    private RoadMatrixCalculator _full = null!;
    private RoadMatrixCalculator _noEarlyStop = null!;
    private RoadMatrixCalculator _noComponent = null!;

    [Params("Kyiv", "Ukraine")]
    public string Area { get; set; } = "";

    [Params(100, 500, 1000)]
    public int PointsCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _points = RoadBenchmarkData.GeneratePoints(Area, PointsCount);
        _full = new RoadMatrixCalculator(RoadBenchmarkData.Graph, RoadBenchmarkData.ComponentIndex);
        _noEarlyStop = new RoadMatrixCalculator(RoadBenchmarkData.Graph, RoadBenchmarkData.ComponentIndex) { EarlyStop = false };
        _noComponent = new RoadMatrixCalculator(RoadBenchmarkData.Graph, RoadBenchmarkData.FullIndex);
    }

    [Benchmark(Baseline = true)]
    public RoadDistanceMatrix AllOptimizations() => _full.Calculate(_points);

    [Benchmark]
    public RoadDistanceMatrix WithoutEarlyStop() => _noEarlyStop.Calculate(_points);

    [Benchmark]
    public RoadDistanceMatrix WithoutMainComponent() => _noComponent.Calculate(_points);
}
