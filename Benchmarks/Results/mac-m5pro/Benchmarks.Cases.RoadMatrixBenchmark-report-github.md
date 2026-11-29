```

BenchmarkDotNet v0.15.8, macOS Tahoe 26.6.2 (25G83) [Darwin 25.6.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a
  Job-TLOIIC : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=0  

```
| Method  | Area    | PointsCount | Mean       | Error     | StdDev   | Rank | Gen0      | Allocated |
|-------- |-------- |------------ |-----------:|----------:|---------:|-----:|----------:|----------:|
| PathsM3 | Kyiv    | 100         |   159.4 ms |  47.48 ms |  2.60 ms |    1 |         - |   2.06 MB |
| PathsM3 | Kyiv    | 500         |   237.7 ms | 138.72 ms |  7.60 ms |    2 |         - |   5.17 MB |
| PathsM3 | Kyiv    | 1000        |   238.5 ms | 157.38 ms |  8.63 ms |    2 |         - |   7.57 MB |
| PathsM3 | Ukraine | 100         | 1,573.7 ms | 537.99 ms | 29.49 ms |    3 | 1000.0000 |  10.98 MB |
| PathsM3 | Ukraine | 500         | 2,656.4 ms | 298.47 ms | 16.36 ms |    4 | 3000.0000 |  29.46 MB |
| PathsM3 | Ukraine | 1000        | 3,068.5 ms | 521.99 ms | 28.61 ms |    4 | 5000.0000 |  46.86 MB |
