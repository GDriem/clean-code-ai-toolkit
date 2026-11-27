---
name: angular
description: >-
  Idiomatic Angular guidance: standalone components, signals, inject(), built-in control flow
  (@if/@for/@switch/@defer), OnPush and zoneless change detection, RxJS interop, typed reactive
  forms, and quality gates (ng build, angular-eslint, Vitest/Jasmine/Karma, Playwright). Version-
  aware for Angular 14 through current releases. Use when a project has angular.json or depends on
  @angular/core. Complements the frontend, typescript and testing skills.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# Angular

## Purpose

Help the agent write Angular code that matches the project's Angular version and the current
Angular style guide: standalone components, signals for state, `inject()` for dependencies, and
templates that use the framework's control flow. Angular is opinionated and ships DI, routing,
forms and HTTP — use them rather than importing parallel solutions. General UI concerns live in
`frontend`, typing in `typescript`.

## When to use / When not to use

Use when `angular.json`/`project.json` (Nx) exists, `package.json` depends on `@angular/core`, or
files follow `*.component.ts` / `*.service.ts` patterns with `@Component` decorators.

Do not use for AngularJS (1.x, `angular` package, `$scope`) — that is a different framework; treat
it as legacy JavaScript and plan migration separately.

## Workflow

1. Read the installed `@angular/core` version (lockfile or `ng version`). Many idioms below depend
   on it.
2. Inspect `main.ts` / `app.config.ts`: `bootstrapApplication` (standalone) vs `AppModule`
   (NgModule), `provideZonelessChangeDetection` vs zone.js in `polyfills`, router/HTTP providers.
3. Note the state approach (signals, RxJS services, NgRx/SignalStore) and test runner
   (Vitest, Jasmine+Karma, Jest) and follow it.
4. Prefer `ng generate` schematics so files match workspace conventions.
5. When modernising, use the official migrations (`ng update`, `ng generate @angular/core:…`
   schematics for standalone, control flow, signal inputs, `inject`) in a separate change.

## Version-sensitive guidance

Confirm the version; when unsure, verify on angular.dev (release notes and the "Roadmap"/update
guide). Approximate milestones:

| Capability | Status by version |
|---|---|
| Standalone components | Stable in 15; default for new projects in 17; `standalone: true` implied from 19. |
| `inject()` function | Usable in constructors/field initialisers since 14. |
| Signals (`signal`, `computed`, `effect`) | Introduced 16; `signal`/`computed` stable in 17. |
| Signal inputs/outputs/queries (`input()`, `output()`, `model()`, `viewChild()`) | Arrived across 17.x; stabilised in later majors — verify. |
| Built-in control flow `@if`/`@for`/`@switch`, `@defer` | Introduced 17; replaces `*ngIf`/`*ngFor`. `@for` requires `track`. |
| `linkedSignal`, `resource`/`httpResource` | Newer APIs (19+); some experimental — check status before use. |
| Zoneless change detection | Experimental 18 → stable and later default for new apps; verify for the installed version. |
| Signal-based forms, Vitest as default runner | Recent majors; check whether stable or experimental. |

Rule: in a project on an older version, use the older idiom consistently (`@Input()`, `*ngIf`,
NgModules) rather than mixing; propose an upgrade separately.

## Idioms and conventions

- **Standalone components**, each importing exactly what its template uses. No new NgModules in a
  standalone app; keep them only where the project still uses them.
- **Signals for synchronous UI state**; `computed` for derived state. Use `effect` sparingly — for
  syncing to non-signal APIs (localStorage, logging, third-party widgets), not for propagating state
  between signals (use `computed`/`linkedSignal`).
- **RxJS for event streams and async orchestration** (HTTP, debounced search, websockets). Bridge
  with `toSignal`/`toObservable`. Do not convert every Observable to a signal or vice versa.
- **Subscriptions** are owned: prefer `async` pipe or `toSignal`; otherwise `takeUntilDestroyed()`.
  No manual `subscribe` without teardown.
- **Change detection**: `ChangeDetectionStrategy.OnPush` for components in zone-based apps; with
  signals and zoneless, avoid patterns that rely on zone.js to notice mutations.
- **DI**: `inject()` over constructor injection in new code if the project has adopted it;
  `providedIn: 'root'` for app-wide singletons; component-level providers for scoped state. Use
  `InjectionToken` for config values. An abstract class as a token is fine when you genuinely swap
  implementations (tests usually do not need it — `TestBed` overrides concrete classes).
- **Smart vs presentational**: route-level components fetch and coordinate; leaf components take
  inputs and emit outputs. Do not create a service for logic used by one component and holding no
  state — a plain function in a `.ts` file is fine.
- **Forms**: typed reactive forms (`FormGroup<{…}>`, `nonNullable`) for anything non-trivial;
  template-driven forms only for very simple cases or where the project uses them.
- **HTTP**: `provideHttpClient()` with functional interceptors; keep HTTP calls in services, map DTOs
  to view models at that boundary.
- **Routing**: lazy-load routes with `loadComponent`/`loadChildren`; functional guards/resolvers.
- **Naming and files**: follow the project's style guide version (newer guides drop some
  `.component` suffixes — match what the workspace generates). `kebab-case` file names, selector
  prefix from `angular.json`.

## Quality gates

- Build/type check: `ng build` (strict templates via `strictTemplates` in `angularCompilerOptions`).
- Lint: `ng lint` with `angular-eslint`.
- Tests: `ng test` with the configured runner (Vitest, Jasmine/Karma, or Jest); prefer component
  harnesses and Testing Library over poking private fields. E2E with Playwright or Cypress.
- Format: Prettier as configured. Dependencies: `npm audit` and `ng update` advisories.

## Anti-patterns (including typical AI-generated code)

- Mixing `*ngIf` and `@if`, `@Input()` and `input()` arbitrarily in the same codebase.
- `@for` without a meaningful `track` expression (tracking by `$index` for reorderable lists).
- Nested `subscribe` calls instead of `switchMap`/`concatMap`; subscriptions never torn down.
- `effect()` that writes other signals to keep them "in sync".
- Calling methods in templates that do heavy work on every change detection; use `computed` or
  pure pipes.
- One giant `SharedModule`/`CoreModule`; services that are thin pass-throughs to `HttpClient`
  wrapped in another generic `BaseService<T>` hierarchy.
- Interfaces for every service with a single implementation (C#/Java transplant).
- `any` in templates via `$any()` or untyped forms; disabling `strictTemplates`.
- Bypassing sanitisation (`bypassSecurityTrust*`) without a reviewed reason (see `secure-coding`).
- Generating NgModule-based code in a standalone project, or APIs newer than the installed version.

## Principle mapping

| Principle | Idiomatic Angular expression | When not to push it |
|---|---|---|
| SRP | Components render; services hold shared state and I/O | Not every component needs a service. |
| OCP | Content projection (`ng-content`), directives, DI tokens with multi providers | Avoid plugin architectures for two variants. |
| LSP | Abstract-class tokens honoured by every provided implementation | — |
| ISP | Small, focused services and inputs | Don't split a cohesive feature store. |
| DIP | Framework DI with `inject()`/`InjectionToken` | Don't add interfaces just to have a token. |
| DRY | Shared standalone components, pipes, directives | Similar templates in different features may diverge — wait for the third repeat. |

## Output format

Report: Angular version, standalone/NgModule and zone/zoneless setup found, idioms chosen to match
that version, files changed, and results of `ng build`, lint and tests.
