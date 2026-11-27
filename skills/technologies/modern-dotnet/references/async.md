# Async, cancellation and concurrency in .NET

Open this file for any code using `async`/`await`, background work, parallelism or shared state.

## 1. Async rules

- Async all the way down for I/O. Do not block on async code: `.Result`, `.Wait()`,
  `GetAwaiter().GetResult()` risk deadlocks (UI/legacy ASP.NET) and thread-pool starvation
  (everywhere). Exception: `Main` before async Main existed — not relevant on modern .NET.
- No `async void` except event handlers; exceptions in `async void` crash the process.
- Return `Task`/`Task<T>` by default. Use `ValueTask` only for hot paths that often complete
  synchronously, and never await a `ValueTask` twice. Measure before switching.
- Do not wrap synchronous CPU work in `Task.Run` inside ASP.NET Core request handlers; it only
  moves work to another pool thread. `Task.Run` is for offloading CPU work from a UI thread.
- Elide `async`/`await` (return the task directly) only in trivial pass-through methods without
  `using`/`try`; otherwise keep `await` for correct exception and disposal semantics.
- Use `await using` for `IAsyncDisposable` resources.
- Prefer `Task.WhenAll` for independent concurrent I/O; `Task.WhenEach` (.NET 9+) to process
  results as they complete.

## 2. CancellationToken

- Accept a `CancellationToken` as the last parameter of every async public method doing I/O, and
  pass it to every call that accepts one.
- In ASP.NET Core, bind it from the endpoint parameters (it maps to `HttpContext.RequestAborted`).
- In hosted services, use the `stoppingToken` passed to `ExecuteAsync`.
- Combine with timeouts via `CancellationTokenSource.CreateLinkedTokenSource(ct)` +
  `CancelAfter(...)`; dispose the source.
- Treat `OperationCanceledException` as cancellation, not an error: do not log it as `Error`.
- Do not pass `CancellationToken.None` deep inside code that has a token available.

## 3. ConfigureAwait

| Code | Guidance |
|---|---|
| General-purpose libraries (NuGet packages) | `ConfigureAwait(false)` on awaits; the caller may have a synchronization context |
| ASP.NET Core apps, workers, console | Not needed — there is no synchronization context; omit for readability unless the codebase standard says otherwise |
| UI apps (WPF, WinForms, MAUI) | Do not use it before code that touches UI elements; use it in non-UI helper layers |
| Legacy ASP.NET (System.Web) | Use in library layers to avoid deadlocks |

Follow analyzer CA2007 only if the project enables it (usually libraries).

## 4. Runtime Async (.NET 11)

.NET 11 supports runtime-native async: the runtime libraries are compiled with it, and app code
can opt in with `<Features>runtime-async=on</Features>` when targeting `net11.0`. Benefits
reported by Microsoft are cleaner stack traces and lower overhead. Treat opting in as a
performance change: measure with realistic workloads, run the full test suite, and check tooling
(profilers, debuggers) before enabling it broadly. Never enable it for a project that does not
target `net11.0`.

## 5. Concurrency primitives

| Need | Use | Not |
|---|---|---|
| Producer/consumer pipeline | `System.Threading.Channels` (bounded channel for backpressure) | `BlockingCollection` in async code, hand-rolled queues |
| Bounded parallel async I/O | `Parallel.ForEachAsync` with `MaxDegreeOfParallelism` | `Task.WhenAll` over 10,000 tasks hitting one service |
| CPU-bound data parallelism | `Parallel.For/ForEach`, PLINQ — after measuring | Unbounded `Task.Run` loops |
| Async mutual exclusion | `SemaphoreSlim(1, 1)` with `WaitAsync(ct)` and `try/finally Release()` | `lock` around `await` (does not compile) |
| Synchronous critical section | `lock` on a `System.Threading.Lock` (.NET 9+, C# 13) or a private `readonly object` on older TFMs | Locking on `this`, `typeof(...)` or strings |
| Simple counters | `Interlocked` | `lock` for a single increment |
| Read-heavy shared data | Immutable snapshots swapped atomically, `FrozenDictionary` for static lookups, `ConcurrentDictionary` for concurrent updates | Locks around every read |
| Periodic work | `PeriodicTimer` in a `BackgroundService` | `System.Timers.Timer` with async void handlers |

```csharp
public sealed class Counter
{
    private readonly Lock _gate = new(); // .NET 9+; use `object` on older TFMs
    private int _value;

    public int Value { get { lock (_gate) return _value; } }
    public void Increment() { lock (_gate) _value++; }
}
```

Keep shared mutable state minimal; prefer immutability and message passing (channels) over
locks.

## 6. Background services

- Derive from `BackgroundService`; honour `stoppingToken`; catch and log exceptions per work item
  so one failure does not stop the loop (an unhandled exception stops the host by default).
- Resolve scoped services (e.g. `DbContext`) per unit of work through `IServiceScopeFactory`,
  not by injecting them into the singleton hosted service.
- For durable work, use a queue/broker rather than in-memory channels, which lose items on
  restart.

## 7. Common bugs checklist

- [ ] No sync-over-async; no `async void`.
- [ ] Tokens flow end to end; timeouts are linked tokens.
- [ ] Captured scoped services not used from background threads after the scope ends.
- [ ] `SemaphoreSlim.Release()` in `finally`.
- [ ] Unbounded concurrency replaced with bounded channels/parallelism.
- [ ] Fire-and-forget tasks observed (exceptions logged) or replaced by a queue.
