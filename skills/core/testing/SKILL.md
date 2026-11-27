---
name: testing
description: >-
  Design, write and review automated tests that are deterministic, readable and focused on behavior:
  unit, integration, end-to-end, regression and (when it adds value) BDD-style tests. Covers test
  naming, Arrange-Act-Assert, test data builders, mocking at boundaries, fakes vs mocks, edge cases,
  meaningful assertions and controlling time, randomness, ordering and network. Use when adding or
  changing behavior, fixing a bug (write the failing regression test first), reviewing test code,
  choosing a test level or tool, or dealing with flaky, slow or brittle tests. Keywords: unit test,
  integration test, e2e, TDD, mock, stub, fake, fixture, flaky, coverage, xUnit, NUnit, Jest, Vitest,
  pytest, JUnit, Playwright, Testcontainers.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# Testing

## Purpose

Produce tests that give fast, trustworthy feedback about **observable behavior**, survive refactoring,
and document intent. A test suite is production code for the team: keep it simple, explicit and
maintainable. Prefer few, meaningful tests over many shallow ones.

## When to use

- Adding a feature or changing behavior.
- Fixing a bug: reproduce it with a failing test before fixing it.
- Reviewing or refactoring test code; deciding which test level or tool to use.
- Investigating flaky, slow or brittle tests.

## When not to use

- Throwaway spikes and prototypes explicitly marked as such (add tests if they survive).
- Pure configuration or generated code with no logic — test it through a higher-level test instead.
- Do not add tests only to raise a coverage number.

## Workflow

1. **Detect the existing setup.** Find the test framework, runner, assertion and mocking libraries,
   folder layout and naming conventions already in use (see the `technology-detection` skill). Follow
   them. Do not introduce a second framework for the same job.
2. **Identify the behavior** to verify: inputs, outputs, side effects, error paths, and the contract
   other code relies on.
3. **Choose the lowest test level that gives real confidence** (see the table below).
4. **Enumerate cases**: happy path, boundaries, equivalence classes, invalid input, empty/null,
   concurrency or ordering when relevant. Open `references/test-design.md` for techniques.
5. **Write each test with Arrange-Act-Assert**, one behavior per test, a descriptive name and
   assertions on observable outcomes.
6. **Make it deterministic**: control time, randomness, ordering, environment and network.
7. **Run it and watch it fail** for the right reason (when writing it before the fix), then pass.
8. **Run the relevant suite** and report results. Never claim tests pass without running them; if
   you cannot run them, say so explicitly.

## Choosing the test level

| Level | Verifies | Use when | Avoid when |
|---|---|---|---|
| Unit | One unit of behavior (function, class, small cluster) in memory | Business rules, calculations, parsing, state transitions | The logic is trivial glue; mocking would mirror the implementation |
| Integration | Your code with a real dependency (DB, broker, file system, HTTP pipeline) | Queries, mappings, serialization, transactions, framework wiring | A unit test gives the same confidence faster |
| End-to-end | A user journey through the deployed system | A few critical paths (login, checkout, data export) | Covering every branch — e2e tests are slow and costly to maintain |
| Regression | A previously broken behavior | Every bug fix | — (always add one, at the lowest level that reproduces the bug) |
| BDD / acceptance | Business rules expressed in domain language | Stakeholders read or co-write scenarios | Only developers read them — plain tests with good names are simpler |
| Contract | Agreement between services | Independent deployment of producer and consumer | One team deploys both sides together |

A "unit" is a unit of behavior, not necessarily one class. Test through the public API.

## Rules and heuristics

- **Test behavior, not implementation.** Assert on outputs, state and externally visible effects.
  Do not test private methods directly — test them through the public API. *Exception:* a genuinely
  complex private algorithm may deserve extraction into its own unit with its own tests.
- **One behavior per test.** Multiple assertions are fine when they describe one outcome.
- **Name tests after the behavior**: `<unit>_<scenario>_<expected>` or a readable sentence
  (`returns_zero_when_cart_is_empty`). Follow the project's existing convention first.
- **Arrange-Act-Assert** with visible separation. One Act per test. *Exception:* e2e journeys may act
  several times, but keep each step's assertion explicit.
- **Meaningful assertions.** Assert specific values, not "not null" or "no exception" alone. Assert
  error type and relevant message/code for failure paths. Avoid asserting on full snapshots unless the
  whole output is the contract.
- **No logic in tests.** No loops or conditionals deciding what to assert; use parameterized/table
  tests instead.
- **Test data builders** for objects with many fields: defaults that are valid, overrides that state
  only what matters for the test. *Do not* build a builder for a type with two fields.
- **Independence.** Each test sets up its own state and can run alone, in any order, in parallel.
- **Fast feedback.** Unit tests run in milliseconds. Move slow tests to a separate category, do not
  delete them.

### Mocking

- **Mock at boundaries you own.** Wrap third-party clients (payment SDK, cloud SDK, HTTP API) in a
  small interface you control; mock or fake *that*, and cover the adapter with an integration test.
- **Don't mock what you don't own.** Mocking a library's API encodes your assumptions about it.
- **Prefer fakes** (in-memory repository, fake clock, fake message bus) over mock frameworks when the
  same double is reused in many tests. Use mocks to verify an interaction *that is the behavior*
  (an email was sent, an event was published).
- **Don't mock value objects, DTOs or the system under test.**
- **Too many mocks is a design signal**: the unit has too many collaborators. Consider the
  `refactoring` skill rather than more mocks.
- **Use real dependencies in integration tests** (e.g. a containerized database via Testcontainers)
  instead of in-memory substitutes whose behavior differs (SQL dialect, transactions, constraints).
  *Exception:* when containers are unavailable in CI, document the gap.

### Determinism

| Source | Control it by |
|---|---|
| Time | Inject a clock / time provider; never call "now" directly in logic under test |
| Randomness | Inject the generator or seed it; log the seed on failure |
| Ordering | Do not rely on hash/set/dictionary order or DB row order without `ORDER BY` |
| Concurrency | Await completion explicitly; never `sleep` to wait for async work — poll with a timeout |
| Network | Stub external HTTP at the boundary; no calls to real third-party services in unit/integration tests |
| Environment | Fix culture/locale, time zone, line endings; isolate file system paths (temp dirs) |
| Shared state | Reset static/global state; use unique DB schemas or transactions per test |

For diagnosing existing flakiness, open `references/flaky-tests.md`.

### Coverage

- Use coverage to **find untested behavior**, not as a goal. No arbitrary targets ("80%").
- High coverage with weak assertions is worse than lower coverage with strong ones. Mutation testing
  (Stryker, PIT, mutmut) measures assertion strength when the team wants a deeper signal.
- Respect an existing team threshold if one is configured; do not game it.

## Example (pseudo-code)

```text
test "applies 10% discount when order total exceeds threshold":
    # Arrange
    clock    = FakeClock(at: "2025-03-01T10:00:00Z")
    order    = anOrder().withTotal(150.00).build()      # builder: only the relevant field
    pricing  = PricingService(discountThreshold: 100.00, clock)
    # Act
    result   = pricing.finalPrice(order)
    # Assert
    assert result == 135.00
```

Python and C# equivalents:

```python
def test_applies_discount_when_total_exceeds_threshold():
    order = an_order(total=Decimal("150.00"))
    assert PricingService(threshold=Decimal("100.00")).final_price(order) == Decimal("135.00")
```

```csharp
[Fact]
public void FinalPrice_TotalAboveThreshold_AppliesTenPercentDiscount()
{
    var order = new OrderBuilder().WithTotal(150.00m).Build();
    var result = new PricingService(threshold: 100.00m).FinalPrice(order);
    Assert.Equal(135.00m, result);
}
```

## Tools by stack

Use what the project already uses. Verify versions and APIs against the project's actual versions.

| Stack | Unit | Integration / e2e | Notes |
|---|---|---|---|
| .NET | xUnit, NUnit, MSTest | Testcontainers, `WebApplicationFactory`, Playwright | Inject `TimeProvider` (.NET 8+) for time |
| JS / TS | Vitest, Jest | Testing Library, Playwright, MSW for HTTP | Prefer Testing Library queries by role/label |
| Python | pytest (+ fixtures, `parametrize`) | Testcontainers, pytest-httpx/responses | Hypothesis for property-based tests |
| Java / Kotlin | JUnit 5, Mockito / MockK | Testcontainers, Spring Boot test slices | AssertJ for readable assertions |
| Go | `testing` + table-driven tests | `httptest`, Testcontainers for Go | Use `t.Parallel()` and `t.Cleanup()` deliberately |

## Anti-patterns

- Testing getters, setters, framework code or language features.
- Mocks that mirror the implementation line by line (break on every refactor).
- `sleep(2000)` to "wait" for async work.
- Shared mutable fixtures that make tests order-dependent.
- Catch-all assertions (`assert result is not None`) or tests without assertions.
- Commenting out or `[Skip]`-ing failing tests without a tracked reason.
- Adding a BDD framework, mock library or test abstraction layer the project does not need.
- Over-specified tests that assert call counts on every collaborator.

## Output format

When reporting test work, state:

1. Behaviors covered and the test level chosen for each (with a one-line reason).
2. Files added or changed.
3. The command run and the actual result (passed/failed counts). If not run, say so and why.
4. Known gaps (untested paths, missing integration coverage) and recommended follow-ups.

## References

- `references/test-design.md` — open when enumerating test cases: boundary values, equivalence
  classes, decision tables, state transitions, property-based testing.
- `references/flaky-tests.md` — open when a test fails intermittently, passes alone but fails in the
  suite, or behaves differently in CI.
