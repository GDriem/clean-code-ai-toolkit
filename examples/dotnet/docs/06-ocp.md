# 06 · OCP (Open/Closed Principle)

## Problem

Marketing launches a new discount campaign every few weeks. Each one means editing the same `switch`
in `DiscountCalculator`, re-testing every existing campaign, and redeploying the checkout. Campaigns are
magic strings, so a typo is a runtime exception.

## Before

[`src/CleanCode.Before/Ex06_Ocp/DiscountCalculator.cs`](../src/CleanCode.Before/Ex06_Ocp/DiscountCalculator.cs)

```csharp
switch (discountType)
{
    case "none": discount = 0; break;
    case "gold": discount = subtotal * 0.10m; break;
    case "employee": discount = subtotal * 0.30m; break;
    case "blackfriday": discount = subtotal >= 100 ? 20m : 0m; break;
    // next sprint: "summer", "first-order", "bundle"... all land here.
    default: throw new ArgumentException("Unknown discount " + discountType);
}
```

## After

[`src/CleanCode.After/Ex06_Ocp/Discounts.cs`](../src/CleanCode.After/Ex06_Ocp/Discounts.cs)

```csharp
public interface IDiscountPolicy
{
    decimal DiscountFor(decimal subtotal);
}

public sealed class PercentageDiscount : IDiscountPolicy { /* validates rate in [0, 1] */ }
public sealed class AmountOffAboveThreshold(decimal minimumSubtotal, decimal amountOff) : IDiscountPolicy { ... }

public static decimal ApplyDiscount(decimal subtotal, IDiscountPolicy policy) =>
    Math.Max(0m, subtotal - policy.DiscountFor(subtotal));
```

## Principle

Software entities should be open for extension but closed for modification: add behavior by adding code
at a well-chosen extension point, not by editing stable code.

## Why the change

- The axis of change (campaigns) became a seam: `IDiscountPolicy`.
- `Checkout.ApplyDiscount` (including the "never below zero" rule) no longer changes per campaign.
- Policies are parameterized (`PercentageDiscount(0.10m)`), so "gold" and "employee" are data, not new branches.
- Constructors validate their inputs (a 110% discount is rejected).

## Benefits

- New campaign = new small class (or new parameters) + its own test; existing behavior untouched.
- Each policy is trivially unit-testable.

## Trade-offs

- An interface and several types instead of one method; you need a composition point that maps
  "which campaign applies" to a policy (in the tests it is a small switch: that is the composition root).

## When NOT to apply

- **When a simple `switch` is better:** the set of cases is closed and changes rarely, e.g. a fixed enum:

  ```csharp
  static decimal ShippingFee(ShippingMethod method) => method switch
  {
      ShippingMethod.Standard => 4.99m,
      ShippingMethod.Express  => 9.99m,
      _ => throw new UnreachableException(),
  };
  ```

  A switch expression keeps all cases in one place, is exhaustive-checked, and is easier to read than
  three classes and an interface.
- When you do not yet know the axis of change: guessing extension points is YAGNI (see 04).

## Tests

[`tests/CleanCode.Tests/Ex06_OcpTests.cs`](../tests/CleanCode.Tests/Ex06_OcpTests.cs) runs every legacy
campaign against both versions and adds a new campaign without touching `Checkout`.
