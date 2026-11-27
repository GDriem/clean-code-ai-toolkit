# 14 · Overengineering

## Problem

Requirement: *"10% off orders of 100 or more; coupon `WELCOME5` takes 5 off; never below zero."*

Asked for an "enterprise-grade, scalable" solution, an AI assistant (or an eager human) produced a generic
repository, an entity interface, a context object with an unused `Metadata` dictionary, a strategy interface,
a generic abstract base strategy with casts, two concrete strategies, a factory interface, a factory that
fills a repository in its constructor, a service interface and a service. About 120 lines and 12 types
for two `if`s.

## Before

[`src/CleanCode.Before/Ex14_Overengineering/DiscountFramework.cs`](../src/CleanCode.Before/Ex14_Overengineering/DiscountFramework.cs)

```csharp
var service = new DiscountCalculationService(
    new DiscountStrategyFactory(new GenericRepository<IDiscountStrategy>()));
var total = service.CalculateDiscountedTotal(new DiscountContext { Subtotal = 120m, CouponCode = "WELCOME5" });
```

## After

[`src/CleanCode.After/Ex14_Overengineering/Discounts.cs`](../src/CleanCode.After/Ex14_Overengineering/Discounts.cs)

```csharp
public static decimal ApplyTo(decimal subtotal, string? couponCode)
{
    var volumeDiscount = subtotal >= VolumeThreshold ? subtotal * VolumeRate : 0m;
    var couponDiscount = couponCode == WelcomeCoupon ? WelcomeCouponAmount : 0m;
    return Math.Max(subtotal - volumeDiscount - couponDiscount, 0m);
}
```

## Principle

KISS and YAGNI: build the simplest thing that satisfies today's requirement and keep it easy to change.
Patterns are answers to forces (variation, extension by third parties, runtime configuration); without the force,
a pattern is just cost.

## Why the change

- Every abstraction in the Before code has exactly one implementation and no variation point that anyone asked for.
- `GenericRepository<T>` over an in-memory list adds a persistence concept to a pure calculation.
- `DiscountStrategyBase<TContext>` casts `(TContext)context`: generics that add a runtime failure mode.
- The `Metadata` dictionary is speculative generality: never read, never written.

## Benefits

- 10 lines instead of ~120; one place to read the rule.
- A pure function: deterministic, no setup to test, no DI registrations.
- Easier for humans **and** AI assistants to modify correctly — less context to load.

## Trade-offs

- When real variation arrives (campaigns configured by marketing at runtime, plug-ins per country), you will
  need to introduce an abstraction. That's fine: refactor *then*, with the real requirement in hand.
- Some teams mandate interfaces for DI everywhere; push back where there is a single implementation and
  no I/O boundary.

## When NOT to apply

- When the variation is real and present: several discount types defined in configuration, A/B tests, or
  third parties adding rules → a strategy/registry is justified.
- Public libraries where extension points are part of the product.
- Interfaces at true I/O boundaries (database, e-mail, payment gateway) are not overengineering — see
  [15](15-error-handling.md) and [19](19-ai-code-review.md).

## Tests

[`tests/CleanCode.Tests/Ex14_OverengineeringTests.cs`](../tests/CleanCode.Tests/Ex14_OverengineeringTests.cs) runs five
scenarios (no discount, volume discount, volume + coupon, floor at zero, case-sensitive coupon) through the whole
"framework" and through the single function: identical results.
