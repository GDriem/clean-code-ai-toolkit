# Refactoring Catalog

Each entry: **motivation**, **mechanics** (small, verifiable steps), **when not to apply**, and an
example. Run the build and relevant tests after every mechanical step. Prefer the IDE's automated
refactoring when it exists for your language.

## Contents

- Extract Function
- Inline Function
- Extract Variable / Inline Variable
- Rename (variable, function, type, module)
- Change Function Declaration
- Introduce Parameter Object
- Replace Magic Literal with Named Constant
- Decompose Conditional / Replace Nested Conditional with Guard Clauses
- Replace Conditional with Polymorphism (and when a switch/pattern match is better)
- Split Phase
- Move Function / Move Field
- Extract Class / Inline Class
- Replace Primitive with Value Object
- Encapsulate Collection / Encapsulate Variable
- Replace Temp with Query
- Separate Query from Modifier
- Replace Loop with Pipeline
- Remove Dead Code
- Substitute Algorithm

---

## Extract Function

- **Motivation:** a fragment works at a lower level of abstraction than its surroundings, or needs a
  name to explain its intent.
- **Mechanics:** create a function named after *what* the fragment does; copy the fragment; pass
  variables it reads as parameters; return what it modifies; replace the original with a call;
  build and test.
- **When not:** the name would just restate the body; extraction needs many parameters/out values
  (a sign of the wrong boundary); the fragment is a cohesive part of a linear algorithm that reads
  better inline.

```typescript
// Before
function printOwing(invoice: Invoice) {
  let outstanding = 0;
  for (const o of invoice.orders) outstanding += o.amount;
  console.log(`name: ${invoice.customer}`);
  console.log(`amount: ${outstanding}`);
}

// After
function printOwing(invoice: Invoice) {
  printDetails(invoice, totalOutstanding(invoice));
}
const totalOutstanding = (invoice: Invoice) =>
  invoice.orders.reduce((sum, o) => sum + o.amount, 0);
```

## Inline Function

- **Motivation:** the body is as clear as the name; indirection hurts; or as a first step before
  re-extracting along better lines (e.g. undoing a wrong abstraction).
- **Mechanics:** check it is not polymorphic/overridden and not part of a public API; replace each
  call with the body; remove the function; test.
- **When not:** the function is public, overridden, used via reflection, or its name carries domain
  meaning lost when inlined.

## Extract Variable / Inline Variable

- **Motivation:** name a complex sub-expression (`isEligibleForDiscount`), or remove a variable that
  adds nothing.
- **When not:** extracting would evaluate an expression with side effects at a different time.

## Rename

- **Motivation:** the name hides or misstates intent.
- **Mechanics:** use automated rename; search for string-based usages (reflection, serialization,
  configuration, templates, logs, docs); for public APIs, add the new name, deprecate the old one,
  migrate callers, then remove.
- **When not:** names in serialized contracts, database columns, external APIs or configuration
  keys without a migration plan and authorization; mass renames outside scope.

## Change Function Declaration

- **Motivation:** improve a signature (name, parameters, order).
- **Mechanics (migration style for widely used functions):** create the new function; make the old
  one delegate to it; migrate callers one by one; remove the old one.
- **When not:** published APIs without a deprecation policy.

## Introduce Parameter Object

- **Motivation:** a group of parameters always travels together (data clump), often with shared
  validation (`start`, `end` → `DateRange`).
- **Mechanics:** create an immutable type holding the values; add it as a parameter; migrate callers;
  remove the old parameters; then move related behavior (e.g. `contains(date)`) into the new type.
- **When not:** the values appear together only once; the object would be a bag without meaning.

```python
# Before
def readings_outside(station, minimum, maximum): ...
# After
@dataclass(frozen=True)
class NumberRange:
    minimum: float
    maximum: float
    def contains(self, value: float) -> bool:
        return self.minimum <= value <= self.maximum

def readings_outside(station, allowed: NumberRange): ...
```

## Replace Magic Literal with Named Constant

- **Motivation:** a literal with domain meaning (`0.21`, `86400`, `"ACTV"`).
- **Mechanics:** declare a constant (or enum) with a domain name in the narrowest sensible scope;
  replace occurrences **that share the same meaning** (not every equal literal); test.
- **When not:** self-evident literals (`0`, `1`, `/ 2`); values that vary per environment belong in
  configuration instead.

## Decompose Conditional / Guard Clauses

- **Motivation:** complex conditions hide intent; deep nesting buries the main path.
- **Mechanics:** extract the condition and each branch into named functions/variables; turn
  exceptional cases into early returns.
- **When not:** the conditional is already short and clear.

```csharp
// Before
if (employee != null) { if (!employee.IsSeparated) { if (!employee.IsRetired) { return Pay(employee); } } }
return 0m;

// After
if (employee is null || employee.IsSeparated || employee.IsRetired) return 0m;
return Pay(employee);
```

## Replace Conditional with Polymorphism

- **Motivation:** the same switch on a type code appears in several places; new variants are added
  regularly; each variant has several behaviors.
- **Mechanics:** create a type per variant (or a strategy per variant); move one branch at a time
  into the corresponding type; replace the switch with a polymorphic call; test after each branch.
- **When a switch/pattern match is better:**
  - There is **one** switch, local and readable.
  - The set of cases is **closed** and the language offers **exhaustive** matching (compiler flags
    missing cases) — e.g. C# switch expressions over sealed hierarchies/enums with analyzers,
    TypeScript discriminated unions with a `never` check, Python `match` with type checkers.
  - You add **operations** more often than **variants** (with polymorphism, each new operation
    touches every class).
  - Behavior per case is a one-liner; classes would be ceremony.

```typescript
// Closed set, exhaustive, single place: keep the switch
type Shape = { kind: "circle"; r: number } | { kind: "square"; side: number };

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.PI * s.r ** 2;
    case "square": return s.side ** 2;
    default: { const unreachable: never = s; throw new Error(`Unknown shape ${unreachable}`); }
  }
}
```

## Split Phase

- **Motivation:** code does two different things in sequence (parse then compute; fetch then
  format), with the variables of both phases intertwined.
- **Mechanics:** extract the second phase into a function; introduce an intermediate data structure
  passed between phases; move the first phase's work so it only produces that structure; test.
- **When not:** the phases are trivial or the intermediate structure would duplicate an existing one.

```python
# After: parsing (input format) and pricing (business rule) change independently
def price_order(raw: str, catalog) -> Money:
    order = parse_order(raw)          # phase 1: text -> OrderData
    return calculate_price(order, catalog)  # phase 2: OrderData -> Money
```

## Move Function / Move Field

- **Motivation:** a function uses another module's data more than its own (feature envy); related
  knowledge is scattered (shotgun surgery).
- **Mechanics:** copy to the target; adapt; make the source delegate; migrate callers; remove the
  delegate; test at each step.
- **When not:** the move would create a dependency cycle or violate a deliberate boundary.

## Extract Class / Inline Class

- **Motivation (extract):** a subset of fields and methods forms a separate concept with its own
  reason to change.
- **Motivation (inline):** a class does too little (lazy element, middle man).
- **When not:** the extracted class would always change together with the original.

## Replace Primitive with Value Object

- **Motivation:** a primitive carries rules (format, range, unit, currency) validated in many places.
- **Mechanics:** create an immutable type with validation in its constructor/factory; equality by
  value; replace usages from the inside out; convert at boundaries (serialization, persistence).
- **When not:** the value has no rules; serialization/ORM mapping cost outweighs benefit; in tiny
  scripts.

```csharp
public readonly record struct EmailAddress
{
    public string Value { get; }
    public EmailAddress(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            throw new ArgumentException("Invalid email address.", nameof(value));
        Value = value.Trim();
    }
}
```

(Validation shown is intentionally minimal; use the project's established validation rules.)

## Encapsulate Collection / Encapsulate Variable

- **Motivation:** external code mutates internal collections or widely shared variables directly.
- **Mechanics:** expose read-only views; add explicit `add`/`remove` operations; route all access
  through them.
- **When not:** plain data-transfer objects with no invariants.

## Replace Temp with Query

- **Motivation:** a temporary variable holds a derived value used in several places, blocking
  extraction.
- **When not:** the computation is expensive or has side effects; caching it in a variable is
  clearer.

## Separate Query from Modifier

- **Motivation:** a function both returns a value and changes state, surprising callers.
- **When not:** idiomatic atomic operations (`pop`, `getOrAdd`, compare-and-swap).

## Replace Loop with Pipeline

- **Motivation:** a loop filters/maps/aggregates; a pipeline (`map`/`filter`/LINQ/comprehension)
  states intent more directly.
- **When not:** the loop has complex control flow (early exits with state), or the team/project
  favors loops for clarity or performance on a measured hot path.

## Remove Dead Code

- **Motivation:** unused code misleads and costs maintenance.
- **Mechanics:** confirm it is unused: static references, reflection, DI/container registration,
  serialization, configuration, scripts, external consumers of public APIs, feature flags. Delete
  (do not comment out); build and test.
- **When not:** public API under a deprecation policy; uncertain dynamic usage — report instead.

## Substitute Algorithm

- **Motivation:** a clearer algorithm (or a standard-library function) produces the same results.
- **Mechanics:** ensure tests cover the full input space reasonably (add characterization tests
  with edge cases); replace; compare outputs.
- **When not:** results differ in edge cases (ordering, rounding, stability) that callers may rely on.
