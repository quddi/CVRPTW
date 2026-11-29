```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22621.4317/22H2/2022Update/SunValley2)
AMD Ryzen 9 5900HS with Radeon Graphics 3.30GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.203
  [Host]     : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3
  Job-FEWCWF : .NET 10.0.7 (10.0.7, 10.0.726.21808), X64 RyuJIT x86-64-v3

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=1  

```
| Method    | Case        | BatchSize | DeltaMeters | Mean      | Error    | StdDev   | Rank | Gen0      | Allocated |
|---------- |------------ |---------- |------------ |----------:|---------:|---------:|-----:|----------:|----------:|
| GpuMatrix | Kyiv:1000   | 64        | 2000        |   3.624 s | 0.3657 s | 0.0200 s |    1 | 1000.0000 |  68.09 MB |
| GpuMatrix | Kyiv:1000   | 128       | 2000        |   3.794 s | 0.7098 s | 0.0389 s |    1 | 1000.0000 |  67.99 MB |
| GpuMatrix | Kyiv:1000   | 64        | 8000        |   3.902 s | 0.0621 s | 0.0034 s |    1 | 1000.0000 |  68.01 MB |
| GpuMatrix | Kyiv:1000   | 128       | 8000        |   4.030 s | 0.1544 s | 0.0085 s |    1 | 1000.0000 |  67.94 MB |
| GpuMatrix | Kyiv:1000   | 16        | 8000        |   4.840 s | 0.1686 s | 0.0092 s |    2 | 1000.0000 |  68.32 MB |
| GpuMatrix | Kyiv:1000   | 16        | 2000        |   5.182 s | 0.0269 s | 0.0015 s |    2 | 1000.0000 |   68.6 MB |
| GpuMatrix | Kyiv:1000   | 128       | 32000       |   5.366 s | 0.3677 s | 0.0202 s |    2 | 1000.0000 |  67.93 MB |
| GpuMatrix | Kyiv:1000   | 128       | 0           |   5.513 s | 0.1306 s | 0.0072 s |    2 | 1000.0000 |  67.92 MB |
| GpuMatrix | Kyiv:1000   | 64        | 32000       |   5.677 s | 0.2976 s | 0.0163 s |    2 | 1000.0000 |  67.98 MB |
| GpuMatrix | Kyiv:1000   | 64        | 0           |   6.146 s | 0.1098 s | 0.0060 s |    2 | 1000.0000 |  67.96 MB |
| GpuMatrix | Ukraine:100 | 64        | 2000        |   7.127 s | 0.3718 s | 0.0204 s |    2 |         - | 197.34 MB |
| GpuMatrix | Kyiv:1000   | 16        | 32000       |   8.435 s | 0.2095 s | 0.0115 s |    2 | 1000.0000 |  68.24 MB |
| GpuMatrix | Ukraine:100 | 128       | 2000        |   8.613 s | 0.2154 s | 0.0118 s |    2 |         - | 197.21 MB |
| GpuMatrix | Ukraine:100 | 64        | 8000        |   8.742 s | 0.1202 s | 0.0066 s |    2 |         - | 197.25 MB |
| GpuMatrix | Ukraine:100 | 16        | 8000        |   9.148 s | 4.1136 s | 0.2255 s |    2 |         - |  197.7 MB |
| GpuMatrix | Ukraine:100 | 16        | 2000        |   9.579 s | 2.1763 s | 0.1193 s |    2 |         - | 198.19 MB |
| GpuMatrix | Ukraine:100 | 128       | 8000        |  11.556 s | 0.0328 s | 0.0018 s |    3 |         - | 197.12 MB |
| GpuMatrix | Kyiv:1000   | 16        | 0           |  11.854 s | 0.1728 s | 0.0095 s |    3 | 1000.0000 |  68.16 MB |
| GpuMatrix | Ukraine:100 | 16        | 32000       |  15.007 s | 3.0297 s | 0.1661 s |    4 |         - |  197.4 MB |
| GpuMatrix | Ukraine:100 | 64        | 32000       |  16.915 s | 0.6382 s | 0.0350 s |    4 |         - | 197.12 MB |
| GpuMatrix | Ukraine:100 | 128       | 32000       |  22.787 s | 0.5824 s | 0.0319 s |    5 |         - |  197.1 MB |
| GpuMatrix | Ukraine:100 | 128       | 0           | 106.399 s | 3.8282 s | 0.2098 s |    6 |         - | 197.06 MB |
| GpuMatrix | Ukraine:100 | 64        | 0           | 111.727 s | 1.5638 s | 0.0857 s |    6 |         - | 197.08 MB |
| GpuMatrix | Ukraine:100 | 16        | 0           | 224.791 s | 2.6047 s | 0.1428 s |    7 |         - | 197.13 MB |
