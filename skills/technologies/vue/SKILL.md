---
name: vue
description: >-
  Idiomatic Vue guidance: Composition API with <script setup> in Vue 3, Options API in Vue 2
  projects, reactivity rules (ref/reactive/computed/watch), composables, props/emits typing,
  defineModel, Pinia, Nuxt awareness, and quality gates (vue-tsc, eslint-plugin-vue, Vitest, Vue
  Test Utils). Use when editing .vue single-file components or a project depending on vue or nuxt.
  Complements the frontend, typescript and testing skills.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# Vue

## Purpose

Help the agent write Vue code that fits the project's Vue major version and API style. In Vue 3
that usually means single-file components with `<script setup>`, composables for reusable logic and
Pinia for shared state; in Vue 2 it means the Options API (or the backported Composition API, if the
project uses it). General UI concerns live in `frontend`, typing in `typescript`.

## When to use / When not to use

Use when `package.json` depends on `vue`, `nuxt`, `@vue/*`, `pinia`, `vuex`, or `.vue` files exist.

Do not use for non-Vue frontends. For Nuxt, the Vue rules apply, but Nuxt conventions (auto-imports,
file-based routing, `useFetch`/`useAsyncData`, server routes) take precedence — verify them in the
Nuxt docs for the installed version.

## Workflow

1. Read the installed `vue` version (lockfile). Vue 2 vs 3 changes nearly everything.
2. Detect API style in existing components: `<script setup>`, `defineComponent` + `setup()`, or
   Options API. Follow the dominant style; do not convert files you are not asked to change.
3. Detect tooling: Vite vs Vue CLI/webpack, Pinia vs Vuex, TypeScript (`lang="ts"`), test runner.
4. Make the change, then run `vue-tsc`, lint and tests.

## Version-sensitive guidance

Confirm the version; when unsure, verify on vuejs.org and the release blog.

- **Vue 2** (reached end of life on 31 Dec 2023): Options API; reactivity cannot detect added
  properties or index assignment (`Vue.set`); Vuex for state. Vue 2.7 backports the Composition
  API and `<script setup>` — use them only if the project has adopted them. Flag the EOL status
  in reports when relevant to security; do not migrate unasked.
- **Vue 3.0+**: Composition API, `Teleport`, multiple root nodes, `emits` option, Proxy-based
  reactivity (no `Vue.set`).
- **3.2+**: `<script setup>` stable — the recommended style for SFCs with the Composition API.
- **3.3+**: imported/complex types in `defineProps`, generic components (`<script setup generic="T">`),
  `defineSlots`, `defineOptions`.
- **3.4+**: `defineModel()` for two-way binding props.
- **3.5+**: reactive props destructure (destructured props stay reactive), `useTemplateRef`, `useId`.
- **Newer releases**: check release notes before using features such as Vapor mode; treat anything
  marked experimental as opt-in only.

## Idioms and conventions

- **`<script setup lang="ts">`** for new Vue 3 components (when the project uses TS). Options API is
  still supported and valid in Vue 3 — keep it in codebases that use it consistently.
- **Reactivity**: prefer `ref()` (works for any value, explicit `.value`); use `reactive()` for
  objects you never reassign or destructure. Don't destructure a `reactive` object (loses
  reactivity) — use `toRefs` or keep the object.
- **`computed` for derived state**, never a `watch` that writes another ref. Computed getters must be
  side-effect free.
- **`watch`/`watchEffect`** only for side effects (fetching on param change, persisting, DOM/3rd-party
  sync). Clean up with `onWatcherCleanup` (3.5+) or the `onCleanup` argument.
- **Props down, events up.** Typed `defineProps<{…}>()` and `defineEmits<{…}>()`; never mutate a
  prop — emit an update or use `defineModel`.
- **Composables** (`useX`, in `composables/`) extract reusable stateful logic; they return refs, not
  reactive objects, so callers can destructure. A function that uses no reactivity is a plain util.
- **Shared state**: Pinia (official recommendation for Vue 3). Setup stores mirror composables.
  Not everything is global — local component state stays local; `provide`/`inject` for subtree
  scoping.
- **Templates**: `v-for` with a stable `:key`; never `v-if` and `v-for` on the same element; keep
  expressions simple and move logic to computed properties.
- **Naming**: multi-word `PascalCase` component names (avoid clashes with HTML elements), `useX`
  composables, kebab-case events in templates.
- **`v-html`** only with sanitised content (see `secure-coding`).

## Quality gates

- Type check: `vue-tsc --noEmit` (plain `tsc` does not understand `.vue` files).
- Lint: ESLint with `eslint-plugin-vue` (use the recommended ruleset for the major version) and
  `typescript-eslint`; Prettier/Biome for formatting as configured.
- Tests: Vitest + Vue Test Utils (or Testing Library for Vue); Playwright/Cypress for E2E; Nuxt has
  its own test utilities.
- Dependencies: `npm audit` or the project's package-manager equivalent.

## Anti-patterns (including typical AI-generated code)

- Mixing Options API and `<script setup>` styles randomly, or generating Vue 3 syntax in a Vue 2 app
  (and vice versa: `Vue.set`, filters, `$listeners` in Vue 3).
- Destructuring `reactive()` or props (before 3.5) and losing reactivity.
- `watch` + assignment to emulate `computed`; deep watchers on large objects without need.
- Mutating props or Pinia state from outside actions when the project enforces actions.
- A Pinia store for every component; or the opposite, prop drilling five levels deep.
- Event bus (`mitt`, `$on`) for parent/child communication that props/emits handle.
- Class-based components (`vue-class-component`) or service/repository class layers transplanted from
  Angular/C# into a Composition API codebase.
- `v-for` keyed by index for mutable lists; missing `:key`.

## Principle mapping

| Principle | Idiomatic Vue expression | When not to push it |
|---|---|---|
| SRP | Small SFCs; composables own one concern | A cohesive 150-line SFC is fine. |
| OCP | Slots (including scoped slots) and props for extension | Two variants can be a prop. |
| ISP | Narrow, typed props; components emit only what parents need | — |
| DIP | `provide`/`inject` with typed `InjectionKey`; composables take dependencies as arguments | No DI container. |
| DRY | Composables and shared components after repeated need | Don't abstract templates that only look alike. |
| Separation of concerns | Colocated SFC (template/script/style) per component | Do not split by file type. |

## Output format

Report: Vue version and API style detected, state/tooling found, files changed, and results of
`vue-tsc`, lint and tests.
