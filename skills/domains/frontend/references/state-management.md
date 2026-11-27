# State management

Open this file when deciding where a piece of state lives, when choosing a state or
data-fetching library, or when debugging state that gets out of sync.

## 1. Classify the state

| Kind | Examples | Default home |
|---|---|---|
| Local UI state | input text, open/closed, hover, current step | The component that uses it |
| Shared UI state | selected item used by siblings | Nearest common parent (lift state up) |
| Derived state | filtered list, totals, `canSubmit` | Computed during render — not stored |
| URL state | filters, sort, page, selected tab, search query | Route/query parameters |
| Server state | users, orders, product lists | Data-fetching/cache library or framework loader |
| Form state | values, touched, errors | Form library or local state |
| App-wide client state | session, theme, locale, feature flags | Context/DI service or small global store |
| Persistent client state | drafts, preferences | Storage with a schema/version and a fallback |

## 2. Decision steps

1. Can it be **computed** from existing props/state? Compute it. Stop.
2. Should users be able to **share/bookmark/reload** it? Put it in the URL.
3. Does it come from the **server**? Use the server-cache layer (request deduplication, caching,
   revalidation, invalidation after mutations). Do not mirror it into a global store.
4. Is it used by **one component**? Keep it local.
5. Is it used by **a subtree**? Lift to the common parent; use context/DI if prop drilling becomes
   painful (more than ~3 levels of pass-through).
6. Is it truly **app-wide** and changed from many places? Then consider a global store.

## 3. Rules

- **Single source of truth.** Each fact lives in one place. Copying props into state and syncing
  with effects causes stale-data bugs; derive instead, or key the component to reset it.
- **Avoid effect chains.** "When A changes set B, when B changes fetch C" is a smell. Compute B
  from A; trigger fetches from events or the data layer.
- **Normalize** large relational client data by ID when the same entity appears in several
  places; do not normalize small, read-only lists.
- **Immutability** where the framework relies on reference changes for updates (React, signals
  with equality checks, OnPush). Follow the framework's model.
- **Model state machines explicitly** for multi-step flows (`idle | loading | success | error`)
  using discriminated unions instead of several booleans (`isLoading && isError` should be
  impossible).
- **Optimistic updates** only when the action rarely fails and rollback is clear; always handle
  the failure path and reconcile with the server response.
- **Persisted state** must be versioned and tolerate missing/corrupt data. Never persist secrets
  or tokens to `localStorage`.

## 4. Server state specifics

- Configure stale times deliberately; refetch on focus/reconnect only where data changes often.
- Invalidate or update the cache after mutations; do not manually refetch everything.
- Cancel in-flight requests when parameters change to avoid out-of-order responses overwriting
  newer data.
- Handle pagination and infinite lists through the cache layer's primitives.
- In SSR/SSG frameworks, prefer the framework's loaders/server components for initial data and
  hydrate the cache from them rather than fetching twice.

## 5. Choosing libraries

- Use what the project already uses. Adding a second store or fetching library needs a strong
  reason.
- For a new project, start with framework built-ins (local state, context/services, signals) plus
  one server-state library if the app is data-heavy. Add a global store only when the built-ins
  hurt.
- See the `react`, `angular` or `vue` skills, when available, for idiomatic options.

## 6. Smells

- A global store holding form inputs, modal visibility or fetched lists.
- `useEffect`/watchers whose only job is to set another piece of state.
- Boolean soup: `isLoading`, `isError`, `isSuccess`, `isEmpty` as separate flags.
- The same entity fetched and stored in three places with different freshness.
- Props named `initialX` silently ignored after the first render without documentation.
