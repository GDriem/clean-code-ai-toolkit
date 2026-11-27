# 07 · LSP (Liskov Substitution Principle)

## Problem

`Payment` promises that every payment can be `Refund()`ed. `GiftCardPayment` cannot honor that, so it throws
`NotSupportedException`. Every client that works with `Payment` must now know about gift cards and add
`if (payment is GiftCardPayment)` checks, or crash in production.

## Before

[`src/CleanCode.Before/Ex07_Lsp/Payments.cs`](../src/CleanCode.Before/Ex07_Lsp/Payments.cs)

```csharp
public class GiftCardPayment : Payment
{
    public override string Refund() => throw new NotSupportedException("Gift card payments cannot be refunded");
}

// client
if (payment is GiftCardPayment) { results.Add("Issued ... as store credit"); continue; }
results.Add(payment.Refund());
```

## After

[`src/CleanCode.After/Ex07_Lsp/Payments.cs`](../src/CleanCode.After/Ex07_Lsp/Payments.cs)

```csharp
/// Contract: every payment can be reversed, and reversing never throws.
public abstract record Payment(decimal Amount) { public abstract string Reverse(); }

public sealed record CardPayment(decimal Amount) : Payment(Amount)
{
    public override string Reverse() => $"Refunded {Amount:0.00} to card";
}

public sealed record GiftCardPayment(decimal Amount) : Payment(Amount)
{
    public override string Reverse() => $"Issued {Amount:0.00} as store credit";
}

public static IReadOnlyList<string> RefundOrder(IEnumerable<Payment> payments) =>
    [.. payments.Select(payment => payment.Reverse())];
```

## Principle

Subtypes must be usable through the base type without the client knowing the difference.
A subtype must not strengthen preconditions, weaken postconditions, or throw where the base promises success.

## Why the change

- The base contract was wrong: "refund to the original method" is not universal. The real, universal
  business operation is "reverse the payment"; *how* is the subtype's decision.
- The type check moved out of the client and into polymorphism; adding a new payment kind no longer edits `RefundService`.

## Benefits

- No surprise exceptions through the base type; clients are simpler.
- Every subtype can be verified with the same contract test (see `AllPaymentKinds`).

## Trade-offs

- Redesigning a contract may ripple to callers that relied on the old name or semantics.
- Sometimes the honest answer is *not* inheritance: if a capability is optional, model it as a separate
  interface (e.g. `IRefundable`) instead of forcing it into the base type (see also ISP, 08).

## When NOT to apply

- `NotSupportedException` is acceptable when the base contract explicitly says the operation is optional
  and exposes a capability check (like `Stream.CanSeek` / `Stream.Seek`). Then it is part of the contract.
- Sealed hierarchies matched exhaustively with `switch` (discriminated-union style) do not rely on substitutability.

## Tests

[`tests/CleanCode.Tests/Ex07_LspTests.cs`](../tests/CleanCode.Tests/Ex07_LspTests.cs) checks that a mixed refund
gives the same result in both versions, that Before throws through the base type, and that every After
payment kind honors the contract.
