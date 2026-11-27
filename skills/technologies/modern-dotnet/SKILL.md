---
name: modern-dotnet
description: >-
  Write and review modern, idiomatic C# and .NET code that matches the project's actual SDK,
  target framework(s) and C# language version. Detects global.json, TargetFramework and
  LangVersion, builds a feature-availability decision (available / needs newer TFM / preview /
  not available), never upgrades .NET automatically, and offers compatible alternatives. Covers
  C# 10–15 (records, pattern matching, nullable reference types, collection expressions, primary
  constructors, C# 15 union types and closed hierarchies), .NET 6–11, async/await and
  CancellationToken, Span/Memory, System.Text.Json source generation, Native AOT, DI lifetimes,
  ASP.NET Core Minimal APIs, ProblemDetails, OpenTelemetry, EF Core, HybridCache, Channels and
  System.Threading.Lock, BenchmarkDotNet and quality gates (analyzers, .editorconfig, Central
  Package Management). Use for any .NET/C# task: new code, refactoring, reviews, upgrades
  advice, performance work.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# Modern .NET

## Purpose

Use the newest C#/.NET features **that the project can actually compile and run**, only where
they make code clearer, safer or measurably faster. Detect the version context first, decide
feature by feature, and verify by building. Expressiveness is not performance; new is not
automatically better.

## When to use

- Writing, refactoring or reviewing C# code in any .NET project (ASP.NET Core, workers, libraries,
  console, desktop, serverless).
- Choosing between language features or library APIs across versions.
- Performance, async, DI, data access or API questions in .NET.
- Advising on (not performing) a .NET or C# version upgrade.

## When not to use

- .NET Framework 4.x-only codebases: most guidance still applies, but the feature matrix does not
  (default LangVersion is C# 7.3); verify every feature.
- Language-agnostic design questions: start with the `backend`, `clean-code` or
  `performance-engineering` skills and come back here for idioms.

## Workflow

1. **Detect the version context** (read-only; never change it):
   - SDK: `global.json` (`sdk.version`, `rollForward`, `allowPrerelease`) and `dotnet --version`
     run from the repository root. `dotnet --list-sdks` shows what is installed.
   - Target frameworks: `<TargetFramework>`/`<TargetFrameworks>` in every `.csproj`, plus
     `Directory.Build.props`/`.targets`. Multi-targeting means the **lowest** TFM decides
     language-library availability unless code is conditionally compiled.
   - Language version: explicit `<LangVersion>` wins; otherwise the default follows the TFM:
     net6→C# 10, net7→C# 11, net8→C# 12, net9→C# 13, net10→C# 14, net11→C# 15;
     netstandard2.x and .NET Framework→C# 7.3. `LangVersion` `preview`/`latest` changes this.
   - Preview flags: `<EnablePreviewFeatures>`, `<LangVersion>preview</LangVersion>`,
     `<Features>…</Features>`, `[RequiresPreviewFeatures]`, `[Experimental]` diagnostics.
   - Packages and versions (Central Package Management `Directory.Packages.props` if present).
2. **Build a feature-availability decision** for each feature you intend to use:

   | Status | Meaning | Action |
   |---|---|---|
   | Available | Supported by current LangVersion **and** TFM, stable | Use when it improves the code |
   | Needs newer TFM/LangVersion | Exists, but not for this project | Use an alternative; mention the upgrade as an option only |
   | Preview / experimental | Requires preview flags or emits experimental diagnostics | Do not use unless the project already opted in |
   | Not available | Does not exist in any shipped version | Do not invent it |

   Language features that need runtime/library types (e.g. `System.Threading.Lock`, `required`
   members, generic math, union attributes) need **both** the LangVersion and the TFM. See
   [version-matrix.md](references/version-matrix.md).
3. **Never upgrade** the SDK, TFM, LangVersion or packages as a side effect. If an upgrade would
   unlock a clear benefit, say so in the report with the trade-offs (support lifecycle, breaking
   changes, CI images, deployment targets). Flag out-of-support TFMs as a risk.
4. **Read conventions**: `.editorconfig`, analyzers, `Nullable`, `ImplicitUsings`,
   `TreatWarningsAsErrors`, naming, existing patterns. Follow them over this skill.
5. **Implement the simplest idiomatic solution** for the detected version.
6. **Verify by compiling**: `dotnet build` (and `dotnet test`) for the affected projects with
   zero new warnings. For isolated snippets on SDK 10+, a file-based app (`dotnet run app.cs`)
   is a fast check. Never present uncompiled code as verified.
7. **Performance claims need evidence**: a BenchmarkDotNet benchmark or a profiler/trace,
   in Release, compared with a baseline. See [performance.md](references/performance.md).
8. **Report** (see Output format).

## Rules and heuristics

### Language

- **Nullable reference types**: keep `<Nullable>enable</Nullable>` on; fix warnings instead of
  using `!`. Use `!` only where you can explain why the value cannot be null. In legacy code,
  enable per file/project incrementally — not a big-bang annotation pass.
- **Records** for immutable data with value equality (DTOs, value objects, messages). Not for
  entities with identity and lifecycle, nor for EF Core tracked entities that need mutable state.
  Beware: record equality on collections compares references.
- **Pattern matching** (`switch` expressions, property/list/relational patterns) for branching on
  shape or type with exhaustiveness. Do not turn a simple `if` into a pattern puzzle.
- **Collection expressions** (`[1, 2, 3]`, spreads `..`) for concise initialization; the compiler
  picks an efficient construction. In C# 15, `[with(capacity: n), .. items]` passes constructor
  arguments. Do not use them to hide expensive copies in hot paths.
- **Primary constructors** suit DI injection and small types. Pitfalls: parameters are
  **mutable captured state**, not readonly fields; using a parameter both to initialize a
  member and inside methods stores it twice (warning CS9124). Assign to a `readonly` field
  or property when immutability or validation matters; prefer a classic constructor when
  validation or setup logic is more than a guard clause.
- **`required` members / `init`** for object initialization without huge constructors; validate
  invariants in a constructor or factory when they matter.
- **Expected outcomes** (not found, declined, conflict) as explicit return types; exceptions for
  the unexpected. On C# 15 use `union` types or closed hierarchies; on earlier versions use an
  abstract record with a private constructor and nested sealed cases, or a small `Result<T>`, or
  an existing library the project already uses. See [csharp15-unions.md](references/csharp15-unions.md).
- **Span<T>/Memory<T>** for allocation-free parsing/slicing in measured hot paths and library
  code. Not in ordinary business code where readability wins; `Span<T>` cannot cross `await`.

### Async and concurrency

- Async all the way: no `async void` (except event handlers), no `.Result`/`.Wait()`/
  `GetAwaiter().GetResult()` on incomplete tasks.
- Accept and pass `CancellationToken` through every I/O path; honour it.
- `ConfigureAwait(false)` in general-purpose libraries; not needed in ASP.NET Core app code (no
  synchronization context); avoid it in UI code that touches the UI after the await.
- Concurrency primitives: `Channel<T>` for producer/consumer, `Parallel.ForEachAsync` with
  `MaxDegreeOfParallelism` for bounded parallel I/O, `SemaphoreSlim` for async mutual exclusion,
  `System.Threading.Lock` (.NET 9+, C# 13) for synchronous `lock` blocks. Details:
  [async.md](references/async.md).

### Platform and libraries

- **DI**: constructor injection; correct lifetimes (no scoped/transient captured by singletons —
  captive dependencies); no service locator (`IServiceProvider` in business code); enable
  `ValidateScopes`/`ValidateOnBuild` in development. Do not add an interface for every class —
  add one at a real seam (tests, multiple implementations, boundary).
- **System.Text.Json**: prefer it for new code; use source generation (`JsonSerializerContext`)
  for AOT/trimming and startup-sensitive apps. Do not mix serializers without reason.
- **Source generators** (logging `LoggerMessage`, regex, JSON, configuration binding) when the
  project targets AOT/trimming or the generator removes reflection in a hot path.
- **Native AOT**: only for startup/memory-sensitive workloads (serverless, CLI, containers at
  scale) and only when all dependencies are AOT-compatible; treat trim/AOT warnings (IL2xxx/
  IL3xxx) as errors. Not for apps relying on reflection-heavy libraries.
- **ASP.NET Core**: Minimal APIs with `TypedResults`, `MapGroup` endpoint groups and
  `AddProblemDetails()`; controllers remain fine where the project uses them.
  See [aspnetcore.md](references/aspnetcore.md).
- **Observability**: OpenTelemetry for traces/metrics/logs; `ILogger` with message templates or
  `[LoggerMessage]`; never log secrets or PII.
- **EF Core**: `AsNoTracking` and projections for reads, avoid N+1, split queries for large
  includes, compiled queries only when measured. See [efcore.md](references/efcore.md).
- **Caching**: `HybridCache` (`Microsoft.Extensions.Caching.Hybrid`, introduced with .NET 9)
  gives stampede protection and L1/L2; use `IMemoryCache` for simple single-instance caches.
  Cache only measured hot reads with a clear invalidation/TTL.
- **Resilience**: use the project's resilience stack (e.g. `Microsoft.Extensions.Http.Resilience`
  standard handler) for outbound HTTP; timeouts always, retries only for transient,
  idempotent calls.

### Quality

- Keep analyzers and `.editorconfig` authoritative; run `dotnet format` with the repo config.
  Tighten gates proportionally to the project's maturity. See
  [quality-gates.md](references/quality-gates.md).

## Anti-patterns and overengineering guardrails

- Rewriting working code just to use a newer feature, or mixing styles in one file.
- Using preview features in production code without an explicit project decision.
- Claiming performance gains from `Span`, `ValueTask`, `stackalloc` or AOT without a benchmark.
- Interfaces + abstract base + factory for a class with one implementation.
- `MediatR`-style indirection, generic repositories over EF Core, or AutoMapper added by default
  — use them only if the project already does or a concrete need exists.
- `Task.Run` in ASP.NET Core request paths to "make it async".
- Catching `Exception` to return `null`; `#pragma warning disable` without a justification.

## Output format

1. **Version context** — SDK, TFM(s), LangVersion (explicit or default), preview flags, support
   status of the TFM.
2. **Feature decisions** — table of features considered with status and the choice made
   (alternative + trade-off when not available).
3. **Changes** — what changed and why it is idiomatic for this version.
4. **Verification** — `dotnet build`/`dotnet test` results, warnings, benchmark results if any.
5. **Upgrade notes (optional)** — what a newer TFM/LangVersion would enable; never applied.

## References

- [version-matrix.md](references/version-matrix.md) — C# 10–15 and .NET 6–11 features, LTS/STS
  and support status; open when checking availability.
- [csharp15-unions.md](references/csharp15-unions.md) — union types, custom unions, closed
  hierarchies and pre-C# 15 alternatives; open when modeling closed sets of outcomes/states.
- [async.md](references/async.md) — async/await, cancellation, ConfigureAwait, Channels, locks,
  parallelism; open for any asynchronous or concurrent code.
- [aspnetcore.md](references/aspnetcore.md) — Minimal APIs, TypedResults, ProblemDetails,
  validation, DI, OpenTelemetry, resilience, HybridCache; open for web APIs.
- [efcore.md](references/efcore.md) — tracking, projections, N+1, split and compiled queries,
  migrations, concurrency; open for data access.
- [performance.md](references/performance.md) — measurement-first workflow, BenchmarkDotNet,
  allocations, runtime/JIT/GC notes, Native AOT; open before any performance change.
- [quality-gates.md](references/quality-gates.md) — .editorconfig, analyzers, AnalysisLevel,
  warnings as errors, Directory.Build.props, Central Package Management, dotnet format; open when
  setting up or reviewing build quality settings.
