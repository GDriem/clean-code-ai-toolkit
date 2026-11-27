# Code Smells Catalog

A smell is a **signal to investigate**, not proof of a defect. For each smell: confirm the symptom,
check whether it actually hurts here, and only then refactor (see the `refactoring` skill for safe
mechanics). Every entry lists when the smell is acceptable.

## Contents

- [Bloaters](#bloaters): Long Function, Large Class, Long Parameter List, Data Clumps, Primitive Obsession
- [Change preventers](#change-preventers): Divergent Change, Shotgun Surgery, Duplicated Knowledge
- [Couplers](#couplers): Feature Envy, Inappropriate Intimacy, Message Chains, Middle Man
- [Conditional complexity](#conditional-complexity): Repeated Switch, Flag Argument, Deep Nesting
- [Dispensables](#dispensables): Dead Code, Speculative Generality, Lazy Element, Comments as Deodorant
- [Others](#others): Magic Numbers, Mutable Shared State, Temporal Coupling, Swallowed Errors, Inconsistent Naming

---

## Bloaters

### Long Function

- **Symptom:** you need to scroll or keep many variables in your head; the body mixes levels of
  abstraction (orchestration next to string parsing); comments separate "sections".
- **Why it hurts:** hard to understand, test and change one part without breaking another.
- **Typical refactoring:** Extract Function per section/level of abstraction; Split Phase when the
  function parses then computes; Replace Temp with Query.
- **Acceptable when:** the function is long but linear and cohesive (a single algorithm, a mapping
  table, a test arranging data). Line count alone is not a reason to split.

### Large Class

- **Symptom:** many fields used by disjoint subsets of methods; name ends in `Manager`, `Helper`,
  `Utils`, `Service` with unrelated methods; frequent merge conflicts.
- **Why it hurts:** multiple reasons to change, low cohesion, hard to test in isolation.
- **Typical refactoring:** Extract Class around field/method clusters; Move Function to the data
  it uses.
- **Acceptable when:** the class is a cohesive aggregate or a facade intentionally exposing one
  boundary, or the size comes from generated code.

### Long Parameter List

- **Symptom:** four or more parameters, especially several of the same type (easy to swap).
- **Why it hurts:** error-prone calls, hints that the function does too much.
- **Typical refactoring:** Introduce Parameter Object for values that travel together; pass the
  whole object; split the function.
- **Acceptable when:** a constructor wiring explicit dependencies, or a low-level function where
  a wrapper type would add ceremony without meaning. Named arguments may suffice.

### Data Clumps

- **Symptom:** the same group of values (`street, city, zip`; `start, end`) appears together in
  many signatures or fields.
- **Why it hurts:** validation and behavior for the group get duplicated.
- **Typical refactoring:** Introduce Parameter Object or Value Object (`Address`, `DateRange`).
- **Acceptable when:** the values appear together only once or twice and have no shared rules.

### Primitive Obsession

- **Symptom:** domain concepts as raw strings/ints (`string email`, `decimal amount` without
  currency), validation repeated wherever they are used.
- **Why it hurts:** invalid values circulate; units and formats get mixed up.
- **Typical refactoring:** Replace Primitive with Value Object; use enums for closed sets.
- **Acceptable when:** at serialization boundaries, in tiny scripts, or when the value has no rules.
  Do not wrap every primitive by reflex.

---

## Change preventers

### Divergent Change

- **Symptom:** one module changes for many unrelated reasons (DB schema, UI format, tax rules).
- **Why it hurts:** unrelated changes collide; violates single responsibility.
- **Typical refactoring:** Split Phase; Extract Class per reason to change.
- **Acceptable when:** the module is small and the reasons rarely change.

### Shotgun Surgery

- **Symptom:** one conceptual change requires edits in many files.
- **Why it hurts:** easy to miss one place → inconsistent behavior.
- **Typical refactoring:** Move Function/Field to gather the knowledge; Combine Functions into
  Class or module.
- **Acceptable when:** the change crosses genuine boundaries (API contract + client + docs) that
  must stay independent.

### Duplicated Knowledge

- **Symptom:** the same business rule, formula or format exists in several places.
- **Why it hurts:** copies drift; bugs are fixed in one place only.
- **Typical refactoring:** Extract Function/Constant into one authoritative location.
- **Acceptable when:** the similarity is coincidental — the two pieces represent independent
  concepts that will change for different reasons. Then duplication is the correct design. Apply the
  rule of three before abstracting.

---

## Couplers

### Feature Envy

- **Symptom:** a method uses another object's data more than its own (`order.customer.address.zip`
  computations inside `ShippingService`).
- **Why it hurts:** behavior lives far from the data it depends on.
- **Typical refactoring:** Move Function to the data owner; Extract then Move.
- **Acceptable when:** the logic deliberately separates concerns (e.g. a formatter or strategy that
  must not live in the domain object), or the data is a plain DTO.

### Inappropriate Intimacy

- **Symptom:** classes access each other's internals, circular dependencies.
- **Why it hurts:** cannot change one without the other.
- **Typical refactoring:** Move Function; Hide Delegate; introduce a narrow interface only if two
  modules truly need decoupling.
- **Acceptable when:** the types are designed as one unit (nested/internal helper types).

### Message Chains

- **Symptom:** `a.getB().getC().getD().doX()`.
- **Why it hurts:** callers depend on the entire navigation structure.
- **Typical refactoring:** Hide Delegate; Move Function closer to the end of the chain.
- **Acceptable when:** fluent builders, query builders, or navigating immutable data structures.

### Middle Man

- **Symptom:** a class mostly forwards calls to another without adding value.
- **Why it hurts:** extra indirection with no benefit.
- **Typical refactoring:** Remove Middle Man / Inline Class.
- **Acceptable when:** it is an intentional boundary (adapter over a third-party API, anti-corruption
  layer, test seam).

---

## Conditional complexity

### Repeated Switch on Type

- **Symptom:** the same `switch`/`if-else` on a type code appears in several places.
- **Why it hurts:** adding a variant requires finding every switch.
- **Typical refactoring:** Replace Conditional with Polymorphism, or centralize into one mapping.
- **Acceptable when:** there is a single switch, the set of variants is closed, or the language has
  exhaustive pattern matching that flags missing cases at compile time. A single exhaustive `match`
  is often clearer than a class hierarchy.

### Flag Argument

- **Symptom:** `process(order, true)`; the boolean selects between behaviors.
- **Why it hurts:** call sites are unreadable; the function does two things.
- **Typical refactoring:** split into two explicit functions; use an enum if there are more options.
- **Acceptable when:** the flag is data (a filter, an option forwarded to storage).

### Deep Nesting

- **Symptom:** arrow-shaped code, several levels of `if`/`for`.
- **Why it hurts:** the happy path is buried.
- **Typical refactoring:** guard clauses / early returns; Extract Function for inner loops;
  Decompose Conditional.
- **Acceptable when:** the nesting mirrors a genuinely nested structure and stays shallow (≤ 2–3).

---

## Dispensables

### Dead Code

- **Symptom:** unused functions, unreachable branches, commented-out blocks, unused parameters.
- **Why it hurts:** readers waste time; it misleads about behavior.
- **Typical refactoring:** Remove Dead Code after confirming no reflection, dynamic dispatch,
  public API consumers or configuration-driven usage.
- **Acceptable when:** it is part of a published API with a deprecation policy.

### Speculative Generality

- **Symptom:** interfaces with one implementation and no seam need, unused hooks, generic parameters
  used with one type, "just in case" configuration.
- **Why it hurts:** more code to read and maintain for no current value.
- **Typical refactoring:** Inline Class/Function, Collapse Hierarchy, remove unused parameters.
- **Acceptable when:** the abstraction is a boundary required by a known, scheduled requirement,
  a public extension point, or a test seam actually used by tests.

### Lazy Element

- **Symptom:** a class or function that does too little to justify its existence.
- **Typical refactoring:** Inline Function/Class.
- **Acceptable when:** the name adds meaning that the inlined expression would lose.

### Comments as Deodorant

- **Symptom:** comments explaining *what* confusing code does.
- **Why it hurts:** comments rot; the code remains confusing.
- **Typical refactoring:** Rename, Extract Function, Introduce Explaining Variable; keep comments
  that explain *why*.
- **Acceptable when:** the code is necessarily complex (algorithm, regex, workaround) and the
  comment documents rationale or references.

---

## Others

### Magic Numbers / Strings

- **Symptom:** unexplained literals with domain meaning (`if (status == 3)`, `* 0.21`).
- **Typical refactoring:** Replace Magic Literal with named constant or enum; move per-environment
  values to configuration.
- **Acceptable when:** the literal is self-evident (`0`, `1`, `2` in `/ 2`, `100` for percent).

### Mutable Shared State

- **Symptom:** global/static mutable variables, singletons holding state.
- **Why it hurts:** hidden coupling, race conditions, order-dependent tests.
- **Typical refactoring:** pass state explicitly; make data immutable; confine mutation.
- **Acceptable when:** caches or registries with documented thread-safety and lifecycle.

### Temporal Coupling

- **Symptom:** methods must be called in a specific order (`init()` before `run()`) without the API
  enforcing it.
- **Typical refactoring:** require dependencies in the constructor; return a new object from each
  step; combine the steps.
- **Acceptable when:** the order is enforced by a framework lifecycle and documented.

### Swallowed Errors

- **Symptom:** empty `catch`, `catch` that only logs and continues with invalid state.
- **Why it hurts:** failures surface later, far from the cause, or never.
- **Typical refactoring:** handle specifically, rethrow with context, or let it propagate. See
  `error-handling-guide.md`.
- **Acceptable when:** the failure is genuinely optional (best-effort telemetry) and that is stated
  in a comment.

### Inconsistent Naming

- **Symptom:** `fetchUser`, `getCustomer`, `loadAccount` for the same kind of operation; mixed casing.
- **Typical refactoring:** Rename to the project's prevailing convention — within the touched scope.
- **Acceptable when:** names mirror an external API or schema you do not control.
