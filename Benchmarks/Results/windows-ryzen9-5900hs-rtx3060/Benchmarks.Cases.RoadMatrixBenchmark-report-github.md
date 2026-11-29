```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22621.4317/22H2/2022Update/SunValley2)
AMD Ryzen 9 5900HS with Radeon Graphics 3.30GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.203
  [Host]     : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3
  Job-TLOIIC : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=0  

```
| Method   | Area    | PointsCount | Mean        | Error       | StdDev    | Rank | Gen0      | Gen1      | Allocated  |
|--------- |-------- |------------ |------------:|------------:|----------:|-----:|----------:|----------:|-----------:|
| PathsM3  | Kyiv    | 100         |    296.4 ms |    204.4 ms |  11.21 ms |    1 |         - |         - |    2.06 MB |
| PathsM3  | Kyiv    | 500         |    408.1 ms |    244.8 ms |  13.42 ms |    2 |         - |         - |    5.17 MB |
| PathsM3  | Kyiv    | 1000        |    494.0 ms |    394.9 ms |  21.64 ms |    3 |         - |         - |    7.57 MB |
| MatrixM2 | Kyiv    | 100         |    722.3 ms |    193.7 ms |  10.62 ms |    4 |         - |         - | 1392.31 MB |
| PathsM3  | Ukraine | 100         |  2,606.0 ms |    821.0 ms |  45.00 ms |    5 | 1000.0000 |         - |   10.98 MB |
| MatrixM2 | Kyiv    | 500         |  2,626.7 ms |    683.0 ms |  37.44 ms |    5 | 1000.0000 |         - | 1401.78 MB |
| PathsM3  | Ukraine | 500         |  4,222.6 ms |    844.6 ms |  46.29 ms |    6 | 3000.0000 |         - |   29.46 MB |
| PathsM3  | Ukraine | 1000        |  5,052.4 ms |    473.8 ms |  25.97 ms |    6 | 5000.0000 |         - |   46.86 MB |
| MatrixM2 | Kyiv    | 1000        |  5,422.2 ms |    416.1 ms |  22.81 ms |    6 | 3000.0000 | 1000.0000 | 1430.67 MB |
| MatrixM2 | Ukraine | 100         | 10,873.8 ms |  1,959.3 ms | 107.40 ms |    7 |         - |         - |  1393.7 MB |
| MatrixM2 | Ukraine | 500         | 44,453.3 ms | 16,434.0 ms | 900.81 ms |    8 | 1000.0000 |         - | 1491.09 MB |
| MatrixM2 | Ukraine | 1000        | 89,361.0 ms | 11,169.0 ms | 612.21 ms |    9 | 3000.0000 | 1000.0000 | 1520.48 MB |
