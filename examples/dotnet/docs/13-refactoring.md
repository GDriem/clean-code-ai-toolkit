# 13 · Refactoring (step by step, behind characterization tests)

## Problem

`InvoicePrinter.Print` is legacy: one long method that calculates taxes, discounts and shipping while it
concatenates the invoice text. It has no tests, it is in production, and it contains at least two
**quirks**: tax is rounded per line, and free shipping is decided on the subtotal *before* the member discount.
We need to change it soon, so first we must make it safe to change.

## Before

[`src/CleanCode.Before/Ex13_Refactoring/InvoicePrinter.cs`](../src/CleanCode.Before/Ex13_Refactoring/InvoicePrinter.cs)

```csharp
foreach (var it in items)
{
    n++;
    decimal lt = it.Price * it.Qty;
    decimal rate;
    if (it.Category == "food") { rate = 0.10m; }
    else { if (it.Category == "books") { rate = 0.04m; } else { rate = 0.21m; } }
    taxes = taxes + Math.Round(lt * rate, 2);
    sum = sum + lt;
    r = r + n + ". " + it.Name + " x" + it.Qty + " = " + lt.ToString("0.00", ...) + "\n";
}
...
decimal ship = sum >= 60 ? 0 : 5;   // QUIRK: before the member discount
```

## The steps

Each step is small, compiles, and is followed by running the tests. Commit after each green run.

0. **Characterization tests first.** Run the legacy code with representative inputs and pin its *current* output
   as golden strings, quirks included. These tests describe what the code *does*, not what it *should* do.
1. **Introduce types for the data.** `Item` with public fields and a `Category` string → `InvoiceItem` record +
   `ProductCategory` enum (the test maps the legacy strings).
2. **Extract method.** `MemberDiscount(...)` and `Shipping(...)` out of the long method.
3. **Replace magic numbers with named constants.** `50`, `0.1m`, `60`, `5`.
4. **Replace nested conditional with a `switch` expression.** `InvoiceItem.TaxRate`.
5. **Introduce explaining variables / separate calculation from formatting.** `subtotal`, `tax`, `discount`,
   `shipping`, `total` are computed first; text is produced afterwards.
6. **Replace string concatenation with `StringBuilder`** and culture-invariant interpolation
   (`invoice.Append(CultureInfo.InvariantCulture, $"...")`).
7. **Remove dead code.** The unused `printed` variable.
8. **Only now, as a separate and deliberate change**, decide with the business whether the shipping quirk is a bug.
   If it is, change the expected golden output in the same commit as the fix, so the behaviour change is visible in review.

## After

[`src/CleanCode.After/Ex13_Refactoring/InvoicePrinter.cs`](../src/CleanCode.After/Ex13_Refactoring/InvoicePrinter.cs)

```csharp
var subtotal = items.Sum(item => item.LineTotal);
var tax = items.Sum(item => item.Tax);                 // per-line rounding preserved (quirk)
var discount = MemberDiscount(subtotal, isMember);
var shipping = Shipping(subtotal);                     // quirk preserved: subtotal before discount
var total = subtotal - discount + tax + shipping;

var invoice = new StringBuilder();
invoice.Append(Invariant, $"INVOICE for {customer}\n");
...
```

## Principle

Refactoring = changing the structure of code **without changing its observable behaviour**
(Fowler). Without tests it is not refactoring, it is just changing code. With legacy code, the tests you
write first are *characterization tests* (Feathers): they record today's behaviour so any accidental change fails loudly.

## Why the change

- Small steps keep the system working at every commit; if a test fails you know which step broke it.
- Pinning the quirks prevents "fixing" behaviour silently while restructuring.

## Benefits

- The method now reads as the business rule; the next real change (e.g. fixing the shipping quirk) is a one-line diff.
- AI assistants are much more reliable when asked to do one named refactoring step with tests to verify it,
  than when asked to "clean up this method".

## Trade-offs

- Golden-string tests are brittle by design: any formatting change breaks them. That is the point during the
  refactoring; afterwards, replace some of them with more focused tests.
- Preserving a quirk can feel wrong. It is still the right call while refactoring: one change at a time.

## When NOT to apply

- Code that will be deleted soon.
- When a rewrite is genuinely cheaper (tiny module, behaviour fully specified elsewhere) — but be honest about that.
- Don't characterize non-deterministic output (time, random, culture) without first controlling it
  (`TimeProvider`, fixed seeds, `CultureInfo.InvariantCulture`).

## Tests

[`tests/CleanCode.Tests/Ex13_RefactoringTests.cs`](../tests/CleanCode.Tests/Ex13_RefactoringTests.cs) contains the
characterization tests: three golden invoices (mixed cart, member with the free-shipping quirk, empty cart).
The same expectations run against the legacy printer and the refactored printer, byte for byte.
