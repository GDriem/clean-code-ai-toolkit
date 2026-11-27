# Hooks Pitfalls

Focused catalogue of hook mistakes, the symptom, and the idiomatic fix. Verify API availability
against the project's React version.

## 1. You might not need an effect

| Instead of… | Do… |
|---|---|
| Effect that sets `fullName` from `first` + `last` | Compute `const fullName = first + " " + last` during render. |
| Effect that filters a list into state | Compute during render; wrap in `useMemo` only if measured slow and no compiler. |
| Effect that resets state when a prop changes | Give the component `key={prop}`. |
| Effect reacting to a click by watching state | Do the work in the event handler. |
| Effect chains (A sets B, effect on B sets C) | Compute in one place / one handler. |
| Effect notifying the parent of state changes | Call the parent callback in the same handler that updates state, or lift state. |

Effects remain correct for: subscriptions, timers, manual DOM work, syncing with non-React widgets,
analytics on mount, and fetching when no framework/library handles it.

## 2. Dependency arrays

- List every reactive value the effect reads. Do not lie to the linter; change the code instead.
- Object/function dependencies recreated every render cause effect loops. Fix by moving the
  object/function inside the effect, outside the component (if it uses no props/state), or
  depending on primitive fields.
- Need the latest value without re-running the effect? Use `useEffectEvent` if the project's
  React version provides it (verify), otherwise a ref updated in an effect.
- `// eslint-disable-next-line react-hooks/exhaustive-deps` requires a written justification.

## 3. Cleanup and races

```tsx
useEffect(() => {
  let ignore = false;
  fetchUser(id).then((user) => { if (!ignore) setUser(user); });
  return () => { ignore = true; };
}, [id]);
```

- Every subscription, listener, interval or `AbortController` needs a cleanup.
- StrictMode runs mount → unmount → mount in development to expose missing cleanups.

## 4. Stale closures

- Callbacks in `setInterval`/listeners capture state from their render. Use the updater form
  `setCount((c) => c + 1)` or read from a ref.
- Async handlers see the state from when they started; do not assume it is current after `await`.

## 5. Memoisation

- `useMemo`/`useCallback`/`memo` are performance hints, not semantics. Add them only when a
  profiler shows wasted renders or a memoised child/effect depends on referential stability.
- With the React Compiler enabled, do not add them manually; the compiler bails out on code that
  breaks the Rules of React — fix the code rather than fighting it.

## 6. Refs

- Do not read or write `ref.current` during render (except lazy init). Refs are for values that do
  not affect output: DOM nodes, timer ids, latest-callback storage.
- In React 19, function components receive `ref` as a prop; `forwardRef` is only for older versions.

## 7. Rules of Hooks

- Call hooks at the top level of components or custom hooks — never in conditions, loops, or after
  an early return. (`use()` is the documented exception that may be called conditionally.)
- Do not call hooks from regular functions; if a helper needs a hook, it is a custom hook (`useX`).

## 8. State updates

- Never mutate state objects/arrays; create new ones (spread, `map`, `filter`, `toSorted`) or use
  Immer if the project does.
- Group related state into one object or `useReducer` when updates always change them together;
  keep unrelated state separate.
- Avoid redundant state (anything derivable from other state/props).
