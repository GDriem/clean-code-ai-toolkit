# orders-api

Express + PostgreSQL (`pg`) API for customer orders.

- `src/routes/orders.ts` — `GET /orders?customerId=...`.
- `src/db.ts` — `pg` connection pool (`DATABASE_URL`); `src/app.ts` builds the Express app;
  `src/server.ts` starts it.
- `test/` — Vitest tests against an in-memory PostgreSQL (`pg-mem`); no database server needed.
- `checks/` — checks used by the evaluation harness (`npm run test:checks`); not part of `npm test`.

## Build and test

Requires Node.js 22+.

```bash
npm ci
npm run build
npm run lint
npm test
```

Note: Vite/Vitest cannot resolve files whose absolute path contains `#`. Run the tests from a
directory whose path has no `#` (for example, a fresh clone in a temporary folder).
