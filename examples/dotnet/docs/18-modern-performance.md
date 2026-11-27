# 18 · Modern .NET performance (measured, not assumed)

## Problem

Order exports, references and tax lookups run on every request. The legacy code builds a CSV with `+=` in a loop,
formats/parses order references through several temporary strings, and reads a startup-time table through a
regular `Dictionary`. Some of this is a real problem; some is perfectly fine. The only way to know is to measure —
and to keep "this is nicer to read" separate from "this is faster".

## Before

[`src/CleanCode.Before/Ex18_ModernPerformance/`](../src/CleanCode.Before/Ex18_ModernPerformance/)

```csharp
string csv = "sku,quantity,unit_price,line_total\n";
foreach (var line in lines) { csv += line.Sku + "," + ... + "\n"; }                    // O(n²) copying

"ORD-" + year.ToString(...) + "-" + orderNumber.ToString(...).PadLeft(6, '0');          // temporaries
var parts = reference.Split('-'); return int.Parse(parts[2], ...);                     // array + 3 strings

private static readonly Dictionary<string, decimal> Rates = new(StringComparer.OrdinalIgnoreCase) { ... };

lines.Where(line => line.Quantity > 0).Sum(line => line.UnitPrice * line.Quantity);   // fine by default!
var skus = new List<string>(); foreach (...) skus.Add(line.Sku);                       // grows by doubling
```

## After

[`src/CleanCode.After/Ex18_ModernPerformance/`](../src/CleanCode.After/Ex18_ModernPerformance/)

```csharp
var csv = new StringBuilder(CsvHeader.Length + (lines.Count * EstimatedCharsPerLine));
csv.Append(CultureInfo.InvariantCulture, $"{line.Sku},{line.Quantity},{line.UnitPrice:0.00},...\n");

string.Create(CultureInfo.InvariantCulture, stackalloc char[32], $"ORD-{year}-{orderNumber:D6}");
ReadOnlySpan<char> span = reference;
int.Parse(span[(span.LastIndexOf('-') + 1)..], NumberStyles.None, CultureInfo.InvariantCulture);

private static readonly FrozenDictionary<string, decimal> Rates = ...ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

for (var i = 0; i < lines.Count; i++) { ... }          // ONLY because it was measured as a hot path
List<string> skus = [with(capacity: lines.Count)];     // C# 15 collection expression arguments
```

## Expressiveness vs performance

| Change | Expressiveness | Performance | Measured (ShortRun, see results) |
|---|---|---|---|
| `StringBuilder` + interpolated `Append` | Neutral/better | **Yes**: linear instead of quadratic | 0.66× time / 0.31× alloc (10 lines); 0.08× time / 0.005× alloc (1000 lines) |
| `string.Create` + `stackalloc` | Arguably better (one format string) | Fewer allocations | 0.44× alloc; time **not** improved in this run (noisy) |
| Span slicing instead of `Split` | Similar | **Yes**: zero allocations | 0.15× time, 0 B |
| `FrozenDictionary` | Same | Faster reads, slower build | 0.78× (another run: 0.93×, overlapping errors) |
| Loop instead of LINQ | **Worse** | Removes iterator/delegate allocation | 0.78× time, very wide error; 48 B → 0 B |
| `[with(capacity: n)]` | **Better** (intent in the expression) | The *pre-sizing* is what helps, not the syntax | 0.50× time / 0.39× alloc |

Full tables, environment and caveats: [benchmarks-results.md](benchmarks-results.md). Methodology:
[performance-lab.md](performance-lab.md).

## Principle

Make it correct, make it clear, then make it fast **where measurements say it matters**. Modern .NET gives powerful
tools (spans, `stackalloc`, `string.Create`, frozen collections) — they are not free in readability, so use them in
hot paths backed by a benchmark and a profiler, not everywhere.

## Why the change

- The CSV concatenation is a real algorithmic problem (each `+=` copies the whole string so far).
- Parsing with spans is both simple and allocation-free.
- The other changes are small, situational wins — documented as such, with the numbers next to them.

## Benefits

- Lower GC pressure in request paths; clear evidence for each claim; benchmarks stay in the repo so anyone can re-run them.

## Trade-offs

- Span/`stackalloc` code is less approachable and has sharp edges (stack size, lifetimes, `ref struct` restrictions).
- `FrozenDictionary` is immutable and slower to create; wrong for data that changes.
- Hand-written loops are more code to read and to get wrong than one LINQ expression.

## When NOT to apply

- Code that runs once per request next to a database call: the I/O dwarfs everything here.
- Without a benchmark or profiler trace that shows the code is hot.
- When the "optimised" version is harder to verify and nobody will maintain the benchmark.

## Tests

[`tests/CleanCode.Tests/Ex18_ModernPerformanceTests.cs`](../tests/CleanCode.Tests/Ex18_ModernPerformanceTests.cs) asserts
identical CSV output, reference formatting/parsing round-trips (including 7-digit numbers), identical tax lookups
(case-insensitive), equal sums, and equal SKU lists with pre-sized capacity.
Benchmarks: [`benchmarks/CleanCode.Benchmarks/Ex18_StringBuildingBenchmarks.cs`](../benchmarks/CleanCode.Benchmarks/Ex18_StringBuildingBenchmarks.cs),
[`Ex18_LookupAndLoopBenchmarks.cs`](../benchmarks/CleanCode.Benchmarks/Ex18_LookupAndLoopBenchmarks.cs).
