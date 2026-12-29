# bilalfayez-C2-Shipments-and-Exams-Assignment
Assignment repo for assignment/1-21 ([C2] Shipments and Exams Assignment)

## BenchmarkDotNet Results

```text
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10253)
Intel Core i7-8850H CPU 2.60GHz (Max: 2.59GHz) (Coffee Lake), 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 9.0.23 (9.0.23, 9.0.2326.52216), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 9.0.23 (9.0.23, 9.0.2326.52216), X64 RyuJIT x86-64-v3
```

| Method              | Lines | Mean           | Error        | StdDev       | Median         | Ratio | RatioSD | Gen0       | Gen1       | Gen2      | Allocated   | Alloc Ratio |
|-------------------- |------ |---------------:|-------------:|-------------:|---------------:|------:|--------:|-----------:|-----------:|----------:|------------:|------------:|
| StringConcat        | 10    |       454.8 ns |      9.06 ns |     14.63 ns |       451.6 ns |  1.00 |    0.04 |     1.4534 |     0.0005 |         - |     6.68 KB |        1.00 |
| Builder             | 10    |       365.9 ns |      7.51 ns |     22.13 ns |       358.5 ns |  0.81 |    0.05 |     0.7477 |     0.0048 |         - |     3.44 KB |        0.51 |
| BuilderWithCapacity | 10    |       173.4 ns |      3.54 ns |      5.18 ns |       172.1 ns |  0.38 |    0.02 |     0.5305 |     0.0024 |         - |     2.44 KB |        0.36 |
| StringConcat        | 100   |    38,370.9 ns |    718.82 ns |    672.38 ns |    38,286.4 ns |  1.00 |    0.02 |   129.2725 |     3.5400 |         - |   594.14 KB |        1.00 |
| Builder             | 100   |     1,985.8 ns |     39.27 ns |     45.23 ns |     1,976.7 ns |  0.05 |    0.00 |     5.8479 |     0.3052 |         - |    26.88 KB |        0.05 |
| BuilderWithCapacity | 100   |     1,550.8 ns |     31.03 ns |     46.44 ns |     1,542.3 ns |  0.04 |    0.00 |     5.1136 |     0.1144 |         - |    23.53 KB |        0.04 |
| StringConcat        | 1000  | 5,781,251.1 ns | 66,063.14 ns | 58,563.26 ns | 5,784,588.3 ns |  1.00 |    0.01 | 15367.1875 | 10367.1875 | 9367.1875 | 58678.85 KB |       1.000 |
| Builder             | 1000  |    90,487.6 ns |  1,695.18 ns |  2,968.97 ns |    89,122.8 ns |  0.02 |    0.00 |    36.9873 |    36.9873 |   36.9873 |   241.11 KB |       0.004 |
| BuilderWithCapacity | 1000  |    68,298.8 ns |    727.06 ns |    680.10 ns |    68,190.6 ns |  0.01 |    0.00 |    73.9746 |    73.9746 |   73.9746 |   234.49 KB |       0.004 |

## Ranking Tables

### 10 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1|C (BuilderWithCapacity)|173.4 ns|2.44 KB|0.5305|0.0024|0|
|2|B (Builder)|365.9 ns|3.44 KB|0.7477|0.0048|0|
|3|A (StringConcat)|454.8 ns|6.68 KB|1.4534|0.0005|0|

### 100 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1|C (BuilderWithCapacity)|1,550.8 ns|23.53 KB|5.1136|0.1144|0|
|2|B (Builder)|1,985.8 ns|26.88 KB|5.8479|0.3052|0|
|3|A (StringConcat)|38,370.9 ns|594.14 KB|129.2725|3.5400|0|

### 1000 lines

|Rank|Way|Time|Memory|Gen0|Gen1|Gen2|
|----|---|----|------|----|----|----|
|1|C (BuilderWithCapacity)|68,298.8 ns|234.49 KB|73.9746|73.9746|73.9746|
|2|B (Builder)|90,487.6 ns|241.11 KB|36.9873|36.9873|36.9873|
|3|A (StringConcat)|5,781,251.1 ns|58,678.85 KB|15367.1875|10367.1875|9367.1875|

### Winners

|Lines|Fastest|Least memory|Least GC|
|-----|-------|------------|--------|
|10|C (BuilderWithCapacity)|C (BuilderWithCapacity)|C (BuilderWithCapacity)|
|100|C (BuilderWithCapacity)|C (BuilderWithCapacity)|C (BuilderWithCapacity)|
|1000|C (BuilderWithCapacity)|C (BuilderWithCapacity)|B (Builder)|

## Answers

1. **With 1000 lines, which way is the fastest, and how many times faster than A?**
   Way **C (`BuilderWithCapacity`)** is the fastest at **68,298.8 ns** (~68.3 us), compared to **5,781,251.1 ns** (~5.78 ms) for Way A (`StringConcat`). That makes C about **84.6 times faster** than A (`5,781,251.1 / 68,298.8 ≈ 84.65`).

2. **Which way uses the most memory and gives the GC the most work? Why?**
   Way **A (`StringConcat`)** uses the most memory and puts the heaviest load on the GC across every size. At 1000 lines it allocates **58,678.85 KB** (~57.3 MB) per operation and triggers **15,367.19 Gen0**, **10,367.19 Gen1**, and **9,367.19 Gen2** collections per 1000 operations. This happens because `string` is immutable in C#: every `+=` creates a brand-new string and copies all previous characters into it, leading to O(n²) memory allocations and copying. Once the intermediate strings pass 85 KB, they also land on the Large Object Heap (LOH), triggering heavy Gen2 collections.

3. **What is the difference between B and C? Why?**
   Both use `StringBuilder`, so both avoid copying the whole string on every line. The difference is how their internal buffers are allocated:
   - **B (`Builder`)** starts with the default small capacity (16 chars) and allocates additional chunks as needed.
   - **C (`BuilderWithCapacity`)** allocates one buffer upfront with the full expected size (`60 * Lines` chars), so it avoids resizing/chunk chaining and finishes faster (**173.4 ns vs 365.9 ns** at 10 lines, **1,550.8 ns vs 1,985.8 ns** at 100 lines, and **68,298.8 ns vs 90,487.6 ns** at 1000 lines) with slightly less total memory (**234.49 KB vs 241.11 KB** at 1000 lines).
   - At 1000 lines, C actually had more GC collections than B (**73.97 vs 36.99** Gen0/Gen1/Gen2) because its single 60,000-char buffer (~120 KB) exceeds the 85 KB LOH threshold, so C creates two LOH objects per call (the buffer and the final string), whereas B keeps its internal chunks under the LOH threshold and only puts the final string on the LOH.

4. **Which way will you use in task 09?**
   I will use **Way B (`StringBuilder` without fixed capacity)** in Task 09, because in Task 09 we do not know upfront how many shipments the employee will enter during the day. `StringBuilder` already avoids the massive memory and speed penalty of string concatenation (cutting allocations at 1000 lines from 58,678.85 KB down to 241.11 KB and running ~63.9x faster than A) while growing smoothly without guessing the final size.
