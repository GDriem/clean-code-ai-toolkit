---
name: clean-code
description: >-
  Write and improve code that is easy to read, change and verify: meaningful names, small cohesive
  functions split by responsibility and level of abstraction, DRY applied to knowledge (not to
  look-alike code), KISS, YAGNI, separation of concerns, explicit contracts, error handling, magic
  numbers, comments that explain why, and a scoped Boy Scout Rule. Use when writing new code,
  modifying existing code, reviewing readability, naming things, deciding whether to extract or
  deduplicate, or when the user mentions clean code, code smells, readability, naming, duplication,
  long functions, comments or maintainability.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# Clean Code

## Purpose

Produce code that the next reader can understand, change and verify with minimal effort. Clean code
is not about applying every rule everywhere; it is about choosing the simplest form that states the
intent clearly in *this* codebase. The goal is better code, not more code.

## When to use

- Writing new functions, classes or modules.
- Modifying existing code (apply improvements only to the area you touch).
- Answering questions about naming, duplication, function size, comments or error handling.
- Preparing code for review, or reviewing readability (pair with the `code-review` skill).

## When not to use

- Restructuring code without changing behavior across many steps — use the `refactoring` skill.
- Designing class responsibilities and dependency direction — see the `solid-principles` skill.
- Generated code, vendored third-party code, or code the user explicitly asked you not to touch.
- Performance-critical hot paths where a measured optimization justifies a less obvious form
  (document why with a comment).

## Workflow

1. **Read the conventions first.** Check the project's linters, formatters, style guides, naming
   rules and neighboring code. Project conventions win over the heuristics in this skill.
2. **Understand the intent.** State in one sentence what the code must do and for whom. If you
   cannot, clarify before writing.
3. **Write the simplest version that works.** Prefer plain functions and data over new types,
   layers or patterns until a concrete need appears.
4. **Name for the reader.** Apply the naming rules below; rename when the name lies or hides intent.
5. **Shape functions by responsibility.** Each function works at one level of abstraction and does
   one thing at that level.
6. **Make contracts and failures explicit.** Validate inputs at boundaries, return or raise clear
   errors, never swallow exceptions silently.
7. **Remove what is not needed.** Dead code, speculative parameters, commented-out blocks, unused
   imports introduced by your change.
8. **Leave the touched area slightly better** (scoped Boy Scout Rule) and report what you changed.

## Rules and heuristics

### Names

- Name by intent and domain meaning: `elapsedDays`, not `d`; `activeCustomers`, not `list2`.
- Length grows with scope: `i` is fine in a three-line loop, not in a module-level variable.
- Booleans read as predicates: `isExpired`, `hasPermission`, `canRetry`.
- Functions are verbs (`calculateTotal`), types and values are nouns (`Invoice`).
- Follow the ecosystem's casing (e.g. `PascalCase` methods in C#, `camelCase` in TypeScript,
  `snake_case` in Python). Consistency with the project beats personal preference.
- Do not encode types or scopes (`strName`, `m_count`) unless the project convention requires it.
- Details: [references/naming-guide.md](references/naming-guide.md).

### Functions and levels of abstraction

- A function should read as a sequence of steps at the same level: `validate(order)`,
  `price(order)`, `persist(order)` — not two high-level calls followed by byte-level string slicing.
- Split by **responsibility and level of abstraction, not by line count**. A 40-line function that
  performs one linear, cohesive calculation may be clearer than eight 5-line fragments that force the
  reader to jump around.
- Do not extract a function whose name would merely repeat its body (`addOneToCounter`).
- Prefer few parameters; when several always travel together, consider a parameter object — but not
  for a single call site with two arguments.
- Avoid flag arguments that select between two behaviors (`render(true)`); expose two intention-
  revealing functions instead — unless the flag is genuinely data (e.g. `includeArchived` in a query).
- Command–query separation: a function either changes state or returns information. Accept
  well-known exceptions (`stack.pop()`, `map.getOrAdd()`).

### DRY — duplication of knowledge, not of characters

- DRY means every piece of **knowledge** (a business rule, a format, a formula, a constant) has a
  single authoritative representation.
- **Duplication of knowledge**: the same VAT rule implemented in checkout and in invoicing. If one
  changes, the other must change. Unify it.
- **Duplication of code (coincidental)**: two blocks look alike but represent independent concepts
  that will evolve separately (e.g. shipping-address validation vs billing-address validation with
  different future rules). Do **not** merge them; a shared helper would couple unrelated changes.
- Ask: "If this rule changes, must the other copy change too, for the same reason?" Yes → unify.
  No → keep separate.
- **Rule of three**: tolerate a second copy; consider abstracting on the third, once the real shape
  of the commonality is visible.
- Wrong abstraction is more expensive than duplication. If a shared function grows parameters and
  conditionals to serve diverging callers, inline it back and let the copies diverge.

### KISS and YAGNI

- Choose the most direct solution that satisfies current, known requirements.
- Do not add interfaces, factories, strategy objects, plugin systems, generic type parameters,
  configuration switches or layers "for the future". Add them when a second real variant, a test
  seam, or a boundary requirement exists — and say which one.
- YAGNI does not excuse ignoring known requirements (security, validation, observability, data
  migrations). It applies to speculative features, not to obligations.

### Separation of concerns

- Keep I/O (HTTP, database, file system, UI) apart from decisions (business rules, calculations) so
  the decisions can be read and tested without the I/O.
- Do not create a new layer or project just to separate concerns; a separate function or module is
  often enough. See the `solid-principles` skill for dependency direction.

### Explicit contracts

- Make preconditions visible: validate arguments at public boundaries, use the type system
  (non-nullable types, enums, value objects) where the language supports it.
- Prefer returning meaningful types over `null`/magic sentinel values (`-1`, `""`).
- Make side effects obvious in the name (`saveAndNotify`, not `process`).

### Error handling

- Fail fast at boundaries with specific, actionable messages; never swallow exceptions
  (`catch {}`) or log-and-continue when the state is now invalid.
- Use the project's established mechanism (exceptions, result types, error codes) consistently.
- Do not use exceptions for ordinary control flow when the language idiom offers a cheaper
  alternative (e.g. `tryParse`).
- Never leak secrets, stack traces or internal identifiers to end users.
- Details: [references/error-handling-guide.md](references/error-handling-guide.md).

### Magic numbers and literals

- Replace literals that carry domain meaning with named constants: `MAX_LOGIN_ATTEMPTS = 5`.
- Leave self-evident literals alone: `0`, `1`, `index + 1`, `/ 2` for a midpoint, `100` in a
  percentage formula. A constant named `ONE` adds nothing.
- Put configurable values (timeouts, URLs, limits that differ per environment) in configuration,
  not in constants.

### Comments

- Comment **why** (constraints, trade-offs, links to tickets or specs, non-obvious decisions), not
  **what** the code already says.
- Before writing an explanatory comment, try a better name or an extracted function.
- Keep public API documentation (doc comments) where the ecosystem expects it.
- Delete commented-out code; version control remembers it.
- Mark known shortcuts explicitly (`TODO(ticket-123): …`) rather than leaving silent hacks.

### Boy Scout Rule — scoped

- Improve what you touch: rename a misleading local, extract a confusing condition, remove dead code
  in the function you are editing.
- Do **not** perform drive-by mass refactors (renaming across the solution, reformatting whole
  files, restructuring unrelated modules) inside a functional change. They inflate diffs, hide the
  real change and raise regression risk. Propose them separately.
- Keep cleanup in a separate commit or clearly listed in the report when the workflow allows.

### Code smells

Recognize smells as **signals to investigate**, not automatic defects: long function, large class,
long parameter list, feature envy, data clumps, primitive obsession, shotgun surgery, divergent
change, speculative generality, dead code, and others. Each has legitimate exceptions. Full catalog
with symptoms, harm, refactoring and when it is acceptable:
[references/code-smells.md](references/code-smells.md).

## Overengineering guardrails

- Every new abstraction (interface, base class, generic, pattern, layer, dependency) must name its
  concrete justification: a second implementation that exists today, a testing seam that is needed,
  a boundary to an external system, or a project convention.
- Prefer composition and plain functions before inheritance hierarchies.
- Do not add a library for something the standard library already does adequately.
- Do not rewrite working code to match a principle when nobody needs to change it.
- Measure before optimizing; readability first unless a profiler or requirement says otherwise.

## Output format

When you change or review code with this skill, report:

1. **What changed** — files and a one-line summary per change.
2. **Why** — the principle or smell addressed, tied to concrete evidence in the code.
3. **What you deliberately did not change** — and why (out of scope, needs authorization, risk).
4. **Verification** — build, tests, linters run and their result; or what could not be run.

## References

- [references/code-smells.md](references/code-smells.md) — open when diagnosing a specific smell or
  deciding whether a smell is acceptable in context.
- [references/naming-guide.md](references/naming-guide.md) — open when choosing or reviewing names,
  or when unsure about ecosystem casing conventions.
- [references/error-handling-guide.md](references/error-handling-guide.md) — open when designing
  failure paths, validation, retries, or exception/result-type usage.
