# C# and .NET version matrix

Open this file to decide whether a feature is available for the project's detected SDK, target
framework (TFM) and LangVersion. This is a summary of headline features, not an exhaustive list.
Always confirm details against the official "What's new" pages on Microsoft Learn for the exact
version, and confirm support dates against the official .NET support policy — they change.

## 1. Default language version by target framework

| Target framework | Default C# | Release type | Support status (as of 2026-11) |
|---|---|---|---|
| .NET Framework 4.x | 7.3 | — | Follows Windows lifecycle |
| netstandard2.0 / 2.1 | 7.3 / 8.0 | — | Library target, not a runtime |
| net6.0 | 10 | LTS | Out of support (Nov 2024) |
| net7.0 | 11 | STS | Out of support (May 2024) |
| net8.0 | 12 | LTS | Out of support (10 Nov 2026) |
| net9.0 | 13 | STS | Out of support (10 Nov 2026) |
| net10.0 | 14 | LTS | Supported until Nov 2028 |
| net11.0 | 15 | STS | Supported until Nov 2028 |

Notes:

- An explicit `<LangVersion>` overrides the default. `latest` = latest released version supported
  by the installed compiler; `preview` = includes preview features. Using a newer LangVersion than
  the TFM default is **unsupported** by Microsoft and features that need runtime types will fail.
- Even releases are LTS (3 years), odd releases are STS (24 months). Flag out-of-support TFMs as
  a security risk in reports; recommending an upgrade is fine, performing one is not.
- `CheckSdkVulnerabilities=true` makes the build warn (NETSDK1239) when the resolved SDK is end of
  life.
- A newer SDK can build older TFMs. "SDK 11 installed" does **not** mean the project can use C# 15.

## 2. C# language features

| C# | Ships with | Key features |
|---|---|---|
| 10 | .NET 6 | Global `using`, file-scoped namespaces, `record struct`, extended property patterns, constant interpolated strings, lambda natural types and attributes, `CallerArgumentExpression` |
| 11 | .NET 7 | Raw string literals, list patterns, `required` members (needs runtime attributes), generic math / static abstract interface members, `file`-local types, UTF-8 literals (`"…"u8`), `ref` fields and `scoped`, generic attributes, auto-default structs |
| 12 | .NET 8 | Primary constructors for classes/structs, collection expressions, inline arrays, default lambda parameters, `using` alias for any type, `ref readonly` parameters, `[Experimental]` attribute; interceptors were experimental |
| 13 | .NET 9 | `params` collections, `System.Threading.Lock` support in `lock`, `\e` escape, implicit index (`^`) in object initializers, `ref`/`unsafe` in iterators and async methods, `allows ref struct` and ref struct interfaces, partial properties/indexers, `OverloadResolutionPriority`; `field` keyword was preview |
| 14 | .NET 10 | Extension members (extension blocks: properties, static members), `field`-backed properties, implicit span conversions, `nameof` with unbound generics, lambda parameter modifiers without types, partial constructors and events, null-conditional assignment (`a?.B = x`), user-defined compound assignment |
| 15 | .NET 11 | Collection expression arguments (`[with(capacity: n), .. values]`), union types (`union`), closed class hierarchies (`closed`), extension indexers, labeled `break`/`continue`, non-virtual static interface members usable on older runtimes; **memory safety rules are preview** (`LangVersion preview`) |

## 3. .NET platform highlights

| .NET | Type | Highlights |
|---|---|---|
| 6 | LTS | Minimal APIs, `WebApplication` hosting, `DateOnly`/`TimeOnly`, `PriorityQueue`, `Parallel.ForEachAsync`, `PeriodicTimer`, System.Text.Json source generation, `ArgumentNullException.ThrowIfNull` |
| 7 | STS | Rate limiting, output caching, route groups (`MapGroup`) and endpoint filters, regex source generator, generic math, Native AOT for console apps, JSON contract customization |
| 8 | LTS | Native AOT for ASP.NET Core (subset: Minimal APIs, gRPC, workers), keyed DI services, `TimeProvider`, `FrozenDictionary`/`FrozenSet`, `SearchValues`, `IExceptionHandler`, `Microsoft.Extensions.Http.Resilience`, metrics improvements, EF Core 8 complex types and primitive collections |
| 9 | STS | `System.Threading.Lock`, `Task.WhenEach`, LINQ `CountBy`/`AggregateBy`/`Index`, `HybridCache` library (`Microsoft.Extensions.Caching.Hybrid`), built-in OpenAPI document generation (`Microsoft.AspNetCore.OpenApi`), `MapStaticAssets`, `JsonSchemaExporter`, `Base64Url` |
| 10 | LTS | C# 14, file-based apps (`dotnet run app.cs`), Minimal API built-in validation, OpenAPI 3.1, JIT improvements, post-quantum cryptography APIs, EF Core 10 |
| 11 | STS | C# 15; **Runtime Async** (opt-in for app code with `<Features>runtime-async=on</Features>`; the runtime libraries are compiled with it); JIT bounds-check elimination and devirtualization; Native AOT faster interface dispatch; System.Text.Json union support; JSON Lines; Zstandard compression; LINQ `FullJoin` and tuple `Join`; `EqualityComparer<T>.Create`; async validation in DataAnnotations; `Decimal32`/`Decimal64`/`Decimal128`; `MemoryCache` OpenTelemetry metrics; ASP.NET Core built-in OpenTelemetry semantic attributes on the request activity and zstd response compression; SDK: xUnit v3 templates default to Microsoft.Testing.Platform, `dotnet run -e`, `#:include` in file-based apps |

Verify exact API names and package versions on Microsoft Learn before using a highlight; this
table tells you *where to look*, not the API signature.

## 4. Feature decision examples

| Want | Project | Decision | Alternative |
|---|---|---|---|
| `union` types | net10.0, default C# 14 | Needs newer TFM | Abstract record + private ctor + sealed nested cases; or a small `Result<T>` |
| `closed` hierarchy | net11.0 | Available | — |
| `System.Threading.Lock` | net8.0 | Needs newer TFM | `private readonly object _gate = new();` with `lock` |
| `field` keyword | net9.0, C# 13 | Preview there; stable in C# 14 | Explicit backing field |
| Collection expressions | net6.0 with LangVersion 12 | Unsupported combo | Array/collection initializers; recommend the TFM upgrade instead of forcing LangVersion |
| Extension members (properties) | net8.0 | Needs newer TFM | Classic extension methods |
| Memory safety rules | net11.0 | Preview | Do not use unless the project opted into preview |
| `HybridCache` | net8.0 | Library package may support the TFM — check package's target frameworks | `IMemoryCache`/`IDistributedCache` |
| Runtime Async | net11.0 | Available, opt-in | Default compiler-generated async; measure before opting in |
