# Legacy Code Strategies

"Legacy code" here means code without a reliable safety net of tests, regardless of age. The core
loop is: **identify change points → find seams → break dependencies minimally → pin behavior with
tests → change → verify**.

## Contents

- Characterization tests
- Seams
- Dependency-breaking techniques (minimal)
- Sprout and wrap
- Strangler (incremental replacement)
- Branch by abstraction and parallel run
- Prioritizing what to refactor
- When not to apply

## Characterization tests

A characterization test records **what the code does today**, not what it should do. It protects
behavior while you restructure.

1. Pick the unit you will touch (function, class, endpoint).
2. Call it with representative inputs, including edge cases (empty, null, boundaries, errors).
3. Write an assertion with a deliberately wrong expected value, run it, and replace the expected
   value with the actual output. Alternatively use approval/snapshot testing for large outputs.
4. Repeat until the paths you will change are covered (use coverage tools if available).
5. If the observed behavior looks like a bug, **keep the test asserting the current behavior**,
   name it clearly (e.g. `returns_zero_for_negative_quantity_current_behavior`) and report the
   suspected bug. Fixing it is a separate, authorized functional change.

```python
def test_invoice_total_characterization():
    invoice = legacy_build_invoice(items=[("A", 2, 9.99)], country="ES")
    assert legacy_invoice_total(invoice) == pytest.approx(24.18)  # observed value, pinned
```

```csharp
[Fact]
public void FormatAddress_PinsCurrentOutput()
{
    var result = LegacyFormatter.FormatAddress(" 1 Main St ", null, "us");
    Assert.Equal("1 MAIN ST,  US", result); // observed (including double space), pinned
}
```

Watch for non-determinism (time, randomness, environment, ordering); control it through seams
before pinning, or assert only the stable parts.

## Seams

A **seam** is a place where you can change behavior without editing the code at that place —
typically to substitute a dependency in tests.

| Seam type | How | Example |
| --- | --- | --- |
| Parameter / constructor | Pass the dependency in instead of creating it inside | `Converter(rates, clock)` |
| Function argument | Pass a function for time, randomness, I/O | `now: () => Date` |
| Interface / protocol | Depend on a narrow contract owned by the caller | `IExchangeRates` |
| Subclass-and-override | Override a protected method that wraps the dependency (test-only subclass) | `protected virtual GetRate()` |
| Module / import | Replace the module in tests (language-dependent) | Python monkeypatching, JS module mocks |
| Configuration / link | Different implementation selected by configuration or build | test appsettings, DI registration |

Prefer the least invasive seam that makes the test possible. Parameter and function seams are
usually simplest and most explicit; module patching is convenient but hides dependencies — use it
as a temporary step.

## Dependency-breaking techniques (minimal)

Apply only enough to get the code under test; each is a small, low-risk edit:

- **Parameterize Constructor / Method:** move a `new Dependency()` into a parameter with a default
  that preserves current behavior.
- **Extract and Override Call:** wrap a hard dependency call in a protected method; override it in a
  test subclass.
- **Extract Interface:** only when a substitute is needed and a function/parameter seam is not enough.
- **Introduce Static Setter / Wrap Static:** for singletons and static calls that cannot be passed in
  yet; plan to remove later.
- **Adapt Parameter:** replace a hard-to-construct parameter type (framework request object) with a
  simple one carrying only what is used.

```typescript
// Before: hard-wired clock
export function isOverdue(invoice: Invoice): boolean {
  return new Date() > invoice.dueDate;
}

// After: parameter seam with default preserving behavior for existing callers
export function isOverdue(invoice: Invoice, now: () => Date = () => new Date()): boolean {
  return now() > invoice.dueDate;
}
```

## Sprout and wrap

When you must add behavior to untested code and cannot test the whole thing yet:

- **Sprout Function/Class:** write the new logic as a new, fully tested function or class, and call
  it from the legacy code with a minimal edit.
- **Wrap Function/Class:** rename the old function, create a new one with the original name that
  calls the old one plus the new behavior (before/after). Useful for adding logging, validation or
  notifications.

These keep new code clean without requiring a full legacy refactor first.

## Strangler (incremental replacement)

For replacing a module, subsystem or service gradually:

1. **Define the boundary** (an API, a route, a function set) and put a routing point in front of it
   (facade, proxy, router, feature flag).
2. **Implement one slice** of behavior in the new code, with tests (characterization tests on the
   old path define the expected behavior).
3. **Route that slice** to the new implementation; keep the rest on the old one.
4. **Monitor and compare** (logs, metrics, optionally shadow traffic / parallel run).
5. **Repeat** slice by slice; **delete** the old code once no traffic reaches it.

Keep data migration and dual-write concerns explicit; they are usually the riskiest part.

## Branch by abstraction and parallel run

- **Branch by abstraction:** introduce an abstraction over the component to replace, move all
  callers to it, build the new implementation behind it, switch, then remove the old
  implementation — and the abstraction too if it has no further purpose.
- **Parallel run:** execute old and new implementations, return the old result, compare and log
  differences. Use for high-risk calculations; avoid for operations with side effects unless the
  new path is side-effect free.

## Prioritizing what to refactor

Focus effort where **change frequency × complexity × defect history** is highest (hotspots). Code
that is ugly but never changes is a low priority. Refactor in service of the next real change.

## When not to apply

- Throwaway code or code scheduled for removal — do not invest in tests and seams.
- When adding seams would itself require risky edits on critical paths without any verification;
  prefer higher-level tests (integration, end-to-end, approval tests) first.
- Do not leave temporary seams (static setters, test-only subclasses, module patches) as permanent
  architecture; plan their removal once proper boundaries exist.
- A strangler or branch-by-abstraction effort is a project-level decision; propose it, do not start
  it unilaterally within an unrelated task.
