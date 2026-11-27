# Review Checklist

Use these questions as prompts, not as a form to fill in. Skip dimensions that do not apply to the
change and say so in the report. Each "yes" to a problem question needs evidence before it becomes
a finding.

## Contents

1. Correctness
2. Security
3. Concurrency
4. Resource management
5. Backward compatibility
6. Regression risk
7. Testability and tests
8. Performance
9. Clean code
10. SOLID and design
11. Maintainability
12. Architecture
13. Accessibility (UI changes)
14. Observability and operations

## 1. Correctness

- Does the code do what the ticket/PR says? Are all acceptance criteria covered?
- Boundaries: empty collections, zero, negative numbers, maximum values, off-by-one, null/undefined.
- Conditions: inverted logic, missing `else`, short-circuit order, operator precedence.
- Data: units and currencies, rounding (money must not use binary floating point unless the
  project accepts it), date/time zones, daylight saving, locale/culture in parsing and formatting.
- Errors: are failures detected, propagated with context, never swallowed?
- State: are invariants preserved on every path, including early returns and exceptions?
- Do referenced APIs, methods and configuration keys exist in the project's versions?

## 2. Security

- Input validation at trust boundaries (allow-list, length, type, range).
- Injection: SQL/NoSQL, command, LDAP, path traversal, template, header, log injection. Are queries
  parameterized? Is user input ever concatenated into interpreters?
- Output encoding for HTML/JS/URL contexts (XSS).
- Authentication and authorization: is every new endpoint/operation protected? Object-level access
  checks (can user A access user B's resource)?
- Secrets: none hard-coded or logged; loaded from the project's secret mechanism.
- Cryptography: standard libraries, current algorithms, no custom crypto, secure randomness for
  tokens.
- Sensitive data: minimization, masking in logs, encryption at rest/in transit where required.
- Deserialization of untrusted data; file uploads (type, size, storage location).
- SSRF, open redirects, CORS, CSRF where applicable.
- Dependencies: new packages justified, maintained, from trusted sources, without known
  vulnerabilities (check with the project's tooling).
- Error messages do not leak internals.

## 3. Concurrency

- Shared mutable state accessed from multiple threads/tasks/requests without synchronization.
- Check-then-act races (e.g. "if not exists then insert") — needs atomic operations or constraints.
- Async misuse: blocking on async code, fire-and-forget without error handling, missing `await`,
  unobserved failures, missing cancellation propagation.
- Deadlock risks: lock ordering, nested locks, holding locks across I/O.
- Idempotency of handlers that may be retried (message queues, webhooks).
- Optimistic concurrency / versioning for updates that may conflict.

## 4. Resource management

- Connections, files, streams, handles, locks released on all paths (`using`, `with`,
  `try/finally`, `defer`).
- Unbounded growth: caches without eviction, collections growing per request, event handlers never
  unsubscribed, timers not disposed.
- Timeouts on network and I/O calls; bounded retries with backoff.
- Pooling used as the platform intends (e.g. do not create a new HTTP client per request where the
  platform recommends reuse — verify for the project's stack).

## 5. Backward compatibility

- Public API, library interface, CLI flags, configuration keys, environment variables changed?
- Serialized formats, message schemas, database schemas, file formats changed? Are old readers or
  writers still supported?
- Default values or behavior changed silently?
- Database migrations: reversible? Safe for zero-downtime deployment (expand/contract)? Data
  backfilled?
- Is the change versioned or deprecated according to the project's policy?

## 6. Regression risk

- Which callers of the changed symbols exist? Are they all compatible with the new behavior?
- Is the change mixed with unrelated refactoring or formatting that hides the real diff?
- Feature flags or staged rollout needed for risky changes?
- Removed code: was it truly unused (reflection, dependency injection registration, configuration,
  external consumers)?

## 7. Testability and tests

- Is new or changed behavior covered by tests at the appropriate level?
- Do tests assert **behavior/outcomes**, not implementation details or mock call sequences?
- Can each test fail? Would it catch the bug it claims to cover?
- Edge cases and failure paths tested, not only the happy path?
- Tests deterministic: no dependency on real time, randomness, order, network, shared state?
- Were existing tests modified to fit the code instead of the code being fixed? Is that justified?
- Is logic that is hard to test a sign of mixed concerns (I/O entangled with decisions)?

## 8. Performance

Flag only with evidence or clear algorithmic reasoning; do not micro-optimize.

- Algorithmic complexity on realistic data sizes (nested loops over large collections).
- N+1 queries, queries in loops, missing pagination, loading whole tables into memory.
- Repeated expensive work that could be computed once (inside loops, per request).
- Large allocations or copies on hot paths; string concatenation in large loops.
- Synchronous I/O on request threads where the stack is async.
- Is there a measurement, benchmark or profile supporting any optimization that reduces readability?

## 9. Clean code

- Names reveal intent and follow project conventions.
- Functions at one level of abstraction; split by responsibility, not line count.
- Duplication of **knowledge** (business rules, formulas) vs coincidental code similarity.
- Magic numbers with domain meaning named; self-evident literals left alone.
- Comments explain why; no commented-out code; no stale comments.
- Dead code, unused imports and parameters removed.
- See the `clean-code` skill for the full set of heuristics and the smells catalog.

## 10. SOLID and design

- Responsibilities cohesive; unrelated reasons to change not mixed (SRP).
- New variants addable without editing many places — only where variation is real (OCP).
- Subtypes honor base contracts; no `NotSupported` overrides or type checks (LSP).
- Clients depend only on what they use (ISP).
- Core logic not hard-wired to infrastructure; every new abstraction justified (DIP).
- Over-abstraction: interfaces with one implementation and no seam use, factories that only call
  constructors, needless layers. See the `solid-principles` skill.

## 11. Maintainability

- Is the change understandable by someone new to the code within minutes?
- Is complexity proportional to the problem?
- Are errors, logs and configuration consistent with the rest of the codebase?
- Is the diff focused? Are unrelated changes separated?
- Is documentation (README, API docs, changelog, ADR) updated when behavior or contracts change?

## 12. Architecture

- Does the change respect existing module boundaries and dependency direction?
- Does it introduce a new pattern, library, layer or service? Is that justified and consistent with
  existing decisions (ADRs)?
- Does it create cyclic dependencies or leak infrastructure types into the domain?
- Will it scale with the expected load and data growth stated in requirements (not imagined ones)?

## 13. Accessibility (UI changes only)

- Semantic elements used (buttons are buttons, headings in order, lists as lists).
- All interactive elements keyboard-reachable and operable; visible focus; logical focus order.
- Text alternatives for images and icons; labels associated with form fields; errors announced.
- Color contrast sufficient; information not conveyed by color alone.
- ARIA used only when native semantics are insufficient, and used correctly.
- Respects user settings (reduced motion, zoom/text scaling).
- Verify against the accessibility standard the project targets.

## 14. Observability and operations

- Errors logged once with useful, non-sensitive context and correlation IDs.
- Metrics/traces for new critical paths where the project uses them.
- Configuration externalized; safe defaults; documented new settings.
- Feature can be disabled or rolled back if needed.
