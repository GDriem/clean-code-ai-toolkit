# 15 · Error Handling

## Problem

Cancelling an order has three **expected** outcomes (cancelled, not found, already shipped) and one family of
**exceptional** failures (the database is down). The legacy service throws `new Exception(...)` for the
expected cases, catches *everything* with `catch (Exception)`, stores the message in a `LastError` field and
returns `false`. A lost database connection is now indistinguishable from "order not found". A batch method
swallows exceptions with an empty `catch { }`, and another method rethrows with `throw ex;`, losing the stack trace.

## Before

[`src/CleanCode.Before/Ex15_ErrorHandling/OrderCancellationService.cs`](../src/CleanCode.Before/Ex15_ErrorHandling/OrderCancellationService.cs)

```csharp
try
{
    var order = _db.Load(orderId);
    if (order == null) { throw new Exception("Order not found"); }       // expected outcome as exception
    if (order.Shipped) { throw new Exception("Order already shipped"); }
    ...
    return true;
}
catch (Exception ex) { LastError = ex.Message; return false; }           // catch-all: hides IOException too
```

## After

[`src/CleanCode.After/Ex15_ErrorHandling/OrderCancellationService.cs`](../src/CleanCode.After/Ex15_ErrorHandling/OrderCancellationService.cs)

```csharp
public CancellationOutcome Cancel(int orderId)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderId);   // programming error → exception

    var order = store.Find(orderId);                               // IOException propagates: exceptional
    if (order is null) return CancellationOutcome.NotFound;        // expected → value
    if (order.Status == OrderStatus.Shipped) return CancellationOutcome.AlreadyShipped;

    store.Save(order with { Status = OrderStatus.Cancelled });
    return CancellationOutcome.Cancelled;
}
```

## Principle

Classify every failure:

| Kind | Example | How to model it |
|---|---|---|
| Expected business outcome | order not found, already shipped, card declined | Return a value (enum, result, union — see [16](16-union-types.md)) |
| Programming error / broken contract | id `0`, `null` argument | Throw `ArgumentException` & co. (`ThrowIfNull`, `ThrowIfNegativeOrZero`) — fail fast |
| Exceptional infrastructure failure | DB down, gateway timeout, disk full | Let the exception propagate to a layer that *can* handle it (retry policy, circuit breaker, HTTP boundary) |

Rules of thumb:

- **Don't swallow.** An empty `catch` turns a failure into silent data loss.
- **Don't catch-all** (`catch (Exception)`) except at the outermost boundary (host, middleware, message loop), where
  you log and translate.
- **Catch specific exceptions** only where you can add value (retry, compensate, translate with context and the
  original as `InnerException`).
- **`throw;` not `throw ex;`** to preserve the stack trace.
- **At the HTTP boundary**, map unhandled exceptions to RFC 9457 **ProblemDetails**: `builder.Services.AddProblemDetails()`
  + `app.UseExceptionHandler()` produce a `500` `application/problem+json` without leaking stack traces. Expected outcomes
  are mapped explicitly to 4xx `ProblemDetails` (`TypedResults.Problem(...)` / `ValidationProblem(...)`).
  See [`src/CleanCode.Api/Program.cs`](../src/CleanCode.Api/Program.cs) and the `tok_gateway_down` API test.

## Why the change

- Callers can `switch` on `CancellationOutcome` and give the user a precise answer.
- Infrastructure failures reach monitoring/alerting instead of being reported as "not found".
- No mutable `LastError` field: the service is stateless and thread-safe.
- `CancelMany` returns every outcome and stops on infrastructure failure instead of hiding it.

## Benefits

- Honest signatures: the return type lists the expected outcomes.
- Exceptions regain their meaning ("something is broken"), so they are worth alerting on.
- Cheaper hot paths: no exceptions for normal control flow.

## Trade-offs

- The enum cannot carry per-outcome data; when outcomes need data, use a union ([16](16-union-types.md)).
- Callers must handle the outcome (that is the point, but it is more code than ignoring a `bool`).
- An interface (`IOrderStore`) is introduced. It is justified here: real I/O and a test double that fails like a real DB.

## When NOT to apply

- Truly exceptional situations shouldn't be turned into result values "for consistency": a `Result` that wraps a
  `SqlException` just moves the catch-all somewhere else.
- In throw-away scripts, letting everything throw is fine.
- At process boundaries a catch-all *is* correct — once, with logging, translation and no swallowing.

## Tests

[`tests/CleanCode.Tests/Ex15_ErrorHandlingTests.cs`](../tests/CleanCode.Tests/Ex15_ErrorHandlingTests.cs): Before
collapses not-found/shipped into `false`; After returns explicit outcomes; Before hides a DB failure behind `false`
(and `CancelMany` swallows it); After lets the `IOException` propagate; an invalid id is an `ArgumentOutOfRangeException`;
batch outcomes are all reported.
