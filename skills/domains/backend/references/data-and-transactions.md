# Data access and transactions

Open this file when writing queries, migrations, or code whose correctness depends on what is
committed together.

## 1. Query safety

- Use parameters for every value: prepared statements, ORM parameters, query builders. This is the
  only reliable defence against SQL injection.
- Identifiers (column/table names, sort direction) cannot be parameterized; map them from an
  allow-list.
- Give the application's DB user the least privilege it needs; no schema-change rights at runtime
  unless migrations run in-process by design.

## 2. Query efficiency (measure first)

- **N+1**: a query per row of a parent result. Detect it via SQL logs, ORM diagnostics or traces
  showing many identical DB spans. Fix with a join/include, a batched `IN (…)` query, or a
  projection that loads exactly what the use case needs.
- Project to read models for queries; do not load full aggregates to show a list.
- Disable change tracking for read-only queries when the ORM supports it.
- Index for the access patterns you have (filters, joins, sort keys), verified by the query plan.
  Do not add indexes speculatively; every index costs writes.
- Avoid `SELECT *`, unbounded result sets and client-side filtering of large tables.
- Cache only after measuring, with an explicit invalidation story and TTL.

## 3. Migrations

- Version migrations in source control and review them like code. Check the generated SQL.
- Make them safe for rolling deployments (old and new code run together):
  1. **Expand** — add nullable columns/new tables; dual-write if needed.
  2. **Migrate** — backfill in batches.
  3. **Contract** — remove old columns in a later release.
- Avoid long locks on hot tables (large backfills, index builds without online options).
- Decide explicitly who runs migrations (pipeline step, dedicated job, startup). Running at app
  startup with many instances needs a lock or a single runner.
- Never edit a migration that has already run in a shared environment; add a new one.

## 4. Transaction boundaries

- One business operation = one transaction. Start it at the application/use-case layer, not in
  every repository method.
- Keep transactions short. Never hold one open across HTTP calls, message publishing, user input
  or `sleep`.
- Choose isolation deliberately; the default (often Read Committed) is usually right. Escalate
  only for a known anomaly, and document why.
- In a modular monolith, avoid one transaction writing into several modules' tables; it couples
  them. Use events between modules if they must stay independent.

## 5. Concurrency control

- **Optimistic** (row version/ETag): best default for web apps with low contention. Surface
  conflicts as 409/412 and let the client retry with fresh data.
- **Pessimistic** (`SELECT … FOR UPDATE`, locks): for high contention on a small set of rows
  (inventory counters, sequence allocation). Keep the locked section tiny.
- **Unique constraints** are the cheapest correct guard against duplicates. Enforce uniqueness
  in the database, not only in code ("check-then-insert" races).
- Atomic updates (`UPDATE … SET stock = stock - 1 WHERE stock > 0`) beat read-modify-write.

## 6. Dual writes and the transactional outbox

Problem: saving to the DB and publishing a message are two systems; one can fail after the other
succeeds, leaving consumers inconsistent.

Outbox pattern:

1. In the same DB transaction as the business change, insert the message into an `outbox` table.
2. A relay (poller, CDC, or library) reads unsent rows, publishes them, and marks them sent.
3. Consumers must be idempotent, because the relay can publish a message more than once.

When not to use it: nothing external depends on the change; or the platform already provides
transactional publishing; or losing/duplicating the notification is acceptable (e.g. best-effort
cache invalidation with a TTL fallback).

Inbox (consumer side): record processed message IDs in the same transaction as the handler's
effects to deduplicate. Unique constraints on natural keys can make this unnecessary.

## 7. Distributed transactions

Avoid 2PC/XA across services. Use sagas (orchestrated or choreographed) with explicit
compensations when a business process spans services. Only introduce a saga when the process
genuinely spans independently deployed services; inside one database, use one transaction.

## 8. Connections and resources

- Use pooled connections; open late, close early (dispose deterministically).
- Configure command timeouts; a query without a timeout can hold a pool slot forever.
- Stream large results instead of materializing them in memory.

## 9. Testing data access

- Test queries against the real engine (e.g. a containerized instance), not an in-memory fake,
  when SQL behaviour, constraints or transactions matter.
- Keep tests independent: per-test transactions rolled back, or per-test data with unique keys.
- Test migrations up from the previous production schema in CI.

## Review checklist

- [ ] No string-built SQL with input; identifiers allow-listed.
- [ ] No N+1 in loops; read paths project only needed data.
- [ ] Transaction scope = one business operation; no remote calls inside.
- [ ] Uniqueness enforced by constraints.
- [ ] Messages published via outbox (or justified otherwise); consumers idempotent.
- [ ] Migrations backward compatible with the running version.
