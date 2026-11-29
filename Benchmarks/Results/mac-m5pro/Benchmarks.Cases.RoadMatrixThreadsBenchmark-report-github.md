```

BenchmarkDotNet v0.15.8, macOS Tahoe 26.6.2 (25G83) [Darwin 25.6.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a
  Job-TLOIIC : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=0  

```
| Method   | Area | PointsCount | Threads | Mean     | Error    | StdDev   | Rank | Gen0      | Gen1      | Allocated  |
|--------- |----- |------------ |-------- |---------:|---------:|---------:|-----:|----------:|----------:|-----------:|
| MatrixM2 | Kyiv | 1000        | 16      |  2.762 s | 1.6988 s | 0.0931 s |    1 | 3000.0000 | 1000.0000 | 1430.67 MB |
| MatrixM2 | Kyiv | 1000        | 8       |  4.576 s | 1.7664 s | 0.0968 s |    2 | 3000.0000 | 1000.0000 |  734.74 MB |
| MatrixM2 | Kyiv | 1000        | 4       |  8.195 s | 0.7020 s | 0.0385 s |    3 | 2000.0000 | 1000.0000 |  386.78 MB |
| MatrixM2 | Kyiv | 1000        | 2       | 15.894 s | 0.3958 s | 0.0217 s |    4 | 2000.0000 | 1000.0000 |  299.79 MB |
| MatrixM2 | Kyiv | 1000        | 1       | 29.966 s | 4.2524 s | 0.2331 s |    5 | 2000.0000 | 1000.0000 |   125.8 MB |
