---
name: backend
description: >-
  Design, implement and review backend services and APIs with clean, explicit, secure and
  observable code. Covers API design (resources, status codes, pagination, RFC 9457 Problem
  Details, versioning), domain modeling (value objects, invariants, result types vs exceptions),
  input validation, database access (N+1, migrations, parameterized queries), transactions and
  the outbox pattern, idempotency, resilience (timeouts, retries with jitter, circuit breakers),
  observability (OpenTelemetry, structured logging, correlation), distributed systems, authN/authZ,
  background processing and resource lifecycle. Fits monoliths, modular monoliths, microservices
  and serverless without imposing any. Use when building or reviewing endpoints, handlers,
  services, repositories, jobs, consumers or integrations on any backend stack.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: domains
  version: "1.0.0"
---

# Backend

## Purpose

Help the agent build backend code that is correct under failure, explicit about business outcomes,
secure by default, observable in production and no more complex than the problem requires. The
skill is architecture- and language-agnostic: it adapts to whatever the project already is. For
idiomatic stack details, combine it with a technology skill such as `modern-dotnet`.

## When to use

- Adding or changing an HTTP/gRPC/GraphQL endpoint, message consumer, scheduled job or webhook.
- Modeling domain rules, validation, error handling or business outcomes.
- Writing data access code, migrations or anything that spans a transaction.
- Calling another service, a database over the network, a queue or a third-party API.
- Reviewing backend code for correctness, security, resilience or observability gaps.

## When not to use

- Pure UI work (use the `frontend` skill).
- Language idioms and framework APIs alone (use the matching technology skill).
- Throwaway scripts and spikes: apply only the security rules (no secrets, parameterized queries).
- Deep security review or threat modeling (use the `secure-coding` skill), test strategy (use the
  `testing` skill) or profiling work (use the `performance-engineering` skill); this skill links
  to them where relevant.

## Workflow

1. **Detect context** (the `technology-detection` skill helps). Identify architecture style, runtime, framework, persistence, messaging,
   auth provider, existing error format, logging/tracing setup and conventions. Read the code
   before proposing structure. Reuse what exists; do not introduce a second way of doing a thing.
2. **Clarify the business outcome.** List the success paths and every expected failure
   (not found, conflict, rule violated, unauthorized). Expected failures are part of the contract.
3. **Define the boundary contract.** Request/response shape, status codes, error format,
   idempotency, pagination, auth requirements. See [api-design.md](references/api-design.md).
4. **Validate at the boundary, enforce invariants in the model.** Parse untrusted input into
   trusted types once; the core then works with valid values.
5. **Design data access and the transaction boundary.** One business operation, one transaction,
   as short as possible. See [data-and-transactions.md](references/data-and-transactions.md).
6. **Add resilience only where calls cross a process or network boundary.** Timeouts first.
   See [resilience-and-observability.md](references/resilience-and-observability.md).
7. **Make it observable.** Traces across boundaries, a few meaningful metrics, structured logs
   without PII or secrets.
8. **Handle asynchrony honestly.** If messages or retries are involved, assume at-least-once
   delivery and design for duplicates and reordering. See
   [distributed-systems.md](references/distributed-systems.md).
9. **Verify.** Tests for success and each expected failure, an integration test against a real
   (containerized) database when queries matter, and a check that errors leak no internals.
10. **Report** using the output format below.

## Architecture fit

Apply the same principles; only the mechanics change. Never move a project to another style as a
side effect of a task.

| Concern | Monolith | Modular monolith | Microservices | Serverless |
|---|---|---|---|---|
| Transactions | Local DB transaction | Local, per module; avoid cross-module writes in one tx | Local per service; outbox + events across services | Per invocation; outbox or idempotent handlers |
| Calls between parts | In-process method call, no retries | In-process via module public API | Network: timeouts, retries, circuit breaker | Network or triggers: timeouts, retry policy of the platform |
| Consistency | Strong | Strong inside a module, eventual between modules if decoupled by events | Eventual between services | Eventual; triggers are at-least-once |
| Observability | Logs + metrics; traces optional but cheap | Traces with module attributes | Distributed tracing is essential | Platform tracing + correlation IDs |
| Background work | Hosted worker / in-process queue | Same, per module | Dedicated consumers | Queue/timer triggers |
| Main risk | Big ball of mud | Leaky module boundaries | Distributed monolith, chatty calls | Cold starts, hidden coupling via triggers |

## Rules and heuristics

### API design

- Model resources as nouns and use HTTP methods for their semantics; keep RPC-style action
  endpoints (`POST /orders/{id}/cancel`) for real business commands — do not contort a command
  into a fake resource.
- Return precise status codes: `201` + `Location` on create, `204` when there is no body, `400`
  malformed or invalid input, `401` unauthenticated, `403` forbidden, `404` not found, `409`
  conflict, `412` precondition failed, `422` only if the project already distinguishes semantic
  validation, `429` with `Retry-After`. Never `200` with `{"success": false}`.
- Use one error format everywhere, preferably RFC 9457 Problem Details
  (`application/problem+json`) with a stable `type`, a human `title`, and extension members for
  field errors. Keep the existing format if the project already has a consistent one.
- Paginate every unbounded collection. Prefer cursor (keyset) pagination for large or changing
  data; offset is fine for small admin lists. Cap page size server-side.
- Version only on breaking changes; additive changes need no new version.

### Domain modeling

- Introduce a value object when a primitive has rules or meaning (`Email`, `Money`,
  `OrderId`) — not for every string. A wrapper with no rule is noise.
- Keep invariants inside the type that owns the data; make invalid states unrepresentable when
  cheap. Avoid anemic models where every rule lives in "services" — but do not impose
  aggregates, repositories, domain events and specifications on CRUD. Use DDD tactical patterns
  only where business rules are rich and change often.
- Represent **expected** business outcomes explicitly (result/union types, discriminated return
  values, or well-named outcome enums). Reserve exceptions for the unexpected: bugs, broken
  infrastructure, violated preconditions. Do not use exceptions for control flow — but do not
  wrap every infrastructure failure in a result type either.

### Validation and error handling

- Validate all untrusted input at the boundary: type, format, range, length, allow-lists. Reject
  unknown fields if the framework supports it cheaply. Re-check business rules in the domain;
  the client is never trusted.
- Catch an exception only to add context, translate it at a boundary, or recover. Never swallow.
  Map unhandled exceptions to a generic `500` Problem Details with a trace/correlation ID; log
  the details server-side, never return stack traces.

### Data access

- Always use parameterized queries or the ORM's parameterization. Never concatenate input into
  SQL, shell commands or query strings.
- Watch for N+1: load related data with joins, batching or projections. Select only the columns
  needed. Measure with query logs before optimizing further.
- Schema changes go through versioned migrations reviewed like code. Make them
  backward-compatible across one deployment (expand → migrate → contract).

### Transactions and idempotency

- Keep the transaction around one business operation; never hold it across a network call or user
  think-time.
- When a DB write must also publish a message, use the transactional outbox (or the platform's
  equivalent) instead of dual writes. Not needed when nothing else consumes the change.
- Make retried operations idempotent: idempotency keys for client-initiated `POST`s that move
  money or create resources, natural keys or unique constraints for consumers. Skip it for
  naturally idempotent operations (`PUT`, `DELETE`, pure reads).

### Resilience

- Every network call has a timeout and honours cancellation. No exceptions.
- Retry only transient failures, only idempotent operations, with capped exponential backoff and
  jitter, and a total time budget. Do not retry in multiple layers at once.
- Add circuit breakers and bulkheads when a dependency can fail slowly and drag the caller down —
  not for in-process calls, and not "just in case".

### Observability and logging

- Use OpenTelemetry (or the project's existing standard) for traces, metrics and logs; propagate
  W3C trace context across HTTP and messages.
- Log structured events with stable message templates and named properties, at the right level.
  Never log secrets, tokens, passwords, full card numbers or unneeded PII; redact at the source.
- Prefer one meaningful log at a boundary over logging the same exception at every layer.

### Security

- Authenticate at the edge with a standard protocol (OIDC/OAuth 2.x, mTLS, signed webhooks); do not
  build custom crypto or token formats.
- Authorize every operation on the server, including object-level checks ("can *this* user read
  *this* order?"). Deny by default.
- Keep secrets out of code, config files and logs; load them from a secret store or environment.
- Apply least privilege to DB users, service identities and API scopes.

### Dependencies and resource lifecycle

- Add a dependency only when it removes real complexity; prefer the platform's built-ins. Pin
  versions, keep a lockfile, and scan for vulnerabilities.
- Dispose connections, streams and clients deterministically; reuse expensive clients (HTTP,
  DB pools) instead of creating one per request.

### Background processing

- Make jobs idempotent and resumable; checkpoint long work.
- Bound retries and move poison messages to a dead-letter queue with enough context to replay.
- Use the platform scheduler or a proven library; guard against overlapping runs with a lease
  or lock when duplicates would cause harm.

## Anti-patterns and overengineering guardrails

- Layers that only forward calls (controller → service → manager → repository → DAO) with no
  logic of their own.
- Generic repositories over an ORM that already is one, unless they add real value (e.g.
  enforcing tenant filters).
- Microservices, CQRS, event sourcing or a message bus introduced for a problem a single process
  and a database solve.
- Retries, circuit breakers or caches added without a failure mode or a measurement to justify
  them.
- `catch (Exception) { return null; }`, `200 OK` with error payloads, and leaking exception
  messages or SQL to clients.
- Logging request/response bodies wholesale.

## Output format

Report:

1. **Context detected** — architecture, stack, conventions reused.
2. **Contract** — endpoints/messages, status codes, error shape, idempotency.
3. **Changes** — what was implemented and why it is the simplest fit.
4. **Failure handling** — expected failures, timeouts, retries, transactional guarantees.
5. **Security and observability** — authZ checks, validation, what is logged/traced.
6. **Verification** — tests run and their results; anything not verified.
7. **Trade-offs and follow-ups** — explicitly deferred work and why.

## References

- [api-design.md](references/api-design.md) — open when designing or reviewing endpoints:
  status codes, Problem Details, pagination, filtering, versioning, idempotency keys.
- [data-and-transactions.md](references/data-and-transactions.md) — open for queries, N+1,
  migrations, transaction boundaries, concurrency control and the outbox pattern.
- [resilience-and-observability.md](references/resilience-and-observability.md) — open when
  calling remote dependencies or adding logs, metrics and traces.
- [distributed-systems.md](references/distributed-systems.md) — open when messages, events,
  queues, eventual consistency or background processing are involved.
