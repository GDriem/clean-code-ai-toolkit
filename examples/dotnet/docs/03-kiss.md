# 03 · KISS (Keep It Simple, Stupid)

## Problem

The rule is "shipping is free for premium members or orders of 50 or more; otherwise it costs 4.99".
The Before code implements it with a generic rule engine: a dictionary of prioritized lambdas over a
stringly-typed `Dictionary<string, object>` context, folded with `Aggregate`. It works, but it hides a single `||`.

## Before

[`src/CleanCode.Before/Ex03_Kiss/ShippingRuleEngine.cs`](../src/CleanCode.Before/Ex03_Kiss/ShippingRuleEngine.cs)

```csharp
_rules["threshold"] = (2, ctx => (decimal)ctx["subtotal"] >= (decimal)ctx["threshold"]);
_rules["premium"]   = (1, ctx => (bool)ctx["isPremium"]);
...
var isFree = _rules.Values
    .OrderBy(r => r.Priority)
    .Select(r => r.Rule(context))
    .Aggregate(false, (acc, next) => acc || next);
```

## After

[`src/CleanCode.After/Ex03_Kiss/Shipping.cs`](../src/CleanCode.After/Ex03_Kiss/Shipping.cs)

```csharp
public static decimal Fee(decimal subtotal, bool isPremiumMember) =>
    IsFree(subtotal, isPremiumMember) ? 0m : StandardFee;

public static bool IsFree(decimal subtotal, bool isPremiumMember) =>
    isPremiumMember || subtotal >= FreeShippingThreshold;
```

## Principle

Prefer the simplest solution that correctly solves today's problem. Complexity must be paid for by a real need.

## Why the change

- The rule fits in one expression, so it should *be* one expression.
- Strong types replace string keys, boxing and casts: typos become compile errors.
- No priority sorting, no fold: nothing to explain, nothing to debug.

## Benefits

- Readable in seconds; easy to review and to test at the boundary (49.99 / 50.00).
- Faster (no allocations) and safer (no runtime cast failures).

## Trade-offs

- Changing the rule requires a code change and a deployment, instead of "configuration".

## When NOT to apply

- When rules really are data: dozens of rules edited by non-developers, per-tenant rules, or A/B tests.
  Then a rules engine (or a feature-flag/config system) is the simple solution for *that* problem.
- Do not confuse "simple" with "easy to write": a clear domain type is simpler than a raw primitive soup.

## Tests

[`tests/CleanCode.Tests/Ex03_KissTests.cs`](../tests/CleanCode.Tests/Ex03_KissTests.cs) runs the same fee table
against the rule engine and the one-liner.
