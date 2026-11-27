# 01 · Meaningful Names

## Problem

An order total is calculated by `Mgr.Calc(l, t)`. Nobody can tell from the call site what `l`, `t` or the
returned `r` are, which column of `decimal[]` is the price, or why `t == 2` and `0.1m` matter.
Names are the cheapest documentation you have; here they actively hide the business rules.

## Before

[`src/CleanCode.Before/Ex01_MeaningfulNames/Mgr.cs`](../src/CleanCode.Before/Ex01_MeaningfulNames/Mgr.cs)

```csharp
public decimal Calc(List<decimal[]> l, int t)
{
    decimal r = 0;
    foreach (var x in l) { r += x[0] * x[1]; }
    if (t == 2) { r = r - r * 0.1m; }
    return Math.Round(r, 2);
}

public bool Chk(decimal d) => d >= 100;
```

## After

[`src/CleanCode.After/Ex01_MeaningfulNames/OrderTotals.cs`](../src/CleanCode.After/Ex01_MeaningfulNames/OrderTotals.cs)

```csharp
public sealed record OrderLine(decimal UnitPrice, int Quantity)
{
    public decimal Subtotal => UnitPrice * Quantity;
}

public static decimal CalculateTotal(IEnumerable<OrderLine> lines, CustomerTier customerTier)
{
    var subtotal = lines.Sum(line => line.Subtotal);
    var discount = customerTier == CustomerTier.Gold ? subtotal * GoldCustomerDiscountRate : 0m;
    return Math.Round(subtotal - discount, 2, MidpointRounding.ToEven);
}

public static bool QualifiesForFreeShipping(decimal orderTotal) => orderTotal >= FreeShippingThreshold;
```

## Principle

Use intention-revealing, pronounceable, searchable names from the business vocabulary
(ubiquitous language). Replace magic numbers with named constants and magic flags with types (`enum`, `record`).

## Why the change

- `Mgr`/`Calc`/`Chk` → `OrderTotals.CalculateTotal` / `QualifiesForFreeShipping`: the name states the question it answers.
- `int t` → `CustomerTier`: the compiler now rejects `t == 3`.
- `decimal[]` → `OrderLine(UnitPrice, Quantity)`: no more guessing positions.
- `0.1m`, `100` → `GoldCustomerDiscountRate`, `FreeShippingThreshold`: searchable and explained.
- Rounding mode made explicit (`MidpointRounding.ToEven` is the default, now visible).

## Benefits

- Code reads like the requirement; reviews and onboarding get faster.
- Fewer bugs from swapped arguments or wrong flags.
- AI assistants (and grep) find the rule by its business name.

## Trade-offs

- Longer identifiers; more small types (`OrderLine`, `CustomerTier`).
- Renaming public APIs is a breaking change for consumers.

## When NOT to apply

- Tiny lambda or loop scopes where a short name is idiomatic: `lines.Sum(l => l.Subtotal)` is fine.
- Well-known math or domain conventions (`x`, `y`, `i`) where a long name adds noise.
- Do not rename stable public APIs just for taste; deprecate deliberately instead.

## Tests

[`tests/CleanCode.Tests/Ex01_MeaningfulNamesTests.cs`](../tests/CleanCode.Tests/Ex01_MeaningfulNamesTests.cs)
runs the same totals and free-shipping scenarios against Before and After.
