# 11 · Boy Scout Rule

## Problem

We are asked for one small feature: "free shipping for orders over 150". The method we must touch
has cryptic names (`l`, `c`, `t`, `s`), anonymous tuples, magic numbers, a commented-out method nobody
dares to delete, a no-op `t * 1.0m` and an implicit rounding mode. Adding the feature on top makes it worse;
rewriting the whole module is out of scope (and risky).

## Before

[`src/CleanCode.Before/Ex11_BoyScoutRule/InvoiceCalculator.cs`](../src/CleanCode.Before/Ex11_BoyScoutRule/InvoiceCalculator.cs)

```csharp
// public decimal OldCalc(List<(string, decimal, int)> l) { ... }   // dead code
public decimal Calc(List<(string, decimal, int)> l, string c)
{
    decimal t = 0;
    for (int i = 0; i < l.Count; i++) { t = t + l[i].Item2 * l[i].Item3; }
    if (t > 100) { t = t - t * 0.05m; }
    if (c == "ES") { t = t * 1.21m; } else if (c == "PT") { ... } else { t = t * 1.0m; }
    decimal s = 4.99m;            // NEW FEATURE
    if (t > 150) { s = 0; }
    return Math.Round(t + s, 2);
}
```

## After

[`src/CleanCode.After/Ex11_BoyScoutRule/InvoiceCalculator.cs`](../src/CleanCode.After/Ex11_BoyScoutRule/InvoiceCalculator.cs)

```csharp
public static decimal CalculateTotal(IReadOnlyList<InvoiceLine> lines, string countryCode)
{
    var subtotal = lines.Sum(line => line.Subtotal);
    var discounted = ApplyVolumeDiscount(subtotal);
    var withVat = discounted * (1 + VatRateFor(countryCode));
    var total = withVat + ShippingFeeFor(withVat);
    return Math.Round(total, 2, MidpointRounding.ToEven);
}
```

## Principle

"Always leave the campground cleaner than you found it." Every time you touch code for a feature or a fix,
make a **small, safe, local** improvement in the code you touched: rename, extract a constant, delete dead code,
make an implicit decision explicit.

## Why the change

- Tuple `(string, decimal, int)` → `InvoiceLine(Sku, UnitPrice, Quantity)`: positions get names.
- `100`, `0.05m`, `150`, `4.99m` → named constants.
- `if/else` chain of countries → small `switch` expression in `VatRateFor`.
- Commented-out `OldCalc` and the no-op `* 1.0m` deleted (source control remembers them).
- `Math.Round(t, 2)` → `MidpointRounding.ToEven` written explicitly: same behaviour, now visible.
- What we did **not** do: new interfaces, a tax service, a strategy for shipping. That would be a rewrite
  hidden inside a feature PR.

## Benefits

- The next person (or AI assistant) reading the method understands the business rules.
- Quality improves continuously without a "refactoring sprint" nobody approves.
- The diff stays reviewable: feature + a few obvious cleanups.

## Trade-offs

- Mixing cleanup and feature in one PR can blur review; keep the cleanup small, or put it in a separate commit.
- Changing a public signature (here `Calc` → `CalculateTotal`) affects callers. In a shared library you would keep
  the old method as `[Obsolete]` forwarding to the new one.

## When NOT to apply

- Hot-fixes under pressure: ship the fix, open a follow-up for the cleanup.
- Code without tests where the "cleanup" is not obviously behaviour-preserving: write characterization tests first (see [13](13-refactoring.md)).
- Code you do not own (generated code, vendored libraries).
- Don't let the scout become a bulldozer: if the cleanup grows bigger than the feature, stop and plan a refactoring.

## Tests

[`tests/CleanCode.Tests/Ex11_BoyScoutRuleTests.cs`](../tests/CleanCode.Tests/Ex11_BoyScoutRuleTests.cs) runs four
scenarios (small order with shipping, volume discount with free shipping and banker's rounding, several lines,
unknown country) against Before and After and asserts identical totals.
