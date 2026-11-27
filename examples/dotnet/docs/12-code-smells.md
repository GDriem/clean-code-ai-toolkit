# 12 · Code Smells

## Problem

One order-processing method concentrates several classic smells. Each one is harmless-looking on its own;
together they make the method fragile and hard to call correctly.

| Smell | Where | Risk |
|---|---|---|
| Long parameter list | `ProcessOrder` takes 10 parameters | Swapping two `string`s or two `bool`s compiles fine |
| Primitive obsession | email, SKU, currency as `string`; money as bare `decimal` | Validation repeated everywhere; EUR + USD silently added |
| Flag arguments | `isVip`, `applyTax`, `sendEmail` | Each flag means "this method does two things"; `true, false, true` is unreadable |
| Feature envy | discount/tax rules read `customer.YearsActive`, `customer.TotalSpent`, `customer.Country` | Customer rules live far from the customer |
| Magic return value | `-1` means "invalid input" | Callers forget to check and charge `-1` |
| Hidden side effect / output parameter | e-mail sent behind a flag; `List<string> log` passed in to be mutated | Surprising behaviour, hard to test |

## Before

[`src/CleanCode.Before/Ex12_CodeSmells/OrderProcessor.cs`](../src/CleanCode.Before/Ex12_CodeSmells/OrderProcessor.cs)

```csharp
public decimal ProcessOrder(Customer customer, string email, string sku, decimal unitPrice, string currency,
    int quantity, bool isVip, bool applyTax, bool sendEmail, List<string> log)
{
    if (email == null || !email.Contains("@") || ...) { log.Add("invalid email"); return -1; }
    ...
    if (customer.YearsActive >= 5) { discountRate = 0.10m; } else if (customer.TotalSpent > 1000) { ... }
    if (isVip) { discountRate = discountRate + 0.05m; }
    ...
    if (sendEmail) { SentEmails.Add(...); }
    return total;
}
```

## After

[`src/CleanCode.After/Ex12_CodeSmells/ValueObjects.cs`](../src/CleanCode.After/Ex12_CodeSmells/ValueObjects.cs) ·
[`src/CleanCode.After/Ex12_CodeSmells/OrderPricing.cs`](../src/CleanCode.After/Ex12_CodeSmells/OrderPricing.cs)

```csharp
public readonly record struct Email { public static bool TryParse(string? candidate, out Email? email) ... }
public readonly record struct Money(decimal Amount, string Currency) { /* + and - refuse mixed currencies */ }

public sealed record Customer(Email Email, string Country, int YearsActive, decimal TotalSpent,
    bool IsVip = false, bool IsTaxExempt = false)
{
    public decimal DiscountRate { get { ... } }   // the rule lives with the data it uses
    public decimal TaxRate => IsTaxExempt ? 0m : Country == "ES" ? 0.21m : 0.20m;
}

public static OrderQuote Quote(Customer customer, OrderLine line) { ... }      // 2 parameters, no flags
public static string ConfirmationMessage(Customer customer, OrderLine line, OrderQuote quote) => ...;
```

## Principle

Code smells are *symptoms*, not bugs: a hint that a design decision is missing. The standard cures:

- Long parameter list → **Introduce Parameter Object** / pass whole objects (`Customer`, `OrderLine`).
- Primitive obsession → **Value objects** (`Email`, `Sku`, `Money`) that can only exist in a valid state.
- Flag arguments → model the fact in the domain (`IsVip`, `IsTaxExempt`) or split into separate operations (pricing vs. notification).
- Feature envy → **Move Method** to the class that owns the data (`Customer.DiscountRate`).
- Magic values → types that make the invalid state unrepresentable.

## Why the change

- `Email.TryParse` validates once; an invalid email cannot reach pricing at all, so `-1` disappears.
- `Money` keeps amount and currency together and throws on `EUR + USD` (a programming error).
- `Quote` returns an `OrderQuote` value; sending an e-mail is the caller's explicit decision.
- `VIP` and `tax exempt` are facts about the customer, not booleans every caller must remember.

## Benefits

- Call sites are self-describing; the compiler catches swapped arguments.
- Rules are found where you expect them (`Customer`), so they are tested and changed in one place.
- Pricing is a pure function: deterministic and trivially testable.

## Trade-offs

- More (small) types. Each must earn its place: `Sku` is a thin wrapper and could be skipped in a tiny app.
- Value objects need serialization/EF Core mapping work at the boundaries.
- Moving behaviour into entities can be overdone ("god entity"); keep cross-aggregate rules in services.

## When NOT to apply

- Throw-away scripts and prototypes.
- A parameter list of 3–4 well-named, differently-typed parameters is fine.
- A boolean that is genuinely data (e.g. `IsTaxExempt` stored on the customer) is not a flag argument.

## Tests

[`tests/CleanCode.Tests/Ex12_CodeSmellsTests.cs`](../tests/CleanCode.Tests/Ex12_CodeSmellsTests.cs): same totals
for loyal / VIP / tax-exempt customers in Before and After; invalid emails give `-1` in Before and cannot be parsed in
After; the confirmation message is now an explicit, pure function; `Money` refuses mixed currencies; `OrderLine`
rejects a zero quantity.
