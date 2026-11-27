# Performance lab — methodology

How to measure the Before/After performance claims in this repository (example [18](18-modern-performance.md))
without fooling yourself.

## 1. Always Release, never the debugger

```powershell
cd examples/dotnet
dotnet run -c Release --project benchmarks/CleanCode.Benchmarks -- --filter "*Ex18*"
```

- Debug builds disable JIT optimisations; numbers are meaningless.
- Don't run from the IDE with the debugger attached; close heavy apps; plug the laptop in.
- BenchmarkDotNet refuses or warns on non-optimised builds — read the warnings.

### .NET 11 and BenchmarkDotNet 0.15.8

At the time of writing, BenchmarkDotNet 0.15.8 does not recognise the .NET 11 runtime moniker; the default
out-of-process toolchain fails with `GetRuntimeVersion not implemented for NotRecognized`. Add `--inProcess`:

```powershell
dotnet run -c Release --project benchmarks/CleanCode.Benchmarks -- --filter "*Ex18*" --job short --inProcess
```

In-process runs share the host process (less isolation). Upgrade BenchmarkDotNet when a version with .NET 11
support ships, and drop the flag.

## 2. Pick the job deliberately

| Job | Command line | Iterations | Use it for |
|---|---|---|---|
| **ShortRun** | `--job short` | 1 launch, 3 warm-up, 3 measured | Sanity check while developing; demos; "is the effect even there?" |
| **Default** | *(no `--job`)* | Auto-tuned until results are statistically stable (often 15–100 iterations, several launches) | Any number you will publish, put on a slide as a claim, or use to justify a change |
| Medium/Long | `--job medium` / `--job long` | More launches/iterations | Small effects (< 10%), noisy machines |

A ShortRun result is **indicative only**: its 99.9% confidence interval ("Error" column) is often as large as the mean.

## 3. Always measure memory

Every benchmark class here has `[MemoryDiagnoser]`. It adds:

- `Allocated` — managed bytes allocated per operation. **Deterministic**, the most reliable column in a short run.
- `Gen0/Gen1/Gen2` — collections per 1000 operations. Allocation pressure becomes GC time under load.

Many modern .NET improvements (spans, `stackalloc`, `string.Create`, pre-sized collections) primarily remove
allocations; their *time* benefit may be invisible in a micro-benchmark and only show up as fewer GCs in production.

## 4. How to read a result table

- **Mean** — average time per operation. Compare it together with **Error** (half of the 99.9% CI) and **StdDev**.
  If `Mean ± Error` ranges of Before and After overlap, you have **not** shown a difference.
- **Ratio** — relative to the `[Benchmark(Baseline = true)]` method *in the same group*. Classes with several
  comparisons use `[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]` so each category has its own baseline.
- **Alloc Ratio** — same idea for memory.
- **Params** (e.g. `Lines = 10 / 1000`) — check how the effect scales. Quadratic behaviour (string concatenation in a
  loop) only becomes dramatic with size.
- Read the **warnings** BenchmarkDotNet prints (bimodal distributions, outliers, too-short iterations).

## 5. Record the environment

Always publish results together with what BenchmarkDotNet prints at the top of the summary:

- BenchmarkDotNet version, OS + build, CPU model, cores, **runtime version** (exact, e.g. `.NET 11.0.0 (11.0.26.53018)`),
  JIT/ISA (e.g. `X64 RyuJIT x86-64-v3`), GC mode, job and toolchain.
- Anything unusual: laptop on battery, thermal throttling, other workloads, in-process toolchain.

The exported `*-report-github.md` files (in `BenchmarkDotNet.Artifacts/results/`, or the folder given with `--artifacts`)
already contain this header; paste them unedited.

## 6. Don't extrapolate

- A micro-benchmark measures **one operation in isolation, hot in cache**. It says nothing about end-to-end latency,
  where I/O (database, network, serialization) usually dominates by orders of magnitude.
- Results don't transfer between CPUs, OSes, runtime versions or data shapes (a 10-entry table ≠ a 10,000-entry table).
- "3× faster" on 40 ns is 80 ns saved. Multiply by real call counts before deciding it matters.
- Profile first (dotnet-trace, dotnet-counters, Visual Studio profiler, PerfView), benchmark second, optimise third — and
  keep the benchmark in the repo so the claim stays verifiable.

## 7. Separate expressiveness from performance

Several modern C# features are about **readability**, not speed: collection expressions (`[with(capacity: n)]`),
switch expressions, list patterns, records. Some APIs are about **speed/allocations**: `Span<T>`, `stackalloc`,
`string.Create`, `FrozenDictionary`, `StringBuilder`. When a change mixes both, say which part brings which benefit,
and only claim the performance part with a measurement.

## 8. Behaviour first

Every optimised "After" method has a unit test asserting the same output as "Before"
([`tests/CleanCode.Tests/Ex18_ModernPerformanceTests.cs`](../tests/CleanCode.Tests/Ex18_ModernPerformanceTests.cs)).
A faster wrong answer is not an optimisation.

## Results

See [benchmarks-results.md](benchmarks-results.md) (ShortRun — indicative only).
