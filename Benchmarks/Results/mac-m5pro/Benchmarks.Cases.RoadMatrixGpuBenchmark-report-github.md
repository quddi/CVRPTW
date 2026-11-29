```

BenchmarkDotNet v0.15.8, macOS Tahoe 26.6.2 (25G83) [Darwin 25.6.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a
  Job-FEWCWF : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=1  

```
| Method               | Area    | PointsCount | Mean         | Error       | StdDev    | Ratio | RatioSD | Rank | Gen0      | Gen1      | Allocated     | Alloc Ratio |
|--------------------- |-------- |------------ |-------------:|------------:|----------:|------:|--------:|-----:|----------:|----------:|--------------:|------------:|
| GpuNearFar           | Kyiv    | 100         |     286.5 ms |    25.54 ms |   1.40 ms |  0.79 |    0.00 |    1 |         - |         - |   38442.63 KB |       0.024 |
| CpuDijkstra          | Kyiv    | 100         |     360.5 ms |    15.15 ms |   0.83 ms |  1.00 |    0.00 |    2 |         - |         - | 1603879.08 KB |       1.000 |
| GpuBellmanFord       | Kyiv    | 100         |     425.8 ms |    32.55 ms |   1.78 ms |  1.18 |    0.00 |    2 |         - |         - |   38442.63 KB |       0.024 |
| GpuNearFarWholeGraph | Kyiv    | 100         |   4,069.9 ms |    38.91 ms |   2.13 ms | 11.29 |    0.02 |    3 |         - |         - |     380.18 KB |       0.000 |
|                      |         |             |              |             |           |       |         |      |           |           |               |             |
| GpuNearFar           | Kyiv    | 500         |   1,294.7 ms |    62.19 ms |   3.41 ms |  0.85 |    0.00 |    1 |         - |         - |    46187.6 KB |       0.029 |
| CpuDijkstra          | Kyiv    | 500         |   1,525.8 ms |    10.14 ms |   0.56 ms |  1.00 |    0.00 |    1 | 1000.0000 |         - | 1613577.45 KB |       1.000 |
| GpuBellmanFord       | Kyiv    | 500         |   1,999.4 ms |   120.89 ms |   6.63 ms |  1.31 |    0.00 |    2 |         - |         - |    46187.6 KB |       0.029 |
| GpuNearFarWholeGraph | Kyiv    | 500         |  19,075.8 ms |   258.52 ms |  14.17 ms | 12.50 |    0.01 |    3 |         - |         - |    8077.74 KB |       0.005 |
|                      |         |             |              |             |           |       |         |      |           |           |               |             |
| GpuNearFar           | Kyiv    | 1000        |   2,563.3 ms |    27.50 ms |   1.51 ms |  0.96 |    0.01 |    1 | 1000.0000 |         - |   69521.22 KB |        0.04 |
| CpuDijkstra          | Kyiv    | 1000        |   2,672.8 ms |   446.30 ms |  24.46 ms |  1.00 |    0.01 |    1 | 3000.0000 | 1000.0000 | 1643164.96 KB |        1.00 |
| GpuBellmanFord       | Kyiv    | 1000        |   3,936.9 ms |   315.23 ms |  17.28 ms |  1.47 |    0.01 |    2 | 1000.0000 |         - |   69521.16 KB |        0.04 |
| GpuNearFarWholeGraph | Kyiv    | 1000        |  37,856.0 ms |   262.65 ms |  14.40 ms | 14.16 |    0.11 |    3 | 1000.0000 |         - |   31381.59 KB |        0.02 |
|                      |         |             |              |             |           |       |         |      |           |           |               |             |
| CpuDijkstra          | Ukraine | 100         |   6,153.7 ms |   214.65 ms |  11.77 ms |  1.00 |    0.00 |    1 |         - |         - |  1605430.7 KB |       1.000 |
| GpuNearFarWholeGraph | Ukraine | 100         |   7,663.4 ms |    52.68 ms |   2.89 ms |  1.25 |    0.00 |    2 |         - |         - |     390.66 KB |       0.000 |
| GpuNearFar           | Ukraine | 100         |   7,740.8 ms |   186.36 ms |  10.22 ms |  1.26 |    0.00 |    2 |         - |         - |  201747.03 KB |       0.126 |
| GpuBellmanFord       | Ukraine | 100         | 118,004.4 ms | 3,155.79 ms | 172.98 ms | 19.18 |    0.04 |    3 |         - |         - |  201747.03 KB |       0.126 |
|                      |         |             |              |             |           |       |         |      |           |           |               |             |
| CpuDijkstra          | Ukraine | 500         |  26,722.3 ms | 4,224.00 ms | 231.53 ms |  1.00 |    0.01 |    1 | 1000.0000 |         - | 1616020.46 KB |       1.000 |
| GpuNearFarWholeGraph | Ukraine | 500         |  38,096.6 ms | 1,168.18 ms |  64.03 ms |  1.43 |    0.01 |    2 |         - |         - |    8188.43 KB |       0.005 |
| GpuNearFar           | Ukraine | 500         |  38,104.2 ms | 1,170.33 ms |  64.15 ms |  1.43 |    0.01 |    2 |         - |         - |  209563.55 KB |       0.130 |
| GpuBellmanFord       | Ukraine | 500         | 447,701.7 ms | 1,941.92 ms | 106.44 ms | 16.75 |    0.13 |    3 |         - |         - |  209563.55 KB |       0.130 |
|                      |         |             |              |             |           |       |         |      |           |           |               |             |
| CpuDijkstra          | Ukraine | 1000        |  44,785.6 ms | 6,422.85 ms | 352.06 ms |  1.00 |    0.01 |    1 | 3000.0000 | 1000.0000 | 1646496.12 KB |        1.00 |
| GpuNearFar           | Ukraine | 1000        |  75,193.0 ms |   770.68 ms |  42.24 ms |  1.68 |    0.01 |    2 | 1000.0000 |         - |   233362.2 KB |        0.14 |
| GpuNearFarWholeGraph | Ukraine | 1000        |  75,397.4 ms |   881.48 ms |  48.32 ms |  1.68 |    0.01 |    2 | 1000.0000 |         - |   31963.64 KB |        0.02 |
| GpuBellmanFord       | Ukraine | 1000        | 868,993.5 ms | 7,970.51 ms | 436.89 ms | 19.40 |    0.13 |    3 | 1000.0000 |         - |   233362.2 KB |        0.14 |
