# 09 · DIP (Dependency Inversion Principle)

## Problem

`CheckoutService` (business policy) creates a concrete `BankApiGateway` (network detail) with `new`, and reads
`DateTime.UtcNow` directly. You cannot switch banks, cannot test checkout without "calling the bank", and the
"cart expires after 30 minutes" rule cannot be tested at its boundary.

## Before

[`src/CleanCode.Before/Ex09_Dip/CheckoutService.cs`](../src/CleanCode.Before/Ex09_Dip/CheckoutService.cs)

```csharp
private readonly BankApiGateway _gateway = new BankApiGateway();

public string Pay(string cardToken, decimal amount, DateTime cartCreatedAtUtc)
{
    if (DateTime.UtcNow - cartCreatedAtUtc > TimeSpan.FromMinutes(30)) return "Expired";
    return _gateway.Charge(cardToken, amount) ? "Approved" : "Declined";
}
```

## After

[`CheckoutService.cs`](../src/CleanCode.After/Ex09_Dip/CheckoutService.cs) ·
[`SandboxBankGateway.cs`](../src/CleanCode.After/Ex09_Dip/SandboxBankGateway.cs)

```csharp
public interface IPaymentGateway
{
    bool Charge(string cardToken, decimal amount);
}

public sealed class CheckoutService(IPaymentGateway paymentGateway, TimeProvider timeProvider)
{
    public CheckoutOutcome Pay(string cardToken, decimal amount, DateTimeOffset cartCreatedAt)
    {
        if (timeProvider.GetUtcNow() - cartCreatedAt > CartLifetime) return CheckoutOutcome.Expired;
        return paymentGateway.Charge(cardToken, amount) ? CheckoutOutcome.Approved : CheckoutOutcome.Declined;
    }
}
```

## Principle

High-level modules should not depend on low-level modules; both should depend on abstractions, and the
abstraction is owned by the high-level side. Invert the *source-code* dependency, not the flow of control.

## Why the change

- The payment gateway is a **real boundary** (network, vendor, cost, failures): it deserves an abstraction.
  The bank adapter (`SandboxBankGateway`) now depends on the checkout's interface.
- Time is a dependency too: `TimeProvider` (built into .NET 8+) replaces `DateTime.UtcNow`; tests use a fixed clock.
  No custom `IClock` needed.
- A typed `CheckoutOutcome` replaces magic strings.
- Note what was **not** abstracted: the 30-minute rule and arithmetic are pure policy and stay concrete.

## Benefits

- Deterministic tests at the exact boundary (30 vs 31 minutes); a test proves expired carts never reach the bank.
- Banks can be swapped or decorated (retries, logging) without touching checkout.

## Trade-offs

- One interface and a DI registration more; one extra hop when navigating code.
- Abstractions over unstable vendor APIs can leak; keep them small and business-shaped.

## When NOT to apply

- Pure, in-process logic (pricing, tax, formatting): inject nothing, just call it.
- Single implementation with no I/O and no test seam need: an interface is ceremony ("interface for every class" anti-pattern).
- Stable framework types (`TimeProvider`, `ILogger<T>`, `HttpClient` via factory) are already the abstraction; do not wrap them again.

## Tests

[`tests/CleanCode.Tests/Ex09_DipTests.cs`](../tests/CleanCode.Tests/Ex09_DipTests.cs) runs the same approval and
expiry scenarios against both versions (Before can only use the real clock) and adds fake-clock boundary tests.
