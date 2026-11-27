# 19 · Reviewing AI-generated code

## Problem

An assistant generated a `CheckoutService`. It compiles, the names are good, the comments are confident
("Thread-safe and highly performant", "RFC 5322 compliant validation"). It also contains defects that a
quick skim will not catch. AI output must be reviewed with the same (or higher) rigour as a junior colleague's PR:
plausible is not the same as correct.

## Before

[`src/CleanCode.Before/Ex19_AiCodeReview/CheckoutService.cs`](../src/CleanCode.Before/Ex19_AiCodeReview/CheckoutService.cs)

```csharp
private readonly Dictionary<string, double> _prices = ...;              // money as double
double discount = GetDiscountRateAsync(couponCode).Result;             // sync over async
public async Task<double> GetDiscountRateAsync(string couponCode)      // no CancellationToken
public async void SendConfirmation(string email, double total)         // async void
{
    try { ... if (!email.Contains("@")) throw ...; ... }                // "RFC 5322 compliant"
    catch { }                                                           // swallowed
}
public string BuildOrdersByCustomerQuery(string customerName) =>
    "SELECT Id, Total FROM Orders WHERE CustomerName = '" + customerName + "'";   // SQL injection
var token = CancellationToken.None;  // "cancels automatically after the default HttpClient timeout" (it never cancels)
public DateTime ConfirmedAtUtc() => DateTime.Now;                       // local time named "Utc"
```

(The SQL is a sketch: there is no database in this repository. The defect is in the string it builds.)

## Review report

Severity scale: **Critical** (exploitable / data loss / crash) · **High** (incorrect results or production
incident likely) · **Medium** (reliability or maintainability problem under realistic conditions) · **Low**
(misleading or fragile, limited impact) · **Informational** (style / suggestion). Confidence = how sure the reviewer is
that the finding is real *in this context* (High: reproduced or certain by language semantics; Medium: depends on hosting/usage).

| # | Severity | Confidence | Finding | Evidence | Fix in After |
|---|---|---|---|---|---|
| 1 | Critical | High | SQL injection: query built by concatenating `customerName` | `"... WHERE CustomerName = '" + customerName + "'"`; test injects `x' OR '1'='1` | Constant SQL text + parameter `@customerName` (`SqlQuery` record) |
| 2 | Critical | High | `async void SendConfirmation`: caller cannot await, observe failures or know completion; an exception escaping it crashes the process | Signature | `Task SendConfirmationAsync(..., CancellationToken)` |
| 3 | High | High | Swallowed exception: `catch { }` hides invalid email and delivery failures; customer silently gets no confirmation | Empty catch block | Validate up front (`ArgumentException`), let delivery failures propagate |
| 4 | High | High | Money as `double`: binary floating point cannot represent 1.10 exactly; sums drift (`1.10 × 3 = 3.3000000000000003`) | Test `Double_money_accumulates_binary_rounding_errors` | `decimal` everywhere + explicit `MidpointRounding` |
| 5 | High | Medium | Sync-over-async `.Result`: deadlock risk under a `SynchronizationContext` (UI, legacy ASP.NET), thread-pool starvation under load in ASP.NET Core | `GetDiscountRateAsync(couponCode).Result` (the test needs `Task.Run` to call it safely) | `async`/`await` all the way |
| 6 | Medium | High | Hallucination-like API misuse: comment claims `CancellationToken.None` cancels after the HttpClient timeout; `None` can never be cancelled, so there is no timeout at all | `GetDiscountWithTimeoutAsync` | Real timeout: `CancellationTokenSource(timeout, timeProvider)` linked with the caller's token |
| 7 | Medium | High | Missing `CancellationToken`: aborted HTTP requests keep consuming resources | `GetDiscountRateAsync(string)` | `CancellationToken` parameter on every async method |
| 8 | Medium | High | `DateTime.Now` returned from a method named `ConfirmedAtUtc`: local time, not UTC; not testable | `ConfirmedAtUtc()` | `TimeProvider.GetUtcNow()` (injected; fixed in tests) |
| 9 | Low | High | Hallucination-like claim: `Contains("@")` is not RFC 5322 validation | Comment vs. code | `MailAddress.TryCreate` (still not full RFC 5322, and the code doesn't claim it is) |
| 10 | Low | Medium | Public mutable field `SentEmails` used as a side channel for tests | `public List<string> SentEmails` | Injected `IEmailSender` (justified interface: real I/O boundary) |
| 11 | Informational | High | Comment "Thread-safe and highly performant" is unverified marketing; no concurrency or benchmark evidence | Comment on `CalculateTotal` | Removed; claims belong in benchmarks/tests ([18](18-modern-performance.md)) |

## After

[`src/CleanCode.After/Ex19_AiCodeReview/CheckoutService.cs`](../src/CleanCode.After/Ex19_AiCodeReview/CheckoutService.cs)

```csharp
public static async Task<decimal> CalculateTotalAsync(IReadOnlyCollection<string> skus, string? couponCode, CancellationToken cancellationToken)
{
    var subtotal = Subtotal(skus);
    var discountRate = await GetDiscountRateAsync(couponCode, cancellationToken);
    return Math.Round(subtotal - (subtotal * discountRate), 2, MidpointRounding.ToEven);
}

public async Task SendConfirmationAsync(string email, decimal total, CancellationToken cancellationToken)
{
    if (!MailAddress.TryCreate(email, out var address))
        throw new ArgumentException($"'{email}' is not a valid email address.", nameof(email));
    await emailSender.SendAsync(address.Address, FormattableString.Invariant($"Order confirmed: {total:0.00} EUR"), cancellationToken);
}

public static SqlQuery BuildOrdersByCustomerQuery(string customerName) =>
    new("SELECT Id, Total FROM Orders WHERE CustomerName = @customerName",
        new Dictionary<string, object> { ["@customerName"] = customerName });
```

## Principle

Treat AI output as an untrusted contribution: review it against a checklist, demand evidence (tests, benchmarks),
and give findings a severity and a confidence so the team fixes the right things first.

A practical checklist for .NET code from assistants:

- **Security**: string-built SQL/commands/paths, secrets in code, missing authorization.
- **Async**: `async void`, `.Result`/`.Wait()`, missing `CancellationToken`, fire-and-forget without error handling.
- **Errors**: empty `catch`, catch-all, `throw ex;`, exceptions for expected outcomes.
- **Correctness**: `double` for money, `DateTime.Now`, culture-sensitive formatting/parsing, off-by-one at boundaries.
- **Hallucinations**: APIs that don't exist, or real APIs used with invented semantics; verify against the docs (e.g. Microsoft Learn).
- **Unverified claims** in comments ("thread-safe", "fast", "compliant").
- **Overengineering** ([14](14-overengineering.md)) and missing tests.

## Why the change

Each fix maps 1:1 to a finding above, and the important ones are pinned by tests.

## Benefits

- Defects are found in review, not in production.
- Severity + confidence makes the review actionable and keeps discussions factual.
- The After version is testable: time, e-mail delivery and cancellation are all controllable.

## Trade-offs

- Thorough review takes time; the speed gained by generating code is partly spent verifying it. That is the deal.
- An `IEmailSender` interface is added — justified by real I/O, unlike the interfaces in [14](14-overengineering.md).

## When NOT to apply

- Never skip review of AI code that reaches production. For throw-away spikes, a lighter review is fine — but
  delete the spike instead of promoting it.

## Tests

[`tests/CleanCode.Tests/Ex19_AiCodeReviewTests.cs`](../tests/CleanCode.Tests/Ex19_AiCodeReviewTests.cs): totals agree
for the happy path (Before called through `Task.Run` precisely because of finding #5); `double` drift is demonstrated;
injected SQL stays a parameter value; confirmation is awaitable and reaches a fake sender; invalid email and delivery
failures propagate; cancellation is honoured; time comes from `TimeProvider`.
