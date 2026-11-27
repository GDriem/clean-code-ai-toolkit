# 10 · Small Functions (one level of abstraction)

## Problem

`InvoiceGenerator.Generate` is "only" ~30 lines, but it mixes business rules (gold discount, VAT), filtering
of invalid lines, arithmetic, string padding and layout. To check the discount rule you must read past
`PadLeft(11)`; to change the layout you must step around tax math.

## Before

[`src/CleanCode.Before/Ex10_SmallFunctions/InvoiceGenerator.cs`](../src/CleanCode.Before/Ex10_SmallFunctions/InvoiceGenerator.cs)

```csharp
foreach (var l in lines)
{
    if (l.Qty <= 0) continue;
    var lineTotal = l.Price * l.Qty;
    subtotal += lineTotal;
    sb.AppendLine(l.Name.PadRight(15) + l.Qty.ToString(inv).PadLeft(4) + lineTotal.ToString("0.00", inv).PadLeft(11));
}
...
if (isGold && subtotal > 100) discount = Math.Round(subtotal * 0.05m, 2);
var tax = Math.Round((subtotal - discount) * 0.21m, 2);
```

## After

[`InvoiceTotals.cs`](../src/CleanCode.After/Ex10_SmallFunctions/InvoiceTotals.cs) ·
[`InvoiceRenderer.cs`](../src/CleanCode.After/Ex10_SmallFunctions/InvoiceRenderer.cs)

```csharp
public static string Render(string customerName, IReadOnlyList<InvoiceLine> lines, bool isGoldCustomer)
{
    var billableLines = lines.Where(line => line.IsBillable).ToList();
    var totals = InvoiceTotals.Calculate(billableLines, isGoldCustomer);

    var invoice = new StringBuilder();
    AppendHeader(invoice, customerName);
    AppendLines(invoice, billableLines);
    AppendTotals(invoice, totals);
    return invoice.ToString();
}
```

## Principle

A function should do one thing, and all its statements should sit at the **same level of abstraction**
("stepdown rule"). Line count is a symptom, not the goal.

## Why the change

- Business level (`InvoiceTotals.Calculate`, `GoldDiscount`) is separated from presentation (`InvoiceRenderer`).
- `Render` reads like a table of contents; each helper goes exactly one level deeper.
- Domain words replace mechanics: `IsBillable` instead of `Qty <= 0` with a comment, named constants for widths and rates.
- Output is byte-for-byte identical (proved by a test).

## Benefits

- Totals are testable without parsing strings (`InvoiceTotals` is a record with value equality).
- Layout changes and tax changes touch different functions.

## Trade-offs

- More functions to jump between; a bad name on a helper is worse than inline code.
- Extracting *too* much (one-line wrappers around one-line calls) adds indirection without clarity.

## When NOT to apply

- A long but linear function at a single level (e.g. a mapping of 20 fields) is fine as is.
- Hot paths where measured overhead matters (rare; the JIT usually inlines small private methods).
- Do not split just to satisfy a line-count rule: split where the level of abstraction changes.

## Tests

[`tests/CleanCode.Tests/Ex10_SmallFunctionsTests.cs`](../tests/CleanCode.Tests/Ex10_SmallFunctionsTests.cs)
compares the full rendered invoice of both versions and unit-tests the discount rule directly.
