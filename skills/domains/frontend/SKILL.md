---
name: frontend
description: >-
  Build and review user interfaces that are accessible, maintainable, secure and fast enough,
  on any framework. Covers component composition, separation of concerns, state management
  (local first, derived state, server vs client state), accessibility (WCAG 2.2 AA, semantic
  HTML, keyboard, focus, ARIA only when needed), responsive design, type safety, rendering
  performance (measure first), error boundaries, loading/empty/error states, API integration,
  form validation, design systems, frontend security (XSS, CSP, token storage, dependencies)
  and user-centric component testing. Use when creating or reviewing components, pages, forms,
  client state, data fetching or UI tests in React, Angular, Vue, Svelte or plain web code.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: domains
  version: "1.0.0"
---

# Frontend

## Purpose

Help the agent produce UI code that every user can operate, that is easy to change, that keeps
one source of truth for each piece of state, and that is only as optimized and abstracted as
measurements and real reuse justify. The skill is framework-agnostic; for idioms, combine it with
the `react`, `angular`, `vue` or `typescript` skills when they are available.

## When to use

- Creating or changing components, pages, layouts, forms or navigation.
- Adding client state, data fetching, caching or optimistic updates.
- Reviewing UI code for accessibility, security, performance or testability.
- Introducing or extending a design system or component library.

## When not to use

- Backend endpoints and data modeling (use the `backend` skill).
- Pure styling tweaks with no behaviour change: apply only the accessibility contrast/focus rules.
- Prototypes explicitly marked throwaway: still keep semantic HTML and avoid XSS sinks.
- Broader security reviews (use the `secure-coding` skill) and general test strategy (use the
  `testing` skill).

## Workflow

1. **Detect context** (the `technology-detection` skill helps). Framework and version, language (TS/JS and strictness), styling approach,
   state and data-fetching libraries, design system, test tools, lint rules (including a11y
   linters), browser support. Follow existing patterns; do not add a second state library or
   styling system.
2. **Model the UI states first.** For each view: loading, empty, error, partial, success,
   and permission-denied where relevant. Missing states are the most common UI bug.
3. **Decide where each piece of state lives** (see rules). Identify server state vs client state.
4. **Compose components.** Start with semantic HTML; split by responsibility, not by line count
   alone.
5. **Build accessibly from the start** — keyboard, focus, labels, contrast. Retro-fitting is
   expensive. Use [accessibility-checklist.md](references/accessibility-checklist.md).
6. **Integrate the API** with typed contracts, cancellation, and error mapping.
7. **Validate forms** on the client for UX and rely on the server for truth.
8. **Test user behaviour**, not implementation details.
9. **Check performance only if there is a symptom or budget**; measure before optimizing. See
   [frontend-performance.md](references/frontend-performance.md).
10. **Report** using the output format below.

## Rules and heuristics

### Components and separation of concerns

- A component should have one reason to change. Split when a component mixes data fetching,
  business rules and complex rendering, or when a part is reused — not merely to hit a line limit.
- Prefer composition (children/slots, render props, content projection) over configuration via
  dozens of boolean props. More than ~3 boolean props that interact is a smell.
- Keep business rules and formatting logic in plain functions/modules that are testable without
  rendering.
- Do not create a shared "generic" component until a second real use exists. Duplication is
  cheaper than the wrong abstraction.

### State management

- Keep state as local as possible; lift it only to the nearest common owner that needs it.
- **Derive, don't duplicate.** If a value can be computed from props/state (filtered lists,
  totals, `isValid`), compute it during render instead of syncing it with effects.
- Treat **server state** (cached remote data) differently from **client state** (UI state). Use
  the project's data-fetching/cache library for server state; do not copy fetched data into a
  global store by hand.
- Introduce a global store only for genuinely app-wide client state (auth session, theme,
  feature flags) that is painful to pass. Context/DI is not a performance tool.
- Put shareable view state (filters, tab, page) in the URL when users expect to bookmark or share
  it. See [state-management.md](references/state-management.md).

### Accessibility (WCAG 2.2 AA)

- Use native elements first: `<button>` for actions, `<a href>` for navigation, `<label>` for
  inputs, headings in order, landmarks (`<main>`, `<nav>`). Native semantics give keyboard and
  screen reader support for free.
- Every interactive element is reachable and operable by keyboard with a visible focus indicator
  that is not obscured.
- Manage focus on route changes, dialogs (trap and return focus) and after destructive actions.
- Use ARIA only when no native element fits, and then follow the ARIA Authoring Practices pattern
  completely. Wrong ARIA is worse than none.
- Text contrast ≥ 4.5:1 (3:1 for large text and UI components); never convey meaning by color
  alone; touch targets at least 24×24 CSS px.
- Announce async status changes (errors, "saved", results count) via live regions sparingly.

### Responsive design

- Mobile-first, fluid layouts with flex/grid and relative units; breakpoints where the content
  breaks, not per device.
- Content must reflow at 320 CSS px width and support 200% text zoom without loss.
- Respect `prefers-reduced-motion` and `prefers-color-scheme` where the design supports them.

### Type safety and API integration

- Type component props and API contracts; generate client types from OpenAPI/GraphQL schemas
  when the project has them. Validate untrusted runtime data at the boundary when the backend
  is not under your control.
- Centralize HTTP concerns (base URL, auth header, error mapping, retries) in one client; do not
  scatter `fetch` calls with copy-pasted handling.
- Cancel stale requests (AbortController or framework equivalent) on unmount or input change to
  avoid race conditions.
- Map API errors (e.g. Problem Details) to user-facing messages; never render raw server errors.

### Loading, empty and error states; error boundaries

- Show skeletons or spinners only after a short delay for fast responses; keep layout stable.
- Empty states explain what is missing and offer the next action.
- Errors are specific, recoverable (retry), and announced to assistive tech.
- Wrap independent regions in error boundaries (or the framework's equivalent) so one failure does
  not blank the whole page; report the error to monitoring.

### Forms

- Label every field; associate errors with `aria-describedby`; move focus to the first error or
  an error summary on submit.
- Validate on blur/submit, not on every keystroke for fields the user has not finished.
- Client validation is UX; the server re-validates everything. Display server field errors next
  to the fields.
- Prevent double submission; keep user input on failure.

### Design systems

- Use the project's design tokens and components before writing custom ones. Extend the system
  instead of overriding styles locally.
- Build a design system only when several products/teams share UI; a single app needs a small set
  of consistent components, not a platform.

### Security

- Let the framework escape output. Avoid raw HTML sinks (`innerHTML`, `dangerouslySetInnerHTML`,
  `v-html`, `bypassSecurityTrust*`); if unavoidable, sanitize with a maintained sanitizer.
- Validate URLs before using them in `href`/`src` (block `javascript:`).
- Prefer HttpOnly, Secure, SameSite cookies (or a backend-for-frontend) for session tokens over
  `localStorage`, which any XSS can read. If tokens must live in JS, keep them in memory and short-lived.
- Deploy a Content Security Policy; avoid `unsafe-inline`/`unsafe-eval` where feasible.
- Never put secrets in frontend code or env variables bundled to the client.
- Treat npm dependencies as attack surface: prefer few, maintained packages; keep a lockfile;
  audit in CI; avoid pulling a package for a one-liner.

### Testing

- Test what the user sees and does: query by role, label and text; interact via user events;
  assert on visible outcomes (Testing Library style).
- Do not assert on internal state, private methods, CSS class names or snapshots of whole trees.
- Mock at the network boundary (e.g. a request-mocking layer), not internal modules.
- Add automated a11y checks (axe-style) in component or E2E tests; they catch a subset, so still
  test keyboard flows manually or with E2E.

### Performance (measure first)

- Do not add memoization, virtualization or code splitting without a measured problem or a
  budget being exceeded. Each adds complexity and can make things slower.
- Common real wins: smaller bundles, lazy-loaded routes, optimized images, avoiding layout shift,
  avoiding work in render, stable keys in lists.

## Anti-patterns and overengineering guardrails

- Giant components (hundreds of lines mixing fetching, rules and markup).
- Duplicated state kept in sync with effects; server data copied into a global store.
- `div`/`span` with click handlers instead of buttons/links; `role` attributes sprinkled on top.
- Blanket memoization (`useMemo`/`useCallback`/`memo`, `OnPush` everywhere) without profiling.
- Wrapper components and "base" abstractions with a single consumer.
- Global stores for form or modal state.
- Tests coupled to implementation, breaking on every refactor.

## Output format

Report:

1. **Context detected** — framework, language, state/data libraries, design system, tests.
2. **UI states covered** — loading, empty, error, success, permissions.
3. **Changes** — components and where state lives, and why.
4. **Accessibility** — keyboard, focus, semantics, contrast checks done.
5. **Security** — sinks avoided, token handling, new dependencies (justified).
6. **Verification** — tests and a11y checks run, with results; what was not verified.
7. **Trade-offs and follow-ups.**

## References

- [accessibility-checklist.md](references/accessibility-checklist.md) — open when building or
  reviewing any interactive UI; WCAG 2.2 AA checklist with common widget patterns.
- [state-management.md](references/state-management.md) — open when deciding where state lives,
  choosing between local, URL, server-cache and global state, or fixing sync bugs.
- [frontend-performance.md](references/frontend-performance.md) — open when there is a measured
  performance problem, a budget, or a Core Web Vitals regression.
