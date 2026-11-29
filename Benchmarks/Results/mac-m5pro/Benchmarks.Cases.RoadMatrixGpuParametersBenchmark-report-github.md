```

BenchmarkDotNet v0.15.8, macOS Tahoe 26.6.2 (25G83) [Darwin 25.6.0]
Apple M5 Pro, 1 CPU, 18 logical and 18 physical cores
.NET SDK 10.0.301
  [Host]     : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a
  Job-FEWCWF : .NET 10.0.9 (10.0.9, 10.0.926.27113), Arm64 RyuJIT armv8.0-a

InvocationCount=1  IterationCount=3  UnrollFactor=1  
WarmupCount=1  

```
| Method    | Case        | BatchSize | DeltaMeters | Mean      | Error    | StdDev   | Rank | Gen0      | Allocated |
|---------- |------------ |---------- |------------ |----------:|---------:|---------:|-----:|----------:|----------:|
| GpuMatrix | Kyiv:1000   | 64        | 8000        |   2.576 s | 0.6488 s | 0.0356 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 64        | 2000        |   2.840 s | 0.6400 s | 0.0351 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 128       | 2000        |   3.194 s | 0.0688 s | 0.0038 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 128       | 8000        |   3.273 s | 0.5855 s | 0.0321 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 16        | 0           |   3.663 s | 0.0554 s | 0.0030 s |    1 | 1000.0000 |  67.92 MB |
| GpuMatrix | Kyiv:1000   | 64        | 32000       |   3.837 s | 0.7237 s | 0.0397 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 16        | 32000       |   3.907 s | 0.5627 s | 0.0308 s |    1 | 1000.0000 |  67.92 MB |
| GpuMatrix | Kyiv:1000   | 64        | 0           |   3.964 s | 0.6724 s | 0.0369 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 16        | 8000        |   4.067 s | 0.6324 s | 0.0347 s |    1 | 1000.0000 |  67.92 MB |
| GpuMatrix | Kyiv:1000   | 128       | 0           |   4.323 s | 0.5391 s | 0.0296 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 128       | 32000       |   4.472 s | 0.7309 s | 0.0401 s |    1 | 1000.0000 |  67.89 MB |
| GpuMatrix | Kyiv:1000   | 16        | 2000        |   6.033 s | 0.8523 s | 0.0467 s |    2 | 1000.0000 |  67.92 MB |
| GpuMatrix | Ukraine:100 | 64        | 2000        |   7.190 s | 0.0958 s | 0.0053 s |    2 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 128       | 2000        |   7.460 s | 0.1107 s | 0.0061 s |    2 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 64        | 8000        |   7.745 s | 0.1142 s | 0.0063 s |    2 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 16        | 8000        |   9.094 s | 0.2768 s | 0.0152 s |    2 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 128       | 8000        |   9.395 s | 0.1633 s | 0.0090 s |    2 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 16        | 32000       |  11.600 s | 0.9611 s | 0.0527 s |    3 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 16        | 2000        |  11.884 s | 0.2914 s | 0.0160 s |    3 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 64        | 32000       |  14.883 s | 0.2168 s | 0.0119 s |    4 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 128       | 32000       |  18.543 s | 0.2470 s | 0.0135 s |    5 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 128       | 0           |  97.706 s | 1.0941 s | 0.0600 s |    6 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 64        | 0           | 117.905 s | 0.3625 s | 0.0199 s |    7 |         - | 197.02 MB |
| GpuMatrix | Ukraine:100 | 16        | 0           | 206.416 s | 2.1355 s | 0.1171 s |    8 |         - | 197.02 MB |
