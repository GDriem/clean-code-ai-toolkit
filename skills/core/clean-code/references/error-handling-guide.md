# Error Handling Guide

Errors are part of a function's contract. Handle them explicitly, consistently with the project's
established mechanism, and without hiding failures. Verify language- and framework-specific details
against the project's actual version and official documentation.

## Contents

- Principles
- Choosing a mechanism: exceptions vs result types vs error codes
- Validation at boundaries
- Catching: where and how
- Retries, timeouts and cleanup
- Logging and user-facing messages
- Anti-patterns
- When not to apply

## Principles

1. **Fail fast and close to the cause.** Detect invalid input or state at the boundary where it
   enters, not three layers later.
2. **Never fail silently.** An empty `catch`, a defaulted value that hides a failure, or a
   log-and-continue on corrupted state turns a clear error into a mysterious one.
3. **Be specific.** Throw/return error types that callers can distinguish (`OrderNotFound`,
   `InsufficientStock`) instead of a generic error with a message string to parse.
4. **Preserve context.** When wrapping, keep the original error as the cause and add what the
   current layer knows (which order, which file).
5. **Separate expected outcomes from bugs.** "User not found" in a lookup is an expected outcome;
   a null reference is a bug. Model the first explicitly; let the second surface.
6. **Be consistent.** One codebase, one primary mechanism per layer.

## Choosing a mechanism

| Mechanism | Fits when | Watch out for |
| --- | --- | --- |
| Exceptions | Unexpected or unrecoverable failures; the idiomatic choice in the ecosystem (C#, Python, Java) | Using them for normal control flow; catching too broadly |
| Result / Either types | Expected business failures the caller must handle; functional styles; ecosystems where it is idiomatic (Rust, Go-style returns, TS discriminated unions) | Ignoring the error branch; mixing with exceptions inconsistently; adding a library just for this |
| Optional / nullable return | "Absent" is a normal, single, unambiguous outcome (`find` with no match) | Losing the reason when several failures are possible |
| Error codes | Interop, C APIs, protocol boundaries (HTTP status, process exit codes) | Magic numbers — name them |

Do not introduce a Result-type library or a custom error framework when the project consistently
uses exceptions, or vice versa, without discussing the change.

```typescript
// Expected business outcome modeled explicitly (TypeScript discriminated union)
type WithdrawResult =
  | { ok: true; balance: Money }
  | { ok: false; reason: "insufficient-funds" | "account-frozen" };
```

```csharp
// Idiomatic C#: expected absence via Try-pattern; unexpected failure via exception
if (!int.TryParse(input, out var quantity))
    return ValidationError("Quantity must be a whole number.");

var order = repository.Find(orderId)
    ?? throw new OrderNotFoundException(orderId);
```

## Validation at boundaries

- Validate external input (HTTP requests, files, messages, CLI args, environment) at the boundary;
  inside the core, rely on types and invariants instead of re-validating everywhere.
- Validate with allow-lists (what is permitted) rather than deny-lists, especially for security.
- Return all validation errors together when the user can fix several at once (forms, APIs).
- Guard clauses keep the happy path flat:

```python
def ship(order):
    if order is None:
        raise ValueError("order is required")
    if not order.is_paid:
        raise OrderNotPaidError(order.id)
    # happy path continues unindented
```

## Catching: where and how

- Catch only where you can **do something meaningful**: retry, fall back, translate to the
  layer's vocabulary, add context, or present to the user.
- Catch the **narrowest** type that you handle. Catch-all handlers belong at the process/request
  boundary (top-level middleware, main loop), where they log and return a safe response.
- When translating, chain the cause:

```python
try:
    row = db.fetch(order_id)
except DatabaseTimeout as exc:
    raise OrderLookupFailed(order_id) from exc
```

```csharp
catch (SqlException ex)
{
    throw new OrderLookupFailedException(orderId, ex); // inner exception preserved
}
```

- Rethrow without losing the stack trace using the language's idiom (`throw;` in C#, bare `raise`
  in Python).

## Retries, timeouts and cleanup

- Retry only idempotent operations, only on transient failures, with a bounded count and backoff.
  Prefer the project's existing resilience mechanism over a hand-rolled loop.
- Set explicit timeouts on network and I/O calls.
- Release resources deterministically (`using`/`try-with-resources`/`with`/`finally`) on every path.
- Keep transactional state consistent: either complete the unit of work or roll it back.

## Logging and user-facing messages

- Log once, at the layer that handles the error — not at every layer it passes through.
- Include correlation identifiers and relevant non-sensitive context.
- Never log secrets, tokens, passwords, full card numbers or personal data beyond policy.
- User-facing messages are actionable and safe: no stack traces, SQL, file paths or internal IDs.

## Anti-patterns

| Anti-pattern | Why it hurts | Instead |
| --- | --- | --- |
| `catch {}` / `except: pass` | Hides failures | Handle, rethrow with context, or let propagate |
| Catch-log-rethrow at every layer | Duplicate noisy logs | Log at the handling boundary |
| Returning `null` / `-1` for errors | Callers forget to check; ambiguous | Specific error type or explicit result |
| Exceptions for normal flow | Costly and obscures intent | Conditional checks, Try-patterns, result types |
| Generic `throw new Exception("error")` | Callers cannot distinguish | Specific type with context |
| Error message parsing by callers | Fragile coupling | Error types or codes |
| Default value masking failure | Silent data corruption | Fail or make the fallback explicit and logged |

## When not to apply

- **Prototypes and one-off scripts:** letting errors crash with a stack trace may be the right,
  simplest behavior.
- **Best-effort side work** (metrics, telemetry, cache warmup): swallowing a failure can be
  correct — but say so in a comment and log at an appropriate level.
- **Over-wrapping:** do not create a custom exception type per function; introduce types where
  callers actually need to distinguish them.
