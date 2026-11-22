using BenchmarkDotNet.Attributes;
using Benchmarks.Common;
using CVRPTW;
using DistanceMatrixComputing.Roads;

namespace Benchmarks.Cases;

[SimpleJob(warmupCount: 1, iterationCount: 3, invocationCount: 1)]
public class RoadMatrixGpuParametersBenchmark : BenchmarkBase
{
    private RoadMatrixPoint[] _points = null!;
    private GpuRoadMatrixCalculator _calculator = null!;

    [Params("Kyiv:1000", "Ukraine:100")]
    public string Case { get; set; } = "";

    [Params(16, 64, 128)]
    public int BatchSize { get; set; }

    [Params(0f, 2000f, 8000f, 32000f)]
    public float DeltaMeters { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var parts = Case.Split(':');

        _points = RoadBenchmarkData.GeneratePoints(parts[0], int.Parse(parts[1]));
        _calculator = new GpuRoadMatrixCalculator(RoadBenchmarkData.Graph, RoadBenchmarkData.ComponentIndex)
        {
            MaxBatchSize = BatchSize,
            DeltaMeters = DeltaMeters
        };
    }

    [GlobalCleanup]
    public void Cleanup() => _calculator.Dispose();

    [Benchmark]
    public RoadDistanceMatrix GpuMatrix() => _calculator.Calculate(_points);
}
