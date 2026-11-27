# Benchmarking Methodology

A benchmark is an experiment. Bad methodology produces confident, wrong numbers. Prefer an
established harness (BenchmarkDotNet, JMH, pytest-benchmark, `go test -bench`, k6...) over a
hand-written stopwatch loop — harnesses handle warmup, iteration counts and statistics for you.

## 1. Decide what kind of measurement you need

| Question | Use |
|---|---|
| Which of two implementations of a function is faster? | Micro-benchmark |
| How does the endpoint behave under concurrent load? | Load test against a staging-like environment |
| Where does the time go in a real request? | Profiler or distributed traces, not a benchmark |
| Did a release make things slower for users? | Production metrics (APM, RUM), compared over comparable periods |

## 2. Control the environment

- **Release / optimized build**, no debugger attached, logging at production level.
- Same machine, runtime version and configuration for baseline and candidate.
- Close noisy workloads; on laptops, plug in power and disable power saving where possible.
- In CI, shared runners are noisy: use them for large regressions only, or use dedicated runners.
- Record the environment with every result: CPU, cores, memory, OS, runtime/compiler version,
  build flags, data size.

## 3. Warm up

JIT compilation, tiered compilation, class loading, caches (CPU, disk, connection pools, query plans)
and lazy initialization make first runs slow. Run warmup iterations and discard them — unless
cold-start latency is exactly what you are measuring (serverless, CLI tools), in which case measure
cold runs deliberately and separately.

## 4. Use realistic inputs

- Data size and shape similar to production (row counts, payload sizes, string lengths, skew).
- Avoid inputs the optimizer can constant-fold; consume results so they are not eliminated as
  dead code (harnesses provide "blackhole"/return-value mechanisms).
- Benchmark several sizes when complexity matters (e.g. n = 10, 1,000, 100,000).

## 5. Repeat and use statistics

- Run many iterations and several independent processes/launches.
- Report **mean or median with dispersion** (standard deviation, confidence interval) and, for
  latency, **percentiles** (p50, p95, p99, max).
- Compare with a statistical test or tool (BenchmarkDotNet statistical tests, `benchstat` for Go,
  JMH error bounds). If confidence intervals overlap, you have not shown a difference.
- Treat differences smaller than the noise as "no measurable change".

## 6. Measure the right resource

- Time **and** allocations/memory (BenchmarkDotNet `MemoryDiagnoser`, JMH GC profiler,
  `go test -benchmem`, `tracemalloc`).
- For services: throughput at a target latency, error rate, CPU and memory under load.
- For front end: Core Web Vitals (LCP, INP, CLS), bundle size, network waterfall, on throttled
  device/network profiles.

## 7. Load tests specifics

- Ramp up gradually; hold steady state long enough to see GC, pool exhaustion and leaks.
- Use **open-model** load (arrival rate) when modeling public traffic; closed-model (fixed users)
  hides latency growth (coordinated omission).
- Make test data unique where the system caches or deduplicates.
- Never load test third-party or production systems without permission.

## 8. Report honestly

```text
Benchmark:    ParseInvoice (n = 10,000 lines)
Environment:  <CPU>, <cores>, <RAM>, <OS>, <runtime + version>, Release
Baseline:     median <x> ms (±<ci>), <a> allocated
Candidate:    median <y> ms (±<ci>), <b> allocated
Conclusion:   <statistically significant | within noise>; trade-offs: <...>
```

Never round favorably, cherry-pick runs, or extrapolate micro-benchmark gains to end-to-end
latency. Keep the benchmark code in the repository when it guards a critical path.
