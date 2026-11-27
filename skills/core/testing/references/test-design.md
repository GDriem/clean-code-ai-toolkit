# Test Design Techniques

Use these techniques to choose a *small* set of cases that finds most defects. Pick the technique
that fits the input shape; do not apply all of them to every function.

## 1. Equivalence partitioning

Split the input domain into classes the code should treat the same way; test one representative per
class, including invalid classes.

```text
function shippingCost(weightKg):
    classes:  invalid (< 0) | zero | light (0 < w <= 5) | heavy (5 < w <= 30) | oversize (> 30)
    tests:    -1            | 0    | 2                  | 12                  | 45
```

When not to: when the domain has no meaningful partitions (e.g. an identity mapping) — one test is
enough.

## 2. Boundary value analysis

Defects cluster at edges. For each boundary `b` test `b - 1`, `b`, `b + 1` (or the smallest step
for decimals/dates).

| Boundary type | Typical cases |
|---|---|
| Numeric range | min-1, min, max, max+1; 0; negative; overflow limits |
| Collections | empty, one element, many, max allowed, max+1 |
| Strings | empty, whitespace only, max length, max+1, Unicode (combining marks, emoji, RTL) |
| Dates / times | month end, leap day, DST transitions, time zone offsets, epoch, far future |
| Money | zero, smallest unit, rounding half-way values, currency without minor units |
| Pagination | first page, last page, page beyond the end, page size 0 / negative |

## 3. Decision tables

When behavior depends on combinations of conditions, list them in a table and test each meaningful
rule. Collapse combinations that lead to the same outcome.

| Member? | Total > 100? | Coupon valid? | Expected discount |
|---|---|---|---|
| yes | yes | any | 15% |
| yes | no | yes | 10% |
| no | yes | yes | 10% |
| no | any | no | 0% |

Implement as a parameterized / table-driven test (xUnit `[Theory]`, pytest `parametrize`, JUnit
`@ParameterizedTest`, Go table tests, Vitest `test.each`).

## 4. State transition testing

For workflows (order status, connection lifecycle), draw states and events. Test every valid
transition once and the most likely invalid transitions (e.g. `Shipped -> Cancelled`).

## 5. Error guessing and risk-based selection

Add cases from experience and from the bug history: null/missing fields, duplicate requests
(idempotency), concurrent updates, partial failures, timeouts, retries, very large inputs.
Prioritize by impact × likelihood; not every function deserves the same depth.

## 6. Property-based testing

Instead of examples, state a property that must hold for all valid inputs; the framework generates
inputs and shrinks failures to a minimal counterexample.

Good properties:

- **Round-trip**: `decode(encode(x)) == x` (serialization, parsing).
- **Invariants**: sorting keeps length and elements; balance never negative.
- **Idempotence**: `normalize(normalize(x)) == normalize(x)`.
- **Oracle**: compare against a simple, slow, obviously-correct implementation.
- **Commutativity / associativity** where the domain requires it.

```python
from hypothesis import given, strategies as st

@given(st.lists(st.integers()))
def test_sort_preserves_elements(xs):
    result = my_sort(xs)
    assert sorted(result) == sorted(xs) and len(result) == len(xs)
```

```typescript
import fc from "fast-check";

test("encode/decode round-trip", () => {
  fc.assert(fc.property(fc.string(), (s) => decode(encode(s)) === s));
});
```

Libraries: Hypothesis (Python), fast-check (JS/TS), FsCheck / CsCheck (.NET), jqwik (Java),
`testing/quick` or rapid (Go). Verify the library is already used or acceptable before adding it.

When not to: when you cannot state a property simpler than the implementation, or for UI and
integration flows. Keep a fixed seed or record failing seeds in CI to stay reproducible.

## 7. Choosing assertions

- Assert the most specific observable outcome.
- For errors, assert type plus a stable code/message fragment, not full stack traces.
- For collections, assert content and (only if it is part of the contract) order.
- For floating point, compare with a tolerance.
- Snapshot/approval tests suit large, stable outputs (rendered documents, API schemas); review
  snapshot diffs like code, and avoid them for volatile output.
