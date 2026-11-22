using BenchmarkDotNet.Attributes;
using Benchmarks.Common;
using CVRPTW;

namespace Benchmarks.Cases;

[SimpleJob(warmupCount: 0, iterationCount: 3, invocationCount: 1)]
public class RoadMatrixThreadsBenchmark : BenchmarkBase
{
    private RoadMatrixPoint[] _points = null!;
    private RoadMatrixCalculator _calculator = null!;

    [Params("Kyiv")]
    public string Area { get; set; } = "";

    [Params(1000)]
    public int PointsCount { get; set; }

    [Params(1, 2, 4, 8, 16)]
    public int Threads { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _points = RoadBenchmarkData.GeneratePoints(Area, PointsCount);
        _calculator = new RoadMatrixCalculator(RoadBenchmarkData.Graph, RoadBenchmarkData.ComponentIndex) { MaxDegreeOfParallelism = Threads };
    }

    [Benchmark]
    public RoadDistanceMatrix MatrixM2() => _calculator.Calculate(_points);
}
