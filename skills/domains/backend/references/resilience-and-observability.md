# Resilience and observability

Open this file when code calls something over a network (database, cache, HTTP/gRPC service,
broker, third-party API) or when adding logs, metrics or traces.

## Part A — Resilience

Resilience patterns are for calls that **cross a process or network boundary**. In-process method
calls do not need retries, circuit breakers or timeouts.

### 1. Timeouts (always)

- Every remote call has a timeout shorter than the caller's own deadline.
- Propagate cancellation/deadlines from the inbound request to outbound calls, so abandoned work
  stops.
- Distinguish connect timeout from overall request timeout where the client allows it.

### 2. Retries (selectively)

Retry only when **all** are true:

- The failure is transient (timeouts, connection resets, 408, 429, 502, 503, 504, deadlocks,
  throttling) — never 400/401/403/404/409/422.
- The operation is idempotent, or protected by an idempotency key.
- There is time budget left.

How:

- Exponential backoff with jitter (randomize delays) to avoid synchronized retry storms.
- Cap attempts (often 2–3) and total duration; respect `Retry-After`.
- Retry at one layer only. SDKs and brokers often retry already — check before adding another
  layer; nested retries multiply load.
- Log/trace each retry attempt at debug/info and the final failure at warning/error.

### 3. Circuit breakers

Open the circuit when a dependency keeps failing, so callers fail fast and the dependency can
recover. Use when the dependency is shared, can degrade slowly, and failing fast has a meaningful
fallback or error. Not for: in-process code, a dependency without which nothing works anyway in a
single-purpose worker (a timeout + bounded retries may be enough).

### 4. Bulkheads and rate limits

Isolate resources (separate connection pools, concurrency limits per dependency) so one slow
dependency cannot exhaust all threads/connections. Add when one dependency is known to be slow or
bursty; otherwise defaults suffice.

### 5. Fallbacks and degradation

Fallbacks must be honest: return cached/stale data clearly marked, or a partial response — never
silently fabricate success. If no correct fallback exists, fail fast with a clear error (503).

### 6. Health checks

- **Liveness**: process is not deadlocked. Do not check dependencies here (it causes restart
  cascades).
- **Readiness**: can serve traffic; may check critical dependencies.

### 7. Prefer proven libraries

Use the platform's resilience library (for example the `modern-dotnet` skill covers .NET's) rather
than hand-written retry loops, and configure it centrally per dependency.

## Part B — Observability

### 8. OpenTelemetry

- Use OpenTelemetry SDKs or the project's existing vendor-neutral setup for **traces, metrics and
  logs**. Export via OTLP to whatever backend the team uses.
- Rely on auto-instrumentation for HTTP, gRPC, DB and messaging clients; add manual spans only for
  meaningful business steps.
- Propagate W3C Trace Context (`traceparent`, `tracestate`) across HTTP and inside message
  headers so asynchronous flows stay connected.
- Follow OpenTelemetry semantic conventions for attribute names (`http.request.method`,
  `db.system`, etc.) instead of inventing names.
- Set `service.name`, `service.version` and `deployment.environment` resource attributes.

### 9. Metrics

- Start with RED for request handlers (Rate, Errors, Duration) and USE for resources
  (Utilization, Saturation, Errors).
- Add a few business metrics that answer real questions (orders placed, payments failed).
- Keep label/attribute cardinality bounded — no user IDs, order IDs or raw URLs as metric labels.

### 10. Structured logging

- Use message templates with named properties: `"Order {OrderId} cancelled by {UserId}"`, not
  string concatenation. Stable templates make logs queryable.
- Levels: `Error` = needs attention; `Warning` = unexpected but handled; `Information` = business
  milestones; `Debug`/`Trace` = diagnostics, off in production by default.
- Include the trace/correlation ID in every log record (OpenTelemetry log correlation does this).
- Log an exception **once**, where it is handled, with context. Do not log-and-rethrow at every
  layer.
- **Never log**: passwords, tokens, API keys, session cookies, connection strings, full card
  numbers, secrets; avoid unnecessary PII (emails, names, addresses, IPs depending on policy).
  Redact or hash at the source; do not rely on downstream scrubbing.
- Do not log entire request/response bodies. Log identifiers and sizes.
- Watch volume: logs in hot loops cost money and latency. Sample or aggregate.

### 11. Correlation

- Accept an inbound trace context; generate one if absent.
- Return the trace ID in error responses (e.g. Problem Details `traceId`) so support can find the
  logs.
- Carry the context into background jobs and messages.

### 12. Alerts

Alert on symptoms users feel (error rate, latency SLO burn, queue age), not on every exception.
Every alert should be actionable.

## Review checklist

- [ ] Every remote call has a timeout and cancellation.
- [ ] Retries only on transient errors, idempotent ops, with jitter and caps; one layer only.
- [ ] Breakers/bulkheads justified by a real failure mode.
- [ ] Traces propagate across HTTP and messages.
- [ ] Logs structured, correlated, free of secrets and unnecessary PII.
- [ ] Metrics have bounded cardinality.
