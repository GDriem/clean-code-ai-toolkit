# 17 · Pattern Matching

## Problem

Fees depend on the payment method (card brand, bank transfer, wallet provider, gift card) and on the amount.
The legacy code expresses this with nested `if/else`, `is` checks followed by casts, a type check by **name
string** (`GetType().Name == "BankTransfer"`) and a final `throw new NotSupportedException()` for "unknown" methods —
a runtime failure for something the compiler could know. A second method inspects the shape of a SKU list with
index arithmetic.

## Before

[`src/CleanCode.Before/Ex17_PatternMatching/PaymentFees.cs`](../src/CleanCode.Before/Ex17_PatternMatching/PaymentFees.cs)

```csharp
if (method is Card)
{
    var card = (Card)method;
    if (card.Brand == "AMEX") { return Math.Round(amount * 0.035m, 2); }
    else { if (amount >= 1000) { return 15m; } else { return Math.Round(amount * 0.015m, 2); } }
}
else if (method.GetType().Name == "BankTransfer") { ... }
...
else { throw new NotSupportedException("Unknown payment method " + method.GetType().Name); }
```

## After

[`src/CleanCode.After/Ex17_PatternMatching/PaymentMethod.cs`](../src/CleanCode.After/Ex17_PatternMatching/PaymentMethod.cs) ·
[`PaymentFees.cs`](../src/CleanCode.After/Ex17_PatternMatching/PaymentFees.cs)

```csharp
public closed record class PaymentMethod;                     // C# 15: closed hierarchy
public sealed record class Card(string Brand, string Last4) : PaymentMethod;
public sealed record class BankTransfer(string Iban) : PaymentMethod;
public sealed record class Wallet(string Provider) : PaymentMethod;
public sealed record class GiftCard(decimal Balance) : PaymentMethod;

public static decimal CalculateFee(PaymentMethod method, decimal amount) => (method, amount) switch
{
    (Card { Brand: "AMEX" }, _) => Round(amount * 0.035m),   // property pattern
    (Card, >= 1000m) => CardFeeCap,                           // relational pattern
    (Card, _) => Round(amount * 0.015m),
    (BankTransfer, < 100m) => 1m,
    (BankTransfer, _) => 0m,
    (Wallet { Provider: "PayPal" }, _) => Round((amount * 0.029m) + 0.30m),
    (Wallet, _) => Round(amount * 0.02m),
    (GiftCard, _) => 0m,
};                                                            // exhaustive: no "_ => throw"

public static string SummarizeSkus(IReadOnlyList<string> skus) => skus switch
{
    [] => "empty order",                                      // list patterns
    [var only] => $"single item: {only}",
    [var first, var second] => $"two items: {first}, {second}",
    [var first, .., var last] => ...,
};
```

## Principle

Express *what* the data looks like, not *how* to interrogate it. Switch expressions with type, property,
relational, tuple and list patterns turn decision tables into code that reads like the table.
A **closed hierarchy** (C# 15 `closed` modifier) tells the compiler the full set of direct descendants, so a switch
over it is exhaustive without a default arm — the same safety unions give in [16](16-union-types.md), but for a family
of related types that share a base.

## Why the change

- No casts, no `as` + null check, no type names as strings (which break silently on rename).
- Order of arms is the priority of the rules, visible at a glance.
- Adding `Crypto : PaymentMethod` makes every non-exhaustive switch a build error (CS8509 + `TreatWarningsAsErrors`),
  instead of a `NotSupportedException` in production.
- `BankTransfer { Iban: [var a, var b, var c, var d, ..] }` also fixes a latent bug: the legacy `Substring(0, 4)`
  throws for IBANs shorter than 4 characters; the pattern simply falls through to the next arm.

## Benefits

- Fewer lines, fewer branches to test mentally, compiler-checked completeness.
- Records give value equality and concise construction for free.

## Trade-offs

- Long switch expressions can become a wall of patterns; extract helpers or split by concern if a table grows beyond one screen.
- `closed` requires C# 15 and all direct descendants in the same assembly — fine for a domain model, not for a plug-in model.
- Behaviour now lives *outside* the types (functional style). If each payment method had lots of behaviour,
  virtual methods (polymorphism) could be the better fit. Pattern matching shines when operations change more often than types.

## When NOT to apply

- Open extension points (third parties add subclasses): use polymorphism / interfaces, not `closed`.
- Two-branch decisions: an `if` is perfectly readable.
- Don't chase cleverness: nested recursive patterns five levels deep are harder to read than a well-named method.

## Tests

[`tests/CleanCode.Tests/Ex17_PatternMatchingTests.cs`](../tests/CleanCode.Tests/Ex17_PatternMatchingTests.cs) checks eight
fee scenarios (AMEX, VISA, VISA capped, bank transfer under/over 100, PayPal, other wallet, gift card), four
descriptions and four list shapes against Before and After.
