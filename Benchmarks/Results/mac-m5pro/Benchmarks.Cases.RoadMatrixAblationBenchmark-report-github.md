```

BenchmarkDotNet v0.15.8, macOS Tahoe 26.6.2 (25G83) [Darwin 25.6.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a
  Job-TLOIIC : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=0  

```
| Method               | Area    | PointsCount | Mean        | Error       | StdDev    | Ratio | RatioSD | Rank | Gen0      | Gen1      | Allocated | Alloc Ratio |
|--------------------- |-------- |------------ |------------:|------------:|----------:|------:|--------:|-----:|----------:|----------:|----------:|------------:|
| WithoutMainComponent | Kyiv    | 100         |    397.4 ms |    132.3 ms |   7.25 ms |  0.99 |    0.02 |    1 |         - |         - |   1.53 GB |        1.00 |
| AllOptimizations     | Kyiv    | 100         |    400.8 ms |    140.4 ms |   7.69 ms |  1.00 |    0.02 |    1 |         - |         - |   1.53 GB |        1.00 |
| WithoutEarlyStop     | Kyiv    | 100         |  6,601.1 ms |    365.2 ms |  20.02 ms | 16.48 |    0.28 |    2 |         - |         - |   1.53 GB |        1.00 |
|                      |         |             |             |             |           |       |         |      |           |           |           |             |
| AllOptimizations     | Kyiv    | 500         |  1,687.6 ms |    451.0 ms |  24.72 ms |  1.00 |    0.02 |    1 | 1000.0000 |         - |   1.62 GB |        1.00 |
| WithoutMainComponent | Kyiv    | 500         | 28,866.5 ms |  3,710.6 ms | 203.39 ms | 17.11 |    0.24 |    2 | 1000.0000 |         - |   1.63 GB |        1.00 |
| WithoutEarlyStop     | Kyiv    | 500         | 29,617.9 ms |  6,050.0 ms | 331.62 ms | 17.55 |    0.28 |    2 | 1000.0000 |         - |   1.63 GB |        1.00 |
|                      |         |             |             |             |           |       |         |      |           |           |           |             |
| AllOptimizations     | Kyiv    | 1000        |  2,845.0 ms |    237.9 ms |  13.04 ms |  1.00 |    0.01 |    1 | 3000.0000 | 1000.0000 |   1.57 GB |        1.00 |
| WithoutEarlyStop     | Kyiv    | 1000        | 50,662.0 ms | 10,180.4 ms | 558.02 ms | 17.81 |    0.18 |    2 | 3000.0000 | 1000.0000 |   1.66 GB |        1.06 |
| WithoutMainComponent | Kyiv    | 1000        | 51,484.0 ms |  8,527.6 ms | 467.43 ms | 18.10 |    0.16 |    2 | 3000.0000 | 1000.0000 |   1.66 GB |        1.06 |
|                      |         |             |             |             |           |       |         |      |           |           |           |             |
| AllOptimizations     | Ukraine | 100         |  6,454.7 ms |    487.7 ms |  26.73 ms |  1.00 |    0.01 |    1 |         - |         - |   1.53 GB |        1.00 |
| WithoutMainComponent | Ukraine | 100         |  6,470.5 ms |  3,756.8 ms | 205.92 ms |  1.00 |    0.03 |    1 |         - |         - |   1.53 GB |        1.00 |
| WithoutEarlyStop     | Ukraine | 100         |  6,523.4 ms |    581.2 ms |  31.86 ms |  1.01 |    0.01 |    1 |         - |         - |   1.53 GB |        1.00 |
|                      |         |             |             |             |           |       |         |      |           |           |           |             |
| WithoutMainComponent | Ukraine | 500         | 26,851.7 ms |  9,809.7 ms | 537.70 ms |  0.99 |    0.02 |    1 | 1000.0000 |         - |   1.54 GB |        0.95 |
| WithoutEarlyStop     | Ukraine | 500         | 27,116.6 ms |  3,812.4 ms | 208.97 ms |  1.00 |    0.01 |    1 | 1000.0000 |         - |   1.63 GB |        1.00 |
| AllOptimizations     | Ukraine | 500         | 27,226.8 ms |  3,590.6 ms | 196.81 ms |  1.00 |    0.01 |    1 | 1000.0000 |         - |   1.63 GB |        1.00 |
|                      |         |             |             |             |           |       |         |      |           |           |           |             |
| WithoutMainComponent | Ukraine | 1000        | 43,488.7 ms |  1,111.0 ms |  60.90 ms |  0.97 |    0.00 |    1 | 3000.0000 | 1000.0000 |   1.66 GB |        1.00 |
| WithoutEarlyStop     | Ukraine | 1000        | 44,802.6 ms |    464.4 ms |  25.46 ms |  1.00 |    0.00 |    1 | 3000.0000 | 1000.0000 |   1.74 GB |        1.05 |
| AllOptimizations     | Ukraine | 1000        | 44,848.5 ms |  1,140.9 ms |  62.54 ms |  1.00 |    0.00 |    1 | 3000.0000 | 1000.0000 |   1.66 GB |        1.00 |
