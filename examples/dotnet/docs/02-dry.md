# 02 · DRY (Don't Repeat Yourself)

## Problem

Two different mistakes, both about DRY:

1. **Duplicated knowledge.** The 21% VAT rule appears in `OrderPricing` (`* 1.21m`) and in `InvoicePrinter`
   (`* 0.21m`, plus the literal `"21%"`). When VAT changes, someone updates one place and invoices disagree with totals.
2. **Wrong DRY (coincidental duplication merged).** SKUs (catalog) and coupon codes (marketing) are both
   "8 uppercase alphanumerics" *today*, so they share `CodeValidator.IsValidCode`. When marketing allows
   10-character coupons, the catalog silently changes too.

## Before

[`src/CleanCode.Before/Ex02_Dry/Pricing.cs`](../src/CleanCode.Before/Ex02_Dry/Pricing.cs)

```csharp
public decimal TotalWithTax(decimal subtotal) => Math.Round(subtotal * 1.21m, 2);          // VAT here...
public string TaxLine(decimal subtotal) => "VAT (21%): " + Math.Round(subtotal * 0.21m, 2) // ...and here

// SMELL: WRONG DRY - SKUs and coupon codes only *look* alike today
public static bool IsValidCode(string code) => code.Length == 8 && ...;
```

## After

[`src/CleanCode.After/Ex02_Dry/VatPolicy.cs`](../src/CleanCode.After/Ex02_Dry/VatPolicy.cs) ·
[`src/CleanCode.After/Ex02_Dry/Codes.cs`](../src/CleanCode.After/Ex02_Dry/Codes.cs)

```csharp
public static class VatPolicy
{
    public const decimal StandardRate = 0.21m;
    public static decimal TaxFor(decimal subtotal) => Math.Round(subtotal * StandardRate, 2, MidpointRounding.ToEven);
}

public static decimal TotalWithTax(decimal subtotal) => subtotal + VatPolicy.TaxFor(subtotal);

// Look identical, but are different knowledge -> kept separate on purpose.
public static class Sku        { public static bool IsValid(string? sku) => ...; }
public static class CouponCode { public static bool IsValid(string? couponCode) => ...; }
```

## Principle

"Every piece of **knowledge** must have a single, unambiguous, authoritative representation within a system"
(The Pragmatic Programmer). DRY is about knowledge, not about text that happens to look the same.

## Why the change

- The VAT rate and rounding now live in `VatPolicy`; totals and invoice lines cannot drift apart.
- SKU and coupon rules are split back, because they change for different reasons and are owned by different people.
- After also tightens the code rule to ASCII (`char.IsAsciiLetterUpper`), which Before did not guarantee
  for non-ASCII letters: an improved contract, identical for every tested scenario.

## Benefits

- One change point for a business rule; tests prove totals and invoice lines agree.
- Independent evolution of concepts that only look alike.

## Trade-offs

- Centralizing knowledge adds a dependency on the shared place (`VatPolicy`).
- Keeping look-alike code separate looks like duplication to reviewers (and to AI "refactor" suggestions):
  document *why* with a short comment.

## When NOT to apply

- Coincidental duplication: two snippets that look equal but represent different concepts.
- Across bounded contexts or services, a little copying beats a shared library that couples deployments.
- Test code: explicit, repeated arrange steps are often clearer than clever shared helpers.
- Rule of three: wait until the duplication is real knowledge before extracting.

## Tests

[`tests/CleanCode.Tests/Ex02_DryTests.cs`](../tests/CleanCode.Tests/Ex02_DryTests.cs) checks totals, tax lines
and code validation against both versions, and that totals and tax lines always agree.
