# 16 · Union Types (C# 15) for expected outcomes

## Problem

Paying for an order has **four expected outcomes**: approved, declined, invalid amount, pending (manual review).
How does a method tell its caller which one happened — and make sure the caller handles all of them?
For years C# offered only imperfect answers. This example implements the *same* deterministic rules five ways,
each in its own file, so the only difference is how the outcome is communicated.

Rules (shared by all variants): amount ≤ 0 → invalid · amount > 1000 → declined ("Insufficient funds") ·
500 ≤ amount ≤ 1000 → pending · otherwise → approved.

## Before — four traditional approaches

All in [`src/CleanCode.Before/Ex16_UnionTypes/`](../src/CleanCode.Before/Ex16_UnionTypes/):

1. [`V1_ExceptionsForExpectedResults.cs`](../src/CleanCode.Before/Ex16_UnionTypes/V1_ExceptionsForExpectedResults.cs)
   ```csharp
   case "DECLINED": throw new Exception(SimulatedGateway.InsufficientFunds);
   case "PENDING":  throw new InvalidOperationException("REV-" + ...);   // pending is not an error!
   ...
   catch (Exception ex) { return "declined:" + ex.Message; }            // a timeout becomes "declined"
   ```
2. [`V2_BoolReturn.cs`](../src/CleanCode.Before/Ex16_UnionTypes/V2_BoolReturn.cs) — `bool TryProcess(decimal amount, out string authorizationCode)`: three outcomes collapse into `false`.
3. [`V3_NullReturn.cs`](../src/CleanCode.Before/Ex16_UnionTypes/V3_NullReturn.cs) — `string Process(decimal amount)` returns `null` for "anything else".
4. [`V4_TraditionalResult.cs`](../src/CleanCode.Before/Ex16_UnionTypes/V4_TraditionalResult.cs) — `Result<T>` with `IsSuccess`, `Value`, `ErrorCode`, `ErrorMessage`:
   ```csharp
   return result.ErrorCode switch
   {
       "INVALID_AMOUNT" => "invalid",
       "PENDING" => "pending:" + result.ErrorMessage,
       _ => "declined:" + result.ErrorMessage,       // a new code silently lands here
   };
   ```

## After — C# 15 union

[`src/CleanCode.After/Ex16_UnionTypes/PaymentResult.cs`](../src/CleanCode.After/Ex16_UnionTypes/PaymentResult.cs) ·
[`PaymentProcessor.cs`](../src/CleanCode.After/Ex16_UnionTypes/PaymentProcessor.cs) ·
[`PaymentResultDescriptions.cs`](../src/CleanCode.After/Ex16_UnionTypes/PaymentResultDescriptions.cs)

```csharp
public sealed record PaymentApproved(string AuthorizationCode, decimal Amount);
public sealed record PaymentDeclined(string Reason);
public sealed record InvalidAmount(decimal Amount, string Reason);
public sealed record PaymentPending(string ReviewReference, DateTimeOffset ReviewDeadline);

public union PaymentResult(PaymentApproved, PaymentDeclined, InvalidAmount, PaymentPending);

// Producing: implicit conversion from each case type
if (amount <= 0) return new InvalidAmount(amount, "Amount must be positive");

// Consuming: exhaustive switch, no default arm
public static string Describe(PaymentResult result) => result switch
{
    PaymentApproved approved => $"approved:{approved.AuthorizationCode}",
    PaymentDeclined declined => $"declined:{declined.Reason}",
    InvalidAmount => "invalid",
    PaymentPending pending => $"pending:{pending.ReviewReference}",
};
```

Delete the `PaymentPending` arm and the compiler reports (verified with SDK 11.0.100):

```
warning CS8509: The switch expression does not handle all possible values of its input type
(it is not exhaustive). For example, the pattern 'PaymentPending' is not covered.
```

This repository builds with `TreatWarningsAsErrors`, so that warning **breaks the build**. Adding a fifth
outcome tomorrow lists every place in the code base that must decide what to do with it — including the HTTP
mapping in [`src/CleanCode.Api/PaymentEndpoints.cs`](../src/CleanCode.Api/PaymentEndpoints.cs).

### Facts worth knowing

- `union PaymentResult(...)` generates a **struct** with an `object? Value` property; type patterns test the contents.
- `default(PaymentResult)` has `null` contents. If defaults can reach a switch (e.g. uninitialized fields or arrays),
  add a `null =>` arm. Here every `PaymentResult` comes from `Process`, so none is needed.
- Value-type case types are **boxed** in `Value`. For hot paths, a custom union
  (`[System.Runtime.CompilerServices.Union]` + `IUnion`, with non-boxing `HasValue`/`TryGetValue` members) avoids it.
  Measure before bothering.
- For a closed *hierarchy* of related types (e.g. payment methods) see `closed` classes in [17](17-pattern-matching.md).

## Comparison

| Approach | Outcomes visible in the signature? | Carries per-outcome data? | Compiler forces handling all cases? | Cost on expected path | Main risk |
|---|---|---|---|---|---|
| 1. Exceptions for expected results | No (must read the code/docs) | Only via message/subclass | No | High (throw/catch, stack trace) | Catch-all hides real failures; "pending" modelled as error |
| 2. `bool` + `out` | Partially (success/failure only) | Only on success | No | Minimal | Reason lost: invalid/declined/pending all `false` |
| 3. `null` return | No | No | Only nullability warnings, not outcomes | Minimal | Forgotten null check → `NullReferenceException` later |
| 4. Traditional `Result<T>` | Success vs. failure | String code + message | No (string switch with default) | Low (allocation) | Typos in codes compile; new codes fall into `default` |
| 5. **C# 15 union** | **Yes, every case by type** | **Yes, each case its own record** | **Yes (CS8509)** | Low (struct; case records allocate as usual) | Needs C# 15 / .NET 11; boxing of value-type cases |

## Exceptions are still right for truly exceptional failures

Unions model **expected** outcomes. A gateway timeout, a lost DB connection or a bug are not outcomes the
caller can meaningfully choose between — they should still be exceptions, propagating to a layer that can retry,
alert, or translate them (in the API: `UseExceptionHandler` → `500` ProblemDetails). Don't add a `GatewayTimeout`
case "to avoid exceptions": you would force every caller to handle infrastructure, and you would end up
with a catch-all in the producer. See [15](15-error-handling.md) and the `tok_gateway_down` API test.

## Principle

Make illegal states unrepresentable and make the compiler check that every legal state is handled.

## Why the change

- The signature `PaymentResult Process(decimal amount)` documents all outcomes.
- Each case carries exactly its data (`ReviewDeadline` only exists for pending; it comes from `TimeProvider`).
- No exceptions on the expected path; no stringly-typed codes; no `null`.

## Benefits

- Exhaustiveness checking turns "we forgot to handle pending" from a production incident into a build error.
- The HTTP mapping is one `switch` expression (see the API).
- Works naturally with records, property patterns and `or` patterns (`PaymentDeclined or InvalidAmount => true`).

## Trade-offs

- Requires C# 15 / .NET 11; libraries targeting older frameworks can't expose unions.
- Serialization: a union is not automatically JSON-friendly; map cases to DTOs/HTTP results at the boundary (as the API does).
- Value-type cases box unless you write a custom union.

## When NOT to apply

- Only two outcomes with no data (`bool TryParse`-style APIs are idiomatic and fine).
- Truly exceptional failures (see above).
- Public APIs consumed from other .NET languages or older C# versions — prefer a conventional result type there.

## Tests

[`tests/CleanCode.Tests/Ex16_UnionTypesTests.cs`](../tests/CleanCode.Tests/Ex16_UnionTypesTests.cs) runs seven amounts
(approved ×2, pending ×2 including the boundary 1000, declined, invalid ×2) through all five variants. V1, V4 and V5 give
identical descriptions; V2 and V3 can only tell "approved" from "something else". Extra tests show case data
(`ReviewDeadline` from a fixed `TimeProvider`) and implicit conversion from a case type.
