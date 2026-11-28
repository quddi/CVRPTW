```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22621.4317/22H2/2022Update/SunValley2)
AMD Ryzen 9 5900HS with Radeon Graphics 3.30GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.203
  [Host]     : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3
  Job-FEWCWF : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=1  

```
| Method               | Area    | PointsCount | Mean         | Error        | StdDev      | Ratio | RatioSD | Rank | Gen0      | Gen1      | Allocated     | Alloc Ratio |
|--------------------- |-------- |------------ |-------------:|-------------:|------------:|------:|--------:|-----:|----------:|----------:|--------------:|------------:|
| GpuNearFar           | Kyiv    | 100         |     453.4 ms |    142.12 ms |     7.79 ms |  0.64 |    0.01 |    1 |         - |         - |   38456.54 KB |       0.027 |
| CpuDijkstra          | Kyiv    | 100         |     709.8 ms |     22.78 ms |     1.25 ms |  1.00 |    0.00 |    2 |         - |         - | 1425721.84 KB |       1.000 |
| GpuBellmanFord       | Kyiv    | 100         |     754.4 ms |     42.98 ms |     2.36 ms |  1.06 |    0.00 |    2 |         - |         - |   38452.01 KB |       0.027 |
| GpuNearFarWholeGraph | Kyiv    | 100         |   5,066.8 ms |    149.21 ms |     8.18 ms |  7.14 |    0.01 |    3 |         - |         - |     481.39 KB |       0.000 |
|                      |         |             |              |              |             |       |         |      |           |           |               |             |
| GpuNearFar           | Kyiv    | 500         |   1,961.1 ms |     86.95 ms |     4.77 ms |  0.70 |    0.01 |    1 |         - |         - |   46235.82 KB |       0.032 |
| CpuDijkstra          | Kyiv    | 500         |   2,807.0 ms |  1,168.89 ms |    64.07 ms |  1.00 |    0.03 |    2 | 1000.0000 |         - | 1435420.95 KB |       1.000 |
| GpuBellmanFord       | Kyiv    | 500         |   3,083.5 ms |     99.94 ms |     5.48 ms |  1.10 |    0.02 |    2 |         - |         - |   46217.23 KB |       0.032 |
| GpuNearFarWholeGraph | Kyiv    | 500         |  23,790.2 ms |    833.57 ms |    45.69 ms |  8.48 |    0.17 |    3 |         - |         - |    8680.18 KB |       0.006 |
|                      |         |             |              |              |             |       |         |      |           |           |               |             |
| GpuNearFar           | Kyiv    | 1000        |   3,812.6 ms |    103.98 ms |     5.70 ms |  0.70 |    0.00 |    1 | 1000.0000 |         - |   69646.68 KB |        0.05 |
| CpuDijkstra          | Kyiv    | 1000        |   5,469.8 ms |    674.52 ms |    36.97 ms |  1.00 |    0.01 |    2 | 3000.0000 | 1000.0000 |  1465009.1 KB |        1.00 |
| GpuBellmanFord       | Kyiv    | 1000        |   6,029.0 ms |    271.39 ms |    14.88 ms |  1.10 |    0.01 |    2 | 1000.0000 |         - |   69594.27 KB |        0.05 |
| GpuNearFarWholeGraph | Kyiv    | 1000        |  47,384.7 ms |  2,881.39 ms |   157.94 ms |  8.66 |    0.06 |    3 | 1000.0000 |         - |   32649.68 KB |        0.02 |
|                      |         |             |              |              |             |       |         |      |           |           |               |             |
| GpuNearFarWholeGraph | Ukraine | 100         |   8,604.3 ms |    345.14 ms |    18.92 ms |  0.77 |    0.00 |    1 |         - |         - |      630.5 KB |       0.000 |
| GpuNearFar           | Ukraine | 100         |   8,889.8 ms |  1,531.82 ms |    83.96 ms |  0.80 |    0.01 |    1 |         - |         - |   201989.1 KB |       0.142 |
| CpuDijkstra          | Ukraine | 100         |  11,165.0 ms |    344.51 ms |    18.88 ms |  1.00 |    0.00 |    2 |         - |         - | 1427144.91 KB |       1.000 |
| GpuBellmanFord       | Ukraine | 100         | 112,760.9 ms |  6,907.15 ms |   378.60 ms | 10.10 |    0.03 |    3 |         - |         - |  201812.21 KB |       0.141 |
|                      |         |             |              |              |             |       |         |      |           |           |               |             |
| GpuNearFarWholeGraph | Ukraine | 500         |  42,622.7 ms |    438.64 ms |    24.04 ms |  0.96 |    0.00 |    1 |         - |         - |    9366.73 KB |       0.007 |
| GpuNearFar           | Ukraine | 500         |  42,894.2 ms |    836.78 ms |    45.87 ms |  0.96 |    0.00 |    1 |         - |         - |  210744.24 KB |       0.147 |
| CpuDijkstra          | Ukraine | 500         |  44,572.0 ms |  2,652.04 ms |   145.37 ms |  1.00 |    0.00 |    1 | 1000.0000 |         - | 1437734.71 KB |       1.000 |
| GpuBellmanFord       | Ukraine | 500         | 456,774.4 ms | 11,632.22 ms |   637.60 ms | 10.25 |    0.03 |    2 |         - |         - |  209720.23 KB |       0.146 |
|                      |         |             |              |              |             |       |         |      |           |           |               |             |
| GpuNearFar           | Ukraine | 1000        |  84,198.0 ms |  1,048.70 ms |    57.48 ms |  0.93 |    0.01 |    1 | 1000.0000 |         - |   235723.7 KB |        0.16 |
| GpuNearFarWholeGraph | Ukraine | 1000        |  84,715.3 ms |  3,670.11 ms |   201.17 ms |  0.94 |    0.01 |    1 | 1000.0000 |         - |   34323.54 KB |        0.02 |
| CpuDijkstra          | Ukraine | 1000        |  90,380.7 ms | 21,006.25 ms | 1,151.42 ms |  1.00 |    0.02 |    1 | 3000.0000 | 1000.0000 |    1467826 KB |        1.00 |
| GpuBellmanFord       | Ukraine | 1000        | 913,763.2 ms |  7,938.15 ms |   435.12 ms | 10.11 |    0.11 |    2 | 1000.0000 |         - |  233691.33 KB |        0.16 |
