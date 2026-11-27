# API design

Open this file when designing or reviewing an HTTP API contract. Adapt to the project's existing
conventions first; consistency within one API beats any rule here.

## 1. Resource modeling

- Name collections with plural nouns: `/orders`, `/orders/{orderId}/lines`.
- Nest only for true containment and at most one or two levels; otherwise link by ID
  (`/shipments?orderId=…`).
- Use stable, opaque identifiers. Do not expose auto-increment IDs when enumeration is a risk;
  either way, authorize every access.
- Business commands that are not CRUD may be explicit: `POST /orders/{id}/cancel`. This is clearer
  than `PATCH /orders/{id} {"status":"cancelled"}` when cancellation has rules and side effects.
  When not to: if the "command" is really a field update with no rules, use `PATCH`/`PUT`.
- Do not mirror database tables in the API. The API is a contract for consumers; the schema is an
  implementation detail.

## 2. Methods and status codes

| Method | Semantics | Typical success |
|---|---|---|
| GET | Safe, idempotent read | 200, 304 with conditional requests |
| POST | Create or non-idempotent command | 201 + `Location`, 202 for async, 200 with body for commands |
| PUT | Full replace, idempotent | 200 or 204 |
| PATCH | Partial update | 200 or 204 |
| DELETE | Remove, idempotent | 204 (also 204 or 404 on repeat — pick one, document it) |

| Status | Use for |
|---|---|
| 400 | Malformed request or failed input validation |
| 401 | Missing/invalid credentials (include `WWW-Authenticate`) |
| 403 | Authenticated but not allowed |
| 404 | Not found **or** not visible to this caller (avoid leaking existence) |
| 409 | Conflict with current state (duplicate, invalid transition) |
| 412 | `If-Match` precondition failed (optimistic concurrency) |
| 415 / 406 | Unsupported content type / not acceptable |
| 422 | Semantic validation — only if the project already separates it from 400 |
| 429 | Rate limited; send `Retry-After` |
| 500 | Unexpected server error; generic body |
| 502 / 503 / 504 | Upstream failure / temporarily unavailable / upstream timeout |

## 3. Errors: RFC 9457 Problem Details

RFC 9457 (which obsoletes RFC 7807) defines `application/problem+json`:

```json
{
  "type": "https://errors.example.com/order-not-cancellable",
  "title": "Order cannot be cancelled",
  "status": 409,
  "detail": "Order 8f3c… has already shipped.",
  "instance": "/orders/8f3c…/cancel",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
  "errors": { "reason": ["Shipped orders must be returned instead."] }
}
```

- `type` is a stable identifier clients can switch on; document each one. `about:blank` is
  acceptable when the status code says everything.
- `detail` is for humans and must not contain stack traces, SQL, internal hostnames or secrets.
- Add extension members (`errors`, `traceId`, `code`) consistently.
- If the project already has a different consistent error format, keep it; do not ship two.

## 4. Validation

- Validate shape and syntax at the boundary (types, required, length, ranges, formats,
  allow-lists for enums and sort fields).
- Return all field errors at once, keyed by field path.
- Limit body size, array lengths and string lengths to protect the server.
- Business rules (e.g. "credit limit exceeded") belong to the domain and usually map to 409 or 422.

## 5. Pagination, filtering, sorting

- **Cursor/keyset** (`?after=<opaque>&limit=50`): stable under inserts, efficient on large tables;
  requires a unique, indexed sort key. Default choice for feeds and large datasets.
- **Offset** (`?page=3&pageSize=50`): simple, supports "jump to page"; degrades on deep pages and
  skips/duplicates under concurrent writes. Fine for small, admin-style lists.
- Always enforce a maximum `limit`. Return a `next` cursor/link; return total counts only when
  cheap or explicitly needed.
- Allow-list filter and sort fields; never pass them into dynamic SQL unvalidated.

## 6. Concurrency and caching

- Use `ETag` + `If-Match` for optimistic concurrency on updates that can race; respond 412 on
  mismatch. Not needed for append-only or single-writer resources.
- Use `ETag`/`If-None-Match` or `Cache-Control` for cacheable reads only after considering
  authorization (never cache per-user data in shared caches).

## 7. Idempotency keys

- For non-idempotent `POST`s with costly side effects (payments, orders, emails), accept an
  `Idempotency-Key` header.
- Store key + request fingerprint + response atomically with the operation; on repeat, return the
  stored response. Reject reuse of a key with a different payload (409 or 422).
- Scope keys per client/tenant and expire them after a documented window.
- When not to: reads, `PUT`, `DELETE`, or operations already deduplicated by a natural unique key.

## 8. Long-running operations

Return `202 Accepted` with a `Location` to a status resource; the status resource eventually
links to the result. Do not hold HTTP requests open for minutes.

## 9. Versioning and evolution

- Additive changes (new optional fields, new endpoints) are not breaking. Consumers must ignore
  unknown fields.
- Breaking changes: removing/renaming fields, changing types or semantics, new required inputs,
  stricter validation. Version these via the project's chosen scheme (URL segment, header or media
  type) — pick one and keep it.
- Deprecate with a timeline (`Deprecation`/`Sunset` headers if the project uses them) and
  telemetry on who still calls old versions.
- Do not version preemptively; `v1` alone is fine until a breaking change exists.

## 10. Contract documentation

Generate OpenAPI (or the protocol's schema) from code or keep a reviewed spec, whichever the
project does. Document error `type`s, auth scopes, pagination and idempotency behaviour.

## Review checklist

- [ ] Status codes match outcomes; no `200` for failures.
- [ ] One error format; no internals leaked.
- [ ] Every collection paginated with a capped limit.
- [ ] Input validated at the boundary; filter/sort fields allow-listed.
- [ ] Object-level authorization on every resource access.
- [ ] Idempotency considered for retried or costly commands.
- [ ] Breaking changes identified and versioned.
