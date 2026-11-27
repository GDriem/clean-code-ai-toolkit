# .NET performance

Open this file before making any change justified by performance. Default stance: write clear
code; optimize only a measured bottleneck; keep the optimization only if it measurably helps.

## 1. Workflow

1. **State the hypothesis** with a metric: "Parsing allocates 2 strings per line; using spans will
   reduce allocations and p95 latency of the import endpoint."
2. **Find the bottleneck** with production telemetry (OpenTelemetry metrics/traces), then local
   profiling: `dotnet-counters` (GC, thread pool, exceptions), `dotnet-trace` (CPU, events),
   `dotnet-gcdump`/`dotnet-dump` (memory), Visual Studio/Rider profilers.
3. **Benchmark the micro-level change** with BenchmarkDotNet; **load-test** the macro-level effect
   (e.g. a load-testing tool against a Release build).
4. **Compare against a baseline** in the same environment; report means, error/stddev and
   allocations, not a single run.
5. **Keep or revert.** If the gain is within noise or not user-visible, prefer the simpler code.

## 2. BenchmarkDotNet essentials

```csharp
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<SplitBenchmarks>();

[MemoryDiagnoser]
public class SplitBenchmarks
{
    private const string Line = "2026-11-27;ORD-42;199.90;EUR";

    [Benchmark(Baseline = true)]
    public decimal ThirdFieldWithSplit() =>
        decimal.Parse(Line.Split(';')[2], CultureInfo.InvariantCulture);

    [Benchmark]
    public decimal ThirdFieldWithSpan()
    {
        ReadOnlySpan<char> rest = Line;
        for (int i = 0; i < 2; i++) rest = rest[(rest.IndexOf(';') + 1)..];
        return decimal.Parse(rest[..rest.IndexOf(';')], CultureInfo.InvariantCulture);
    }
}
```

Both methods must do the same work (here: find and parse the third field); otherwise the
comparison is meaningless.

- Run in **Release**, without a debugger: `dotnet run -c Release`.
- Use `[MemoryDiagnoser]`; allocations often matter more than nanoseconds.
- Mark a `Baseline`; use `[Params]` for realistic input sizes.
- Return results or consume them so the JIT cannot eliminate the work.
- Benchmark on the target runtime(s) (`[SimpleJob(RuntimeMoniker…)]`) when multi-targeting.
- Do not publish numbers from a laptop as universal truths; state hardware and runtime.

## 3. Expressiveness is not performance

Newer syntax (records, collection expressions, pattern matching, primary constructors, LINQ) is
chosen for clarity. It may be equally fast, faster or slower depending on the case — measure
before claiming. Conversely, do not reject clear code over imagined costs.

## 4. Common real wins (when measured)

- Avoid N+1 and chatty I/O; batch and project data (usually dwarfs CPU micro-optimizations).
- Reduce allocations in hot paths: `Span<T>`/`ReadOnlySpan<T>`, `ArrayPool<T>`,
  `StringBuilder`/`string.Create`, avoiding LINQ in tight loops, avoiding boxing (including
  value-type cases in C# 15 `union` declarations — use a custom non-boxing union if measured).
- `FrozenDictionary`/`FrozenSet` (.NET 8+) for read-mostly lookups built once.
- `SearchValues<T>` (.NET 8+) for repeated searches for sets of characters/bytes.
- Source-generated regex (`[GeneratedRegex]`), JSON (`JsonSerializerContext`) and logging
  (`[LoggerMessage]`).
- Pre-size collections when the size is known (`new List<T>(n)`; in C# 15
  `[with(capacity: n), .. items]`).
- Avoid exceptions for expected control flow; they are expensive and obscure intent.
- Async: avoid sync-over-async thread-pool starvation; `ValueTask` only when measured.

## 5. Runtime, JIT and GC notes

- **Tiered compilation and Dynamic PGO** (on by default since .NET 8) optimize hot code after
  warm-up; benchmarks must include warm-up (BenchmarkDotNet does).
- **.NET 11 JIT** improves bounds-check elimination (e.g. after `!span.IsEmpty` guards),
  devirtualization and redundant branch elimination. Prefer simple, idiomatic loops over manual
  tricks; the JIT optimizes idiomatic code best.
- **Runtime Async (.NET 11)**: opt-in `<Features>runtime-async=on</Features>` for `net11.0`;
  measure before enabling widely.
- **GC modes**: Server GC is the default for ASP.NET Core; Workstation for clients. In
  memory-constrained containers, consider DATAS (dynamic adaptation, default for Server GC since
  .NET 9 — verify for your version) or `GCHeapHardLimit`/container limits. Change GC settings only
  with measurements.
- Large Object Heap: objects ≥ 85,000 bytes; pool large buffers instead of allocating repeatedly.
- `ReadyToRun` improves startup without AOT restrictions; Native AOT improves startup and memory
  further but restricts reflection and dynamic code.

## 6. Native AOT decision

Use when: startup time or memory footprint is a requirement (serverless, CLI tools, scale-to-zero
containers) **and** all dependencies are AOT-compatible. Not when: reflection-heavy libraries,
dynamic assembly loading, or EF Core-heavy services without verified support. Verify with
`dotnet publish -p:PublishAot=true` and zero IL2xxx/IL3xxx warnings. Note that file-based apps
(`dotnet run app.cs`) enable `PublishAot` by default, so AOT warnings can appear in snippet checks.

## 7. Anti-patterns

- `stackalloc`, `unsafe`, `Unsafe.As` or manual vectorization in business code without a profile.
- Caching everything "for performance" without invalidation or hit-rate metrics.
- Micro-benchmarks in Debug builds or with `Stopwatch` loops.
- Replacing readable LINQ in cold paths.
