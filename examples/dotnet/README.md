# .NET 11 / C# 15 Before/After examples

An order & payment domain used to demonstrate engineering principles with small, realistic code.
Every example has an intentionally flawed **Before**, an improved **After**, a document explaining the
trade-offs, and **tests that run the same scenarios against both** to prove behaviour is preserved.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) (pinned in [global.json](global.json),
  roll-forward `latestFeature`). C# 15 is the default language version for `net11.0`.

```bash
dotnet build CleanCode.slnx
dotnet test --solution CleanCode.slnx          # Microsoft.Testing.Platform (configured in global.json)
dotnet run --project src/CleanCode.Api         # minimal API
dotnet run -c Release --project benchmarks/CleanCode.Benchmarks -- --filter "*Ex18*" --job short --inProcess
```

## Layout

| Project | Purpose | Quality bar |
|---------|---------|-------------|
| `src/CleanCode.Before` | Intentionally problematic code (`// SMELL:` comments) — compiles, deterministic | warnings allowed |
| `src/CleanCode.After` | Improved code; `Ordering/` holds the domain used by the API | warnings as errors, `latest-recommended` analyzers |
| `src/CleanCode.Api` | Minimal API: `POST /orders`, `POST /payments` with union results → `TypedResults`/ProblemDetails | warnings as errors |
| `tests/CleanCode.Tests` | xUnit v3: Before vs After parity, After contracts, API integration tests | warnings as errors |
| `benchmarks/CleanCode.Benchmarks` | BenchmarkDotNet performance lab for Example 18 | warnings as errors |

One folder (and namespace) per example — `ExNN_Topic` — so slides, docs and code line up.

## Examples

| # | Topic | Doc |
|---|-------|-----|
| 01 | Meaningful Names | [01-meaningful-names.md](docs/01-meaningful-names.md) |
| 02 | DRY — knowledge vs coincidental duplication | [02-dry.md](docs/02-dry.md) |
| 03 | KISS | [03-kiss.md](docs/03-kiss.md) |
| 04 | YAGNI | [04-yagni.md](docs/04-yagni.md) |
| 05 | Single Responsibility | [05-srp.md](docs/05-srp.md) |
| 06 | Open/Closed (and when a switch is better) | [06-ocp.md](docs/06-ocp.md) |
| 07 | Liskov Substitution | [07-lsp.md](docs/07-lsp.md) |
| 08 | Interface Segregation | [08-isp.md](docs/08-isp.md) |
| 09 | Dependency Inversion (`TimeProvider`, real boundaries only) | [09-dip.md](docs/09-dip.md) |
| 10 | Small Functions (by level of abstraction) | [10-small-functions.md](docs/10-small-functions.md) |
| 11 | Boy Scout Rule | [11-boy-scout-rule.md](docs/11-boy-scout-rule.md) |
| 12 | Code Smells | [12-code-smells.md](docs/12-code-smells.md) |
| 13 | Refactoring step by step | [13-refactoring.md](docs/13-refactoring.md) |
| 14 | Overengineering | [14-overengineering.md](docs/14-overengineering.md) |
| 15 | Error Handling | [15-error-handling.md](docs/15-error-handling.md) |
| 16 | **Union Types** — exceptions vs bool vs null vs Result vs C# 15 `union` | [16-union-types.md](docs/16-union-types.md) |
| 17 | Pattern Matching + `closed` hierarchies | [17-pattern-matching.md](docs/17-pattern-matching.md) |
| 18 | Modern .NET Performance (measured) | [18-modern-performance.md](docs/18-modern-performance.md) |
| 19 | Reviewing AI-generated code | [19-ai-code-review.md](docs/19-ai-code-review.md) |

Performance: [performance-lab.md](docs/performance-lab.md) (methodology) ·
[benchmarks-results.md](docs/benchmarks-results.md) (ShortRun results, indicative only).

## Known limitations

- BenchmarkDotNet 0.15.8 does not recognise the .NET 11 runtime moniker; benchmarks run with
  `--inProcess` until a release with .NET 11 support is available.
- Before code is compiled with analyzers disabled on purpose; never copy it.
