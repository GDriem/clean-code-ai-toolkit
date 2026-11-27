# Dependency Inversion Principle (DIP)

## Intent

High-level policy (business rules) should not depend on low-level details (database, HTTP, file
system, vendor SDKs). Both should depend on abstractions, and **the abstraction is owned by the
policy side** — shaped by what the policy needs, not by what the detail offers. DIP is about the
**direction of source-code dependencies**, not about using a DI container.

## When to apply

- Business logic imports infrastructure directly, making it impossible to test without a real
  database, network or clock.
- A volatile or external dependency (payment provider, message broker, third-party API) might be
  replaced or must be isolated for resilience, security or vendor independence.
- The same policy must run against several mechanisms (CLI and HTTP; SQL and in-memory).
- Non-deterministic inputs (time, randomness, environment) make behavior hard to test.

## When not to apply

- The dependency is stable and deterministic (standard library collections, string utilities,
  math, value types). Do not wrap them.
- The application is small, the logic is trivial, and integration tests against the real
  dependency are cheap and reliable.
- An interface would have one implementation and no test uses a substitute — use the concrete type
  and introduce the abstraction later when a need appears (a mechanical refactor).
- The framework already provides the abstraction (e.g. an ORM's unit of work, a logging
  abstraction); do not wrap it again without a concrete reason.

## Frequent violations

- Domain code calling `new SqlConnection(...)`, `fetch(...)`, `DateTime.Now`, `os.environ` directly.
- Abstractions shaped like the detail (`IHttpClientWrapper` exposing headers and status codes to
  business logic) instead of like the need (`IExchangeRates.GetRate(from, to)`).
- Interfaces placed in the infrastructure project, so the core still depends on it.
- Over-correction: an `IFoo` for every class, a generic repository over an ORM, and a container
  configuration larger than the business logic.

## Incorrect example

```python
import requests
from datetime import datetime

def convert(amount, currency):
    rate = requests.get(f"https://rates.example/api/{currency}").json()["rate"]  # detail in policy
    if datetime.now().weekday() >= 5:                                           # hidden clock
        rate *= WEEKEND_MARKUP
    return amount * rate
```

## Correct example

```python
from typing import Protocol, Callable
from datetime import datetime
from decimal import Decimal

class ExchangeRates(Protocol):          # owned by the policy, shaped by its need
    def rate_for(self, currency: str) -> Decimal: ...

def convert(amount, currency, rates: ExchangeRates, now: Callable[[], datetime] = datetime.now):
    rate = rates.rate_for(currency)
    if now().weekday() >= 5:
        rate *= WEEKEND_MARKUP
    return amount * rate

# Infrastructure implements the policy's abstraction at the edge
class HttpExchangeRates:
    def rate_for(self, currency): ...
```

```csharp
// C#: constructor injection; abstraction defined next to the policy that uses it
public interface IExchangeRates { decimal RateFor(string currency); }

public sealed class CurrencyConverter(IExchangeRates rates, TimeProvider clock)
{
    public decimal Convert(decimal amount, string currency) { /* ... */ }
}
```

Note: passing a function (`now`) is often enough; not every dependency needs an interface.
Verify that types such as `TimeProvider` exist in the project's runtime version before using them.

## Trade-offs

- **Gain:** testable policy, replaceable details, clear boundaries.
- **Cost:** indirection, more types, wiring code; navigation "go to implementation" takes an extra
  step.
- Keep the number of seams proportional to real volatility: isolate I/O and external services,
  not every collaborator.

## Overengineering risks

- One interface per class "for testability" when tests do not use substitutes.
- Generic `IRepository<T>` over an ORM that already provides repository semantics.
- Introducing a DI container or a new architecture layer for a small tool.
- Mocking everything, producing tests that assert interactions instead of behavior.

## Review criteria

- Does core/business code import infrastructure, frameworks, or non-deterministic sources directly?
- Is each abstraction shaped by the consumer's need and placed on the consumer's side?
- Does each new interface have a concrete justification (second implementation, used test seam,
  external boundary, project convention)?
- Could a function parameter replace an interface with one method?
