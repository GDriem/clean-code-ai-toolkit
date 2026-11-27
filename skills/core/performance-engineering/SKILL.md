---
name: performance-engineering
description: >-
  Diagnose and improve performance with evidence: define a goal, measure, profile, find the real
  bottleneck, apply the simplest fix and verify with benchmarks or production metrics. Covers
  profiling, benchmarking methodology (warmup, statistical significance, realistic data, release
  builds), memory allocations, database access (N+1, indexes, projections, pagination), network
  overhead (chattiness, payload size, compression), caching (invalidation, stampede, TTL),
  concurrency, async I/O and algorithmic complexity. Use when something is slow, uses too much
  memory/CPU, times out, does not scale, when reviewing code on a hot path, or when someone proposes
  an optimization. Keywords: performance, latency, throughput, profiling, benchmark, N+1, cache,
  allocation, GC, p95, p99, BenchmarkDotNet, JMH, pprof, Lighthouse.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# Performance Engineering

## Purpose

Make software fast enough for its users and budget — with evidence, not intuition. Readable code is
the default; optimize only where measurement shows a problem, and keep the optimization as simple
and local as possible. Every performance claim needs numbers and the environment they came from.

## When to use

- A user-visible slowdown, timeout, high resource usage, rising cloud cost or failed load test.
- A stated performance requirement (SLO, latency budget, Core Web Vitals target).
- Reviewing code on a known hot path (request pipeline, tight loop, bulk job, query per item).
- Evaluating a proposed optimization or caching layer.

## When not to use

- No measured problem and no requirement: do not micro-optimize. Prefer clarity.
- Code that runs rarely (startup scripts, admin tasks) unless it is measurably slow.
- Do not trade correctness, security or readability for an unmeasured gain.

*Exception:* avoiding obviously quadratic algorithms, N+1 queries or unbounded result sets is just
good design — fix those when you see them, without a benchmark.

## Workflow

1. **Define the goal.** Which metric (p95 latency, throughput, memory, CPU, bundle size, LCP), which
   scenario, which target? "Faster" is not a goal.
2. **Measure the baseline** in a representative environment with realistic data volume. Record the
   environment (hardware, OS, runtime version, build configuration, data size).
3. **Profile to locate the bottleneck.** Look at where time/allocations actually go; do not guess.
   Check the usual suspects in `references/common-bottlenecks.md`.
4. **Form one hypothesis** and pick the simplest change that addresses it.
5. **Measure again** with the same method. Use `references/benchmarking-methodology.md` for
   micro-benchmarks. Keep the change only if the improvement is real and meaningful.
6. **Guard against regressions** where the path is critical: a benchmark, a load test, a query-count
   assertion or a production metric with an alert.
7. **Report** before/after numbers with environment and trade-offs.

## Rules and heuristics

- **Measure before optimizing; measure after.** No measurement, no claim. Never invent numbers.
- **Optimize the bottleneck, not the code you happen to be reading.** Amdahl's law: speeding up a
  step that takes 5% of the time can save at most 5%.
- **Prefer algorithmic and I/O wins over micro-optimizations.** Removing a round-trip or an O(n²)
  loop usually beats shaving allocations.
- **Percentiles over averages** for latency (p50, p95, p99). Averages hide tail latency.
- **Release/production builds only** for measurement; debug builds and attached debuggers distort
  results.
- **Keep the optimized code readable**: isolate it, name it, comment *why* with a link to the
  measurement. *Don't* spread clever tricks across the codebase.

### Database

- Eliminate **N+1** queries: batch, join or eager-load what the use case needs.
- **Project** only needed columns; avoid loading whole entities for read-only views.
- **Paginate** every list that can grow (prefer keyset/cursor pagination for deep pages).
- **Index** for the actual query patterns; confirm with the execution plan, and remember indexes
  cost writes and storage.
- Keep transactions short; avoid chatty per-row updates — use set-based operations.

### Network

- Reduce **chattiness**: fewer, coarser calls; batch endpoints when a client needs many items.
- Reduce **payload size**: only needed fields, compression (gzip/brotli) for text, pagination.
- Reuse connections (HTTP client pooling); set timeouts on every outbound call.
- Front end: minimize bundle size, lazy-load routes, cache static assets with content hashes.

### Caching

- Cache only when data is read far more than written, is expensive to produce, and staleness is
  acceptable. Decide the **invalidation strategy first**, then the TTL.
- Protect against **stampede** (many concurrent misses): request coalescing, locks, or early refresh.
- Bound the cache size; cache keys must include everything that varies the result (tenant, user,
  culture, permissions) to avoid data leaks.
- *Don't* add a distributed cache to hide a missing index or an N+1 query.

### Memory, concurrency and async

- Reduce allocations on measured hot paths: avoid repeated string concatenation in loops, needless
  copies, boxing, materializing large collections when streaming works.
- Use **async I/O** for I/O-bound work so threads are not blocked; never block on async results
  (`.Result`, `.Wait()`, `asyncio.run` inside a running loop, etc.).
- Use parallelism for CPU-bound work only when the work is large and independent; bound the degree of
  parallelism. Shared mutable state needs synchronization — measure contention.
- Bound queues, buffers and batch sizes; unbounded ones turn load spikes into outages.

### Algorithmic complexity

- Know the complexity of the data structures you use: lookups in a list inside a loop are O(n²);
  use a set/map. Sorting is O(n log n); repeated sorting inside a loop is a smell.
- Complexity matters at scale; for n ≤ ~100 the simplest code usually wins. Measure with realistic n.

## Tools by stack

Use what the project already has; verify flags against the installed version.

| Stack | Benchmark | Profile / diagnose |
|---|---|---|
| .NET | BenchmarkDotNet | `dotnet-counters`, `dotnet-trace`, `dotnet-gcdump`, Visual Studio / Rider profilers |
| JS / TS (browser) | Lighthouse, WebPageTest | Chrome DevTools Performance & Memory panels |
| Node.js | `tinybench`, `mitata`, Vitest bench | `--cpu-prof`, `--inspect` + DevTools, clinic.js |
| Python | `pytest-benchmark`, `timeit` | `cProfile`, `py-spy`, `memray`/`tracemalloc` |
| Java / JVM | JMH | async-profiler, JDK Flight Recorder, VisualVM |
| Go | `go test -bench` + `benchstat` | `pprof` (CPU, heap, goroutine), `go tool trace` |
| Database | Query timing with realistic data | `EXPLAIN` / `EXPLAIN ANALYZE`, actual execution plans, slow-query logs |
| HTTP / load | k6, Gatling, JMeter, Locust, NBomber | APM / OpenTelemetry traces in a staging-like environment |

## Anti-patterns

- "Optimizing" without a baseline or claiming "X% faster" without data.
- Benchmarking debug builds, cold single runs, tiny or unrealistic data sets.
- Premature caching, object pooling or custom collections without a measured need.
- Replacing clear code with clever code for nanoseconds on a path that runs once per request.
- Adding parallelism to I/O-bound code instead of using async I/O, or to code with shared locks.
- Optimizing in one place and moving the bottleneck elsewhere without measuring end to end.

## Output format

```text
Goal:         p95 of GET /orders under 300 ms at 50 req/s
Environment:  <hardware/VM size>, <OS>, <runtime + version>, Release build, 1M orders in DB
Baseline:     p95 = <measured> ms, 41 SQL queries per request
Cause:        N+1 loading order lines (profiler trace / query log attached)
Change:       single query with join + projection to DTO
Result:       p95 = <measured> ms, 1 SQL query per request (n runs, variance reported)
Trade-offs:   none on readability; added query-count test as regression guard
```

If you could not measure, say so and present the change as a hypothesis, not an improvement.

## References

- `references/benchmarking-methodology.md` — open before writing or interpreting a micro-benchmark
  or load test.
- `references/common-bottlenecks.md` — open while profiling to check typical causes by layer
  (database, network, memory, concurrency, front end).
