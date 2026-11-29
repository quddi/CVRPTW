```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22621.4317/22H2/2022Update/SunValley2)
AMD Ryzen 9 5900HS with Radeon Graphics 3.30GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.203
  [Host]     : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3
  Job-TLOIIC : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=0  

```
| Method   | Area | PointsCount | Threads | Mean     | Error    | StdDev   | Rank | Gen0      | Gen1      | Allocated  |
|--------- |----- |------------ |-------- |---------:|---------:|---------:|-----:|----------:|----------:|-----------:|
| MatrixM2 | Kyiv | 1000        | 16      |  5.356 s |  1.232 s | 0.0675 s |    1 | 3000.0000 | 1000.0000 | 1430.67 MB |
| MatrixM2 | Kyiv | 1000        | 8       |  8.024 s |  3.741 s | 0.2051 s |    2 | 3000.0000 | 1000.0000 |  734.74 MB |
| MatrixM2 | Kyiv | 1000        | 4       | 14.120 s |  1.775 s | 0.0973 s |    3 | 3000.0000 | 1000.0000 |  560.76 MB |
| MatrixM2 | Kyiv | 1000        | 2       | 28.314 s | 11.579 s | 0.6347 s |    4 | 2000.0000 | 1000.0000 |   212.8 MB |
| MatrixM2 | Kyiv | 1000        | 1       | 56.750 s | 30.381 s | 1.6653 s |    5 | 2000.0000 | 1000.0000 |   125.8 MB |
