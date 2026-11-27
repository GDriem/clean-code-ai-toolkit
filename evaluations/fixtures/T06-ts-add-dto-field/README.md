# customer-ui

React 19 components for the customer area.

- `src/api/customer.ts` — `Customer` type, `parseCustomer` (manual validation of the API JSON) and
  `fetchCustomer`.
- `src/components/CustomerCard.tsx` — customer details card.
- Tests: Vitest + Testing Library (jsdom), next to the components (`*.test.tsx`).

## Build and test

Requires Node.js 22+.

```bash
npm ci
npx tsc --noEmit
npm run lint
npm test
```

Note: Vite/Vitest cannot resolve files whose absolute path contains `#`. Run the tests from a
directory whose path has no `#` (for example, a fresh clone in a temporary folder).
