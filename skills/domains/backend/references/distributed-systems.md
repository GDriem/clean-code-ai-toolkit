# Distributed systems and background processing

Open this file when work involves messages, events, queues, scheduled jobs, webhooks, more than one
process, or eventual consistency. Many "monoliths" are distributed the moment they use a queue or
call a third-party API.

## 1. Assume the fallacies are false

The network is not reliable, latency is not zero, bandwidth is finite, topology changes, clocks
drift. Design every cross-process interaction for timeouts, duplicates, reordering and partial
failure.

## 2. Delivery semantics

- Most brokers and serverless triggers provide **at-least-once** delivery. Exactly-once
  *delivery* is not available end to end; aim for exactly-once *effect* via idempotent handlers.
- **At-most-once** (fire and forget) is acceptable only when losing a message is acceptable
  (metrics, best-effort notifications).

## 3. Idempotent consumers

Pick the cheapest mechanism that works:

1. Naturally idempotent operations (set state to X, upsert by key).
2. Unique constraint on a natural/business key.
3. Processed-message (inbox) table updated in the same transaction as the effect.
4. Version checks: ignore events older than the stored version.

## 4. Ordering

- Do not assume global ordering. Brokers usually guarantee order only within a partition/session
  key, and only with a single consumer per key.
- If order matters, partition by the entity key (e.g. `orderId`) and/or carry a sequence/version
  number so consumers can detect stale or out-of-order events.
- If order does not matter, do not pay for it (it limits parallelism).

## 5. Eventual consistency

- Make it explicit in the UX and API: return `202` with a status resource, show "processing"
  states, and tolerate read-after-write lag.
- Define the maximum acceptable staleness and monitor it (queue age, consumer lag).
- Keep strong consistency where the business needs it (money, stock) — within one service and one
  database.

## 6. Messages and events

- **Commands** ("ReserveStock") target one handler; **events** ("OrderPlaced") announce a fact to
  any number of subscribers. Name events in the past tense.
- Include: message ID, type, schema version, occurred-at timestamp, correlation/trace context,
  and the minimal data consumers need (or a reference to fetch more).
- Evolve schemas additively; consumers ignore unknown fields. Version the type on breaking
  changes and run both during the transition.
- Do not put secrets or unnecessary PII into messages; they are stored and replayed.

## 7. Poison messages and dead-lettering

- Bound delivery attempts; after the limit, move the message to a dead-letter queue (DLQ) with the
  failure reason.
- Distinguish transient failures (retry with backoff) from permanent ones (validation, unknown
  type → dead-letter immediately).
- Monitor DLQ depth and age; provide a tool or runbook to inspect, fix and replay.

## 8. Background jobs and scheduling

- Use the platform scheduler or a proven library; avoid hand-rolled `while(true) { sleep }` loops
  without shutdown handling.
- Handle graceful shutdown: stop taking work, finish or checkpoint in-flight items within the
  shutdown window.
- Prevent overlapping runs when duplicates harm (distributed lease/lock with expiry, or a unique
  "job run" row). Prefer making the job idempotent so overlaps are harmless.
- Process large workloads in batches with checkpoints so a restart resumes instead of restarting.
- Use UTC for schedules and storage; be explicit about time zones for business calendars.

## 9. Sagas and compensations

When a business process spans services: orchestrate (a coordinator drives steps) for complex
flows with many branches; choreograph (services react to events) for short, linear flows. Every
step needs a compensating action or a clear manual-resolution path. Do not introduce sagas inside
a single database — use one transaction.

## 10. Service boundaries

- Split along business capabilities with their own data, not along technical layers.
- Avoid synchronous call chains (A → B → C → D); each hop multiplies latency and failure
  probability. Prefer events or data replication for read needs.
- A shared database between services is coupling; acceptable as a transitional step, not a target.
- If services must deploy together, they are one service; consider merging them (modular monolith).

## 11. Serverless specifics

- Functions are stateless and may run concurrently and more than once; idempotency is mandatory.
- Respect execution time limits; hand long work to queues/durable orchestration.
- Reuse clients across invocations (static/singleton) to avoid connection exhaustion.
- Account for cold starts in latency budgets before choosing heavier frameworks.

## Review checklist

- [ ] Handlers idempotent; duplicates are harmless.
- [ ] Ordering requirements stated and enforced by key/version, or explicitly not needed.
- [ ] Retry limits and DLQ configured and monitored.
- [ ] Trace context carried in messages.
- [ ] Jobs handle shutdown, overlap and resumption.
- [ ] Eventual consistency visible in the API/UX where it exists.
