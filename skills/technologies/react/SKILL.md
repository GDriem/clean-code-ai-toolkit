---
name: react
description: >-
  Idiomatic React guidance: function components and hooks, state placement, effects discipline,
  composition over inheritance, version-aware features (React 18 concurrency, React 19 Actions,
  use(), ref as prop, React Compiler, Server Components via frameworks) and quality gates
  (eslint-plugin-react-hooks, Testing Library, Vitest/Jest). Use when editing .jsx/.tsx components or
  a project depending on react, react-dom, Next.js, Remix/React Router or Vite React. Complements
  the frontend, typescript and testing skills.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# React

## Purpose

Guide the agent to write React the way the React team documents it: components as pure functions
of props and state, hooks for state and synchronisation, composition for reuse, and as few effects
as possible. General UI concerns (accessibility, performance budgets, state architecture) live in
the `frontend` skill; type-level advice lives in `typescript`.

## When to use / When not to use

Use when `package.json` depends on `react`/`react-dom`, or on `next`, `react-router` (framework
mode), `@remix-run/*`, `react-native`, `expo`; or when `.jsx`/`.tsx` files return JSX.

Do not use for Preact/Solid/Qwik (similar syntax, different semantics) or for non-UI TypeScript.
For React Native, the component and hook rules apply; platform APIs do not.

## Workflow

1. Read the installed React version (lockfile or `node_modules/react/package.json`) and the
   framework (Next.js App Router vs Pages Router, React Router, Vite SPA). Framework conventions win.
2. Check whether the React Compiler is enabled (Babel/Vite/Next config,
   `babel-plugin-react-compiler`). If yes, do not add manual memoisation.
3. Check the state/data libraries in use (TanStack Query, SWR, Redux Toolkit, Zustand, Jotai) and
   reuse them instead of hand-rolling fetching or global state.
4. Follow existing patterns for styling, forms and folder structure.
5. Run lint (with hooks rules), type check and tests.

## Version-sensitive guidance

Always confirm the version; when unsure, verify on react.dev (blog and reference).

- **React 18**: automatic batching, `createRoot`, `useId`, `useTransition`/`useDeferredValue`,
  `useSyncExternalStore` for external stores. StrictMode double-invokes effects in development —
  that is intentional, fix the effect's cleanup rather than disabling StrictMode.
- **React 19** (only if installed): Actions (async functions in transitions, `<form action={fn}>`),
  `useActionState`, `useOptimistic`, `useFormStatus` (react-dom), the `use()` API for promises and
  context, `ref` as a regular prop (so `forwardRef` is unnecessary for new code), `<Context>` as a
  provider, document metadata tags. Do not use any of these in an 18.x project.
- **Later 19.x minor releases** added further APIs (e.g. `useEffectEvent`, `<Activity>`); verify
  the minor version in the release notes before using them.
- **React Compiler**: auto-memoises components and hooks. It works best with React 19 and supports
  older versions through a runtime package — verify current requirements in the docs. With it,
  remove the urge to add `useMemo`/`useCallback`/`memo` by hand.
- **Server Components / Server Functions** (`"use server"`, async components) require a framework
  that supports them (e.g. Next.js App Router). Never add them to a plain Vite SPA.

## Idioms and conventions

- **Function components only** for new code. Class components remain only for legacy code and
  error boundaries (or use the project's `react-error-boundary`).
- **Purity.** Rendering must not mutate external variables, read refs, or trigger side effects.
- **State placement.** Keep state as local as possible; lift it to the closest common parent only
  when siblings need it; use context for rarely-changing, widely-read values (theme, auth), not as a
  global store for frequently-changing data.
- **Derive, don't sync.** Compute values during render from props/state instead of copying them into
  state with an effect. Use a `key` to reset a subtree's state.
- **Effects are for synchronising with external systems** (subscriptions, DOM APIs, non-React
  widgets). Not for data transformation, event handling or chaining state updates. Data fetching
  belongs in the framework loader, a server component, or a library like TanStack Query; a raw
  `useEffect` fetch needs cleanup/ignore logic for races.
- **Custom hooks** (`useSomething`) extract reusable stateful logic. Do not make a hook for logic
  that uses no hooks — that is a plain function.
- **Composition.** Use `children`, props that accept elements, and small components. Never use
  component inheritance; avoid HOC/render-prop stacks when a hook does the job.
- **Keys** must be stable identities from data, not array indexes for reorderable lists, and never
  `Math.random()`.
- **Naming.** `PascalCase` components and their files (or the project's convention), `useX` hooks,
  `onX` props for callbacks and `handleX` for the handlers that implement them.
- **Forms.** Prefer uncontrolled inputs + `FormData` (or React 19 form actions) for simple forms;
  controlled inputs or the project's form library when you need per-keystroke validation.

## Quality gates

- Lint: ESLint with `eslint-plugin-react-hooks` (rules-of-hooks, exhaustive-deps; newer versions
  include React Compiler diagnostics) and `eslint-plugin-jsx-a11y` if configured. Never silence
  `exhaustive-deps` without a comment explaining why.
- Types: `tsc --noEmit` (see the `typescript` skill).
- Tests: Vitest or Jest with React Testing Library — query by role/label, assert on what the user
  sees, use `user-event`. Playwright/Cypress for end-to-end flows.
- Format: Prettier/Biome as configured. Dependencies: `npm audit` or the project's equivalent.

## Anti-patterns (including typical AI-generated code)

- `useEffect` + `setState` to mirror props or compute derived data.
- `useMemo`/`useCallback` on every value "for performance" without a measured problem or a
  memoised consumer — and never when the React Compiler is on.
- Fetching in `useEffect` without cleanup, loading/error states, or race handling, when the project
  already has a data library.
- Prop drilling replaced reflexively by a giant global context or store.
- Defining components inside other components (remounts every render).
- Mutating state (`state.items.push(x); setState(state)`).
- Using React 19 APIs in an 18 project, or `"use client"`/`"use server"` outside a supporting
  framework.
- Service classes, DI containers or "ViewModel" layers transplanted from Angular/C# into React.
- `dangerouslySetInnerHTML` with unsanitised input (see `secure-coding`).
- Snapshot tests as the only test; testing implementation details (internal state, hook calls).

## Principle mapping

| Principle | Idiomatic React expression | When not to push it |
|---|---|---|
| SRP | Small components; custom hooks own one concern | Do not split a component just because it passes 100 lines if it is cohesive. |
| OCP | Composition via `children`/slots and props, not configuration flags | A couple of boolean props is fine; refactor at the third variant. |
| LSP / ISP | Components accept the minimal props they use | Don't spread unknown props onto DOM elements blindly. |
| DIP | Inject behaviour through props, context, or hooks | No DI container; context is enough. |
| DRY | Extract hooks/components after the second or third repeat | Similar JSX with different intent is not duplication. |
| Separation of concerns | Colocate markup, logic and styles per component | Do not force MVC layers onto components. |

## Output format

Report: React and framework versions detected, whether the compiler is enabled, components/hooks
changed, any effects added (with the external system they sync with), and lint/type/test results.

## References

- [references/hooks-pitfalls.md](references/hooks-pitfalls.md) — open when writing or reviewing
  `useEffect`, dependency arrays, memoisation, refs, or stale closures.
