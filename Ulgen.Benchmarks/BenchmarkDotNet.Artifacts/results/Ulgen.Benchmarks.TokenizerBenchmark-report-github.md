```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
AMD Ryzen 7 5700X 3.40GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.101
  [Host]     : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v3


```
| Method                   | Mean       | Error    | StdDev   | Ratio | RatioSD | Gen0     | Gen1     | Gen2    | Allocated | Alloc Ratio |
|------------------------- |-----------:|---------:|---------:|------:|--------:|---------:|---------:|--------:|----------:|------------:|
| FastTokenizer_NGrams     |   657.1 μs |  6.96 μs |  6.51 μs |  0.29 |    0.01 |        - |        - |       - |         - |        0.00 |
| StandardSplit_WithNGrams | 2,270.5 μs | 44.05 μs | 65.93 μs |  1.00 |    0.04 | 363.2813 | 175.7813 | 85.9375 | 6204602 B |        1.00 |
