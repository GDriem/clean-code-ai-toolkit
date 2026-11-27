---
name: nodejs
description: >-
  Idiomatic Node.js guidance: ESM vs CommonJS, async/await and error handling, streams,
  AbortController, configuration, graceful shutdown, built-in APIs (node:test, fetch, --env-file,
  --watch, permission model, type stripping) by LTS version, and quality gates (ESLint, Prettier/
  Biome, node:test/Vitest/Jest, npm audit). Use for server-side JavaScript/TypeScript, CLIs and
  scripts — package.json with an engines field, Express, Fastify, NestJS, Hono, Koa. Complements the
  backend, typescript, secure-coding and testing skills.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# Node.js

## Purpose

Help the agent write Node.js code that uses the platform's own primitives (promises, streams,
`AbortSignal`, built-in modules) before adding dependencies, handles errors and shutdown correctly,
and stays within the features of the project's Node version. Architecture of services and APIs is
covered by `backend`; types by `typescript`.

## When to use / When not to use

Use when `package.json` exists without (only) a browser framework, or with server frameworks
(`express`, `fastify`, `@nestjs/*`, `hono`, `koa`), CLIs (`bin` field), `.nvmrc`/`.node-version`,
`engines.node`, or files importing `node:*` modules.

Do not use for browser-only code. For Bun/Deno, most guidance applies but verify runtime-specific
APIs in their docs.

## Workflow

1. Determine the Node version: `.nvmrc`, `.node-version`, `engines.node`, `volta`, Dockerfile base
   image, CI matrix. Use the lowest version the project supports.
2. Determine the module system: `"type": "module"` in `package.json`, `.mjs`/`.cjs`, `tsconfig`
   `module` setting. Do not convert between ESM and CJS as a side effect.
3. Identify framework and its conventions (NestJS has DI and decorators; Express/Fastify do not —
   do not import NestJS-style architecture into them).
4. Prefer built-in modules over new dependencies; justify every new package (maintenance, size,
   security).
5. Run lint, type check (if TS) and tests.

## Version-sensitive guidance

Check the project's version and verify on nodejs.org (docs and release schedule) before relying on
a feature; even-numbered releases become LTS, and LTS dates change — do not assume which lines are
still supported.

| Feature | Notes |
|---|---|
| Global `fetch`, `AbortController`, `structuredClone` | Available unflagged since 18. |
| `node:test` + `node:assert` | Test runner stable since 20; mocking, coverage and watch options grew in later versions. |
| `--watch` | Added in 18.x; stable in later lines. Can replace `nodemon` for simple cases. |
| `--env-file=.env` | 20.6+. Can replace `dotenv` — never commit `.env` files with secrets. |
| Permission model (`--permission`, `--allow-fs-read`…) | Experimental in 20 (as `--experimental-permission`), later stabilised — verify the flag name for the version. |
| `require()` of ESM | Backported to 20.x/22.x lines; verify exact minor before relying on it. |
| Type stripping (run `.ts` directly) | Experimental flag in 22.x, enabled by default in later releases; erasable syntax only, no type checking. |
| `node:sqlite`, `WebSocket` client, `glob` in `fs` | Newer additions; check stability index in docs. |

Use the docs' "Stability" index: do not ship production code on Experimental (1.x) APIs without
the team's agreement.

## Idioms and conventions

- **async/await everywhere**; no callback-style APIs in new code — use `node:fs/promises`,
  `node:timers/promises`, `util.promisify` for legacy callbacks.
- **Every promise is awaited or deliberately handled.** Floating promises lose errors. Run
  independent work concurrently with `Promise.all`/`Promise.allSettled`, bounded with a limiter for
  large fan-outs.
- **Errors**: throw `Error` subclasses (or errors with a `code` and `cause`: `new Error(msg, { cause })`).
  Handle errors at the boundary (HTTP error middleware, CLI `main`), not with `try/catch` around
  every line. Never swallow errors silently.
- **Process-level handlers** (`unhandledRejection`, `uncaughtException`) log and exit; they are not
  a recovery mechanism.
- **Cancellation and timeouts**: accept and propagate `AbortSignal` (`AbortSignal.timeout(ms)`) for
  I/O; every outbound HTTP call has a timeout.
- **Streams** for large data: `stream/promises` `pipeline()` handles backpressure and errors; don't
  read multi-GB files with `readFile`.
- **Don't block the event loop**: no sync I/O (`readFileSync`) on request paths, no CPU-heavy work
  in handlers — use `worker_threads` or a queue (measure first, see `performance-engineering`).
- **Configuration**: read `process.env` once at startup into a validated, typed config object; fail
  fast on missing values. Don't scatter `process.env.X` through the code.
- **Graceful shutdown**: on `SIGTERM`/`SIGINT` stop accepting requests, drain, close pools, exit.
- **Modules**: one responsibility per module; export functions. Classes are fine for stateful
  resources (clients, pools), not as namespaces for static methods. Use the `node:` prefix for
  built-ins.
- **Dependency injection**: pass dependencies as function parameters or factory arguments
  (`createApp({ db, logger })`). Don't add a DI container unless the framework provides one (NestJS)
  or the project already uses one.
- **Logging**: structured JSON logger (pino or the project's choice), no `console.log` in services;
  never log secrets or full request bodies with PII.
- **Lockfile** committed; use `npm ci` (or equivalent) in CI.

## Quality gates

- Lint: ESLint (with `typescript-eslint`, and promise/`n` plugins if configured) or Biome.
- Format: Prettier or Biome.
- Types: `tsc --noEmit` for TS projects; `checkJs` for JSDoc-typed JS.
- Tests: the project's runner (`node --test`, Vitest, Jest); Supertest or framework injection
  (`fastify.inject`) for HTTP. Integration tests against real dependencies via containers when
  available.
- Security: `npm audit` (or `pnpm audit`/`yarn npm audit`), Dependabot/Renovate, review new
  dependencies' install scripts; consider `npm audit signatures`.

## Anti-patterns (including typical AI-generated code)

- `async` functions in `Array.forEach`, missing `await`, `.then()` chains mixed with `await`.
- `new Promise` wrapping something that already returns a promise.
- Java/C#-style layering: `IUserRepository` interface + `UserRepositoryImpl` + container for a
  three-route Express app.
- Catch-log-rethrow at every layer; returning `null` on errors instead of throwing or a typed result.
- `JSON.parse` of external input without validation (use the project's schema library).
- Building SQL/shell commands with string concatenation (`child_process.exec` with user input).
- Adding `axios`, `dotenv`, `nodemon`, `uuid`, `lodash` for things the runtime now covers
  (`fetch`, `--env-file`, `--watch`, `crypto.randomUUID()`, native array methods) — if the
  project's Node version supports them.
- Using APIs newer than the project's minimum Node version.
- Global mutable singletons for request state; use `AsyncLocalStorage` for request context.

## Principle mapping

| Principle | Idiomatic Node expression | When not to push it |
|---|---|---|
| SRP | Small modules: routes, handlers, domain functions, data access | Tiny scripts can be one file. |
| OCP | Middleware/plugins (Express, Fastify hooks) | Don't build a plugin system for one use. |
| DIP | Factory functions receiving dependencies; framework DI in NestJS | No containers in plain Node apps. |
| ISP | Pass the narrow object a function needs, not the whole `app` | — |
| DRY | Shared utilities and middleware | Copying 3 lines beats a cross-package abstraction. |
| Fail fast | Validate config and input at the edge | Don't validate twice inside trusted code. |

## Output format

Report: Node version and module system detected, built-ins chosen over dependencies (or why a
dependency was added), files changed, and results of lint, type check, tests and audit.
