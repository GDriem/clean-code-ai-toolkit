# Common Bottlenecks

Use this list while profiling to recognize patterns. Confirm each suspicion with a measurement
before changing code.

## Database and data access

| Pattern | Symptom | Typical fix |
|---|---|---|
| N+1 queries | Query count grows with result size; many identical queries in logs | Join / eager-load / batch by ids (`WHERE id IN (...)`) |
| Missing or unused index | Full scans in execution plan; slow filtered/sorted queries | Index matching filter + sort columns; verify plan uses it |
| Over-fetching | Large rows/entities loaded for small views | Project to needed columns / DTO |
| Unbounded results | Memory spikes, slow responses as data grows | Pagination (keyset for deep pages), hard limits |
| Offset pagination on large tables | Later pages get slower | Keyset/cursor pagination |
| Chatty writes | Thousands of single-row updates | Set-based update, bulk insert APIs |
| Long transactions / lock contention | Timeouts, deadlocks under load | Shorter transactions, consistent lock order, right isolation level |
| Functions on indexed columns | Index ignored (`WHERE lower(email) = ...`) | Computed/functional index or normalized column |
| ORM change tracking for reads | High CPU/allocations on read-only queries | No-tracking/read-only query mode |

## Network and I/O

| Pattern | Symptom | Typical fix |
|---|---|---|
| Chatty API calls | Many sequential round-trips per operation | Coarser endpoint, batching, parallel independent calls |
| Large payloads | High transfer time, slow mobile clients | Field selection, pagination, compression |
| New connection per request | Socket exhaustion, TLS handshakes in traces | Reuse pooled clients |
| Missing timeouts | Threads/requests piling up when a dependency is slow | Timeouts + bounded retries with backoff and jitter |
| Synchronous I/O on request threads | Thread pool starvation, latency collapse under load | Async I/O end to end |
| Logging too much on hot paths | High CPU/I/O in profiles | Lower level, sampling, structured logging without eager string formatting |

## CPU and algorithms

| Pattern | Symptom | Typical fix |
|---|---|---|
| Linear search inside a loop | O(n²) growth | Map/set lookup |
| Repeated work | Same computation per item/request | Hoist out of loop, memoize locally |
| Regex compiled repeatedly | Regex construction in profiles | Compile once / reuse |
| Excessive serialization | JSON (de)serialization dominates | Serialize once, smaller DTOs, source-generated serializers where available |
| Exceptions for control flow | Exception throwing in hot path profiles | Return results/status for expected outcomes |

## Memory

| Pattern | Symptom | Typical fix |
|---|---|---|
| Excess allocations in hot loops | Frequent GC, GC time in profiles | Reuse buffers, avoid needless copies/boxing, stream instead of materializing |
| String concatenation in loops | Many temporary strings | Builder / join |
| Loading whole files or results into memory | Memory spikes with large inputs | Streaming APIs |
| Leaks via caches, events, statics | Memory grows over time, never released | Bounded caches with eviction, unsubscribe, avoid static collections |
| Large object churn | Fragmentation, long GC pauses | Pool large buffers (only when measured) |

## Concurrency

| Pattern | Symptom | Typical fix |
|---|---|---|
| Blocking on async (sync-over-async) | Deadlocks, thread pool starvation | Async all the way |
| Lock contention | Low CPU but low throughput; threads waiting | Narrow lock scope, partition state, lock-free/immutable structures |
| Unbounded parallelism | CPU thrashing, dependency overload | Bounded concurrency (semaphores, worker pools) |
| Cache stampede | Load spike on dependency after expiry | Request coalescing, jittered TTL, early refresh |
| Retry storms | Dependency outage amplified | Backoff + jitter, retry budgets, circuit breakers |

## Front end

| Pattern | Symptom | Typical fix |
|---|---|---|
| Large JS bundles | Slow first load, poor LCP/INP | Code splitting, remove unused deps, analyze bundle |
| Unoptimized images | Heavy network waterfall | Responsive sizes, modern formats, lazy loading |
| Excessive re-renders | Janky interactions, long tasks | Fix state placement, memoize where profiled, virtualize long lists |
| Request waterfalls | Sequential fetches on load | Parallelize, prefetch, server-side data loading |
| Layout thrashing | Long "recalculate style/layout" in profile | Batch DOM reads/writes, CSS transforms |

## Caching pitfalls

- Cache key missing a dimension (tenant, user, locale, permissions) → data leaks or wrong results.
- No invalidation path → stale data bugs that are hard to reproduce.
- Unbounded in-memory cache → memory growth, eviction storms.
- Caching errors or empty results unintentionally.
- Cache in front of a slow query that a simple index would fix.
