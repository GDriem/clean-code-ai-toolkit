# Benchmark results — Example 18 (ShortRun job — indicative only)

> **ShortRun job — indicative only.** 3 warm-up + 3 measured iterations, 1 launch, in-process toolchain.
> Error bars are wide. These numbers come from **one laptop on one day**; do not quote them as general truths.
> Re-run on your machine before drawing conclusions. Methodology: [performance-lab.md](performance-lab.md).

## How these numbers were produced

```powershell
cd examples/dotnet
dotnet run -c Release --project benchmarks/CleanCode.Benchmarks -- --filter "*Ex18*" --job short --inProcess
```

`--inProcess` was required: BenchmarkDotNet 0.15.8 does not yet recognise the .NET 11 runtime moniker and its
default (out-of-process, CsProj) toolchain fails during validation with
`System.NotImplementedException: GetRuntimeVersion not implemented for NotRecognized`.
The in-process emit toolchain runs the benchmarks inside the host process, which is slightly less isolated.
A newer BenchmarkDotNet release with .NET 11 support should remove the need for the flag.

## Environment (as printed by BenchmarkDotNet)

```
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
Intel Core i5-9300H CPU 2.40GHz, 1 CPU, 8 logical and 4 physical cores
.NET SDK 11.0.100
  [Host] : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
GC=Concurrent Workstation
Job=ShortRun  Toolchain=InProcessEmitToolchain  IterationCount=3  LaunchCount=1  WarmupCount=3
```

BenchmarkDotNet switched the Windows power plan to *High performance* for the run. Laptop on AC power;
other processes (IDE, another build) were running, which adds noise.

## Results

### CSV export — string concatenation vs `StringBuilder` (`Ex18CsvExportBenchmarks`)

| Method                     | Lines | Mean         | Error        | StdDev     | Ratio | RatioSD | Gen0      | Gen1    | Allocated   | Alloc Ratio |
|--------------------------- |------ |-------------:|-------------:|-----------:|------:|--------:|----------:|--------:|------------:|------------:|
| Before_StringConcatenation | 10    |     2.811 μs |     2.269 μs |  0.1244 μs |  1.00 |    0.05 |    1.1253 |       - |      4.6 KB |        1.00 |
| After_StringBuilder        | 10    |     1.864 μs |     1.648 μs |  0.0903 μs |  0.66 |    0.04 |    0.3471 |       - |     1.43 KB |        0.31 |
| Before_StringConcatenation | 1000  | 2,257.343 μs | 1,599.502 μs | 87.6741 μs |  1.00 |    0.05 | 5765.6250 | 11.7188 | 23656.74 KB |       1.000 |
| After_StringBuilder        | 1000  |   181.637 μs |    80.131 μs |  4.3922 μs |  0.08 |    0.00 |   30.2734 |  5.8594 |   125.89 KB |       0.005 |

### Order reference — format and parse (`Ex18OrderReferenceBenchmarks`)

| Method             | Categories | Mean      | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------- |----------- |----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| Before_Format      | Format     | 28.551 ns | 19.216 ns | 1.0533 ns |  1.00 |    0.05 | 0.0306 |     128 B |        1.00 |
| After_Format       | Format     | 40.718 ns | 89.544 ns | 4.9082 ns |  1.43 |    0.16 | 0.0134 |      56 B |        0.44 |
| Before_Parse_Split | Parse      | 64.699 ns |  9.826 ns | 0.5386 ns |  1.00 |    0.01 | 0.0362 |     152 B |        1.00 |
| After_Parse_Span   | Parse      |  9.812 ns |  4.143 ns | 0.2271 ns |  0.15 |    0.00 |      - |         - |        0.00 |

### Tax-rate lookup — `Dictionary` vs `FrozenDictionary` (`Ex18TaxLookupBenchmarks`, per lookup)

| Method                 | Mean     | Error    | StdDev   | Ratio | Allocated | Alloc Ratio |
|----------------------- |---------:|---------:|---------:|------:|----------:|------------:|
| Before_Dictionary      | 15.60 ns | 1.561 ns | 0.086 ns |  1.00 |         - |          NA |
| After_FrozenDictionary | 12.11 ns | 2.316 ns | 0.127 ns |  0.78 |         - |          NA |

### LINQ vs loop, and list growth vs `with(capacity:)` (`Ex18LoopAndCollectionBenchmarks`)

| Method                  | Categories | Lines | Mean       | Error      | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------ |----------- |------ |-----------:|-----------:|---------:|------:|--------:|-------:|----------:|------------:|
| Before_List_Growing     | List       | 100   |   674.0 ns | 1,772.1 ns | 97.13 ns |  1.01 |    0.17 | 0.5236 |    2192 B |        1.00 |
| After_List_WithCapacity | List       | 100   |   333.2 ns |   466.7 ns | 25.58 ns |  0.50 |    0.07 | 0.2046 |     856 B |        0.39 |
| Before_Sum_Linq         | Sum        | 100   | 1,286.5 ns |   373.7 ns | 20.49 ns |  1.00 |    0.02 | 0.0114 |      48 B |        1.00 |
| After_Sum_Loop          | Sum        | 100   | 1,009.3 ns | 1,253.7 ns | 68.72 ns |  0.78 |    0.05 |      - |         - |        0.00 |

## Reading these results honestly

- **Allocations are the robust signal.** `Allocated` is deterministic per operation and identical across both runs
  we did; `Mean` moved a lot between them.
- **CSV export:** the clearest win, and it grows with input size (quadratic copying in the concatenation loop:
  23.6 MB vs 126 KB allocated for 1000 lines).
- **Parsing with spans:** zero allocations and clearly faster than `Split`.
- **Formatting with `stackalloc`:** allocates 56% less (only the final string), but was **not faster** in this run, and
  the error bar (±89 ns) is larger than the mean. Fewer allocations ≠ faster per call; it matters when GC pressure
  matters. Treat as "no time win measured".
- **`FrozenDictionary`:** faster lookups in this run (0.78), but an earlier ShortRun of the same code gave
  17.39 ns vs 16.18 ns (0.93) with an overlapping error bar. Small, noisy gain on a 10-entry table; build cost is not
  included (it is higher than `Dictionary`'s).
- **LINQ vs loop:** the loop removes the 48 B iterator/delegate allocation; the time difference (0.78) is within a very
  wide error band. Keep LINQ unless a profiler says this exact line is hot.
- **`with(capacity:)`:** fewer allocations (no regrowth). The *syntax* is expressiveness; the gain comes from pre-sizing,
  which `new List<T>(capacity)` always offered.

## Not measured

Database, network, JSON serialization, end-to-end request latency. In a real order API those dominate by orders of
magnitude; none of the micro-optimisations above would be visible there without a profiler pointing at them.
