```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22621.4317/22H2/2022Update/SunValley2)
AMD Ryzen 9 5900HS with Radeon Graphics 3.30GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.203
  [Host]     : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3
  Job-TLOIIC : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=0  

```
| Method               | Area    | PointsCount | Mean        | Error       | StdDev      | Ratio | RatioSD | Rank | Gen0      | Gen1      | Allocated | Alloc Ratio |
|--------------------- |-------- |------------ |------------:|------------:|------------:|------:|--------:|-----:|----------:|----------:|----------:|------------:|
| WithoutMainComponent | Kyiv    | 100         |    701.7 ms |    209.8 ms |    11.50 ms |  1.00 |    0.03 |    1 |         - |         - |   1.36 GB |        1.00 |
| AllOptimizations     | Kyiv    | 100         |    704.3 ms |    429.2 ms |    23.53 ms |  1.00 |    0.04 |    1 |         - |         - |   1.36 GB |        1.00 |
| WithoutEarlyStop     | Kyiv    | 100         | 11,971.7 ms |  8,832.6 ms |   484.14 ms | 17.01 |    0.78 |    2 |         - |         - |   1.36 GB |        1.00 |
|                      |         |             |             |             |             |       |         |      |           |           |           |             |
| AllOptimizations     | Kyiv    | 500         |  2,742.0 ms |    850.6 ms |    46.62 ms |  1.00 |    0.02 |    1 | 1000.0000 |         - |   1.37 GB |        1.00 |
| WithoutEarlyStop     | Kyiv    | 500         | 45,520.5 ms |  9,399.0 ms |   515.19 ms | 16.60 |    0.29 |    2 | 1000.0000 |         - |   1.46 GB |        1.06 |
| WithoutMainComponent | Kyiv    | 500         | 46,074.9 ms |  6,038.7 ms |   331.00 ms | 16.81 |    0.27 |    2 | 1000.0000 |         - |   1.37 GB |        1.00 |
|                      |         |             |             |             |             |       |         |      |           |           |           |             |
| AllOptimizations     | Kyiv    | 1000        |  5,309.5 ms |  1,272.8 ms |    69.77 ms |  1.00 |    0.02 |    1 | 3000.0000 | 1000.0000 |    1.4 GB |        1.00 |
| WithoutMainComponent | Kyiv    | 1000        | 92,848.2 ms | 14,220.6 ms |   779.48 ms | 17.49 |    0.24 |    2 | 3000.0000 | 1000.0000 |   1.49 GB |        1.06 |
| WithoutEarlyStop     | Kyiv    | 1000        | 94,201.6 ms | 11,848.2 ms |   649.44 ms | 17.74 |    0.23 |    2 | 3000.0000 | 1000.0000 |   1.66 GB |        1.18 |
|                      |         |             |             |             |             |       |         |      |           |           |           |             |
| WithoutMainComponent | Ukraine | 100         | 10,939.3 ms |  1,869.5 ms |   102.47 ms |  0.99 |    0.01 |    1 |         - |         - |   1.36 GB |        1.00 |
| WithoutEarlyStop     | Ukraine | 100         | 10,997.5 ms |  2,547.1 ms |   139.62 ms |  1.00 |    0.01 |    1 |         - |         - |   1.36 GB |        1.00 |
| AllOptimizations     | Ukraine | 100         | 11,019.9 ms |  2,256.7 ms |   123.70 ms |  1.00 |    0.01 |    1 |         - |         - |   1.36 GB |        1.00 |
|                      |         |             |             |             |             |       |         |      |           |           |           |             |
| WithoutMainComponent | Ukraine | 500         | 42,944.4 ms |  1,341.6 ms |    73.54 ms |  0.99 |    0.01 |    1 | 1000.0000 |         - |   1.37 GB |        1.00 |
| WithoutEarlyStop     | Ukraine | 500         | 43,277.9 ms |  5,065.7 ms |   277.67 ms |  0.99 |    0.01 |    1 | 1000.0000 |         - |   1.37 GB |        1.00 |
| AllOptimizations     | Ukraine | 500         | 43,547.8 ms |  5,649.0 ms |   309.64 ms |  1.00 |    0.01 |    1 | 1000.0000 |         - |   1.37 GB |        1.00 |
|                      |         |             |             |             |             |       |         |      |           |           |           |             |
| WithoutMainComponent | Ukraine | 1000        | 87,877.9 ms | 32,080.0 ms | 1,758.42 ms |  0.99 |    0.02 |    1 | 3000.0000 | 1000.0000 |    1.4 GB |        0.94 |
| AllOptimizations     | Ukraine | 1000        | 88,983.3 ms | 21,976.3 ms | 1,204.60 ms |  1.00 |    0.02 |    1 | 3000.0000 | 1000.0000 |   1.48 GB |        1.00 |
| WithoutEarlyStop     | Ukraine | 1000        | 89,959.9 ms | 50,386.6 ms | 2,761.86 ms |  1.01 |    0.03 |    1 | 3000.0000 | 1000.0000 |   1.48 GB |        1.00 |
