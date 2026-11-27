---
name: typescript
description: >-
  Idiomatic TypeScript guidance: strict typing, type-level design, module conventions, tsconfig
  settings, quality gates (tsc, ESLint, Prettier/Biome, Vitest/Jest) and version-aware features
  (satisfies, using, erasable syntax, Node type stripping). Use when editing .ts/.tsx/.mts/.cts files
  or a project with tsconfig.json or a typescript dependency. Complements clean-code, testing and
  framework skills such as react, angular, vue and nodejs.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# TypeScript

## Purpose

Help the agent write TypeScript that a TypeScript team would recognise as idiomatic: types that
model the domain precisely, structural typing instead of nominal ceremony, plain functions and
modules where they suffice, and a compiler configuration that catches bugs instead of hiding them.
General design rules live in `clean-code` and `solid-principles`; this skill only adds what is
specific to TypeScript.

## When to use / When not to use

Use when any of these are present: `tsconfig*.json`, `.ts`/`.tsx`/`.mts`/`.cts` files, a
`typescript` dependency in `package.json`, `@types/*` packages, `ts-node`/`tsx`/`deno.json`.

Do not use for plain JavaScript projects without type checking (JSDoc + `checkJs` is a valid
middle ground — follow the project's choice; do not migrate to `.ts` unasked). Framework concerns
belong to `react`, `angular`, `vue` or `nodejs`; load them alongside this skill.

## Workflow

1. Read the installed TypeScript version (`node_modules/typescript/package.json`, lockfile, or
   `npx tsc -v`) — not only the range in `package.json`.
2. Read `tsconfig.json` (and any `extends`): `strict`, `module`/`moduleResolution`, `target`,
   `noUncheckedIndexedAccess`, `verbatimModuleSyntax`, `isolatedModules`, path aliases.
3. Note the runtime/bundler (Node, Vite, esbuild, swc, Bun, Deno): it decides which syntax is safe
   (e.g. erasable-only syntax when types are stripped rather than compiled).
4. Match existing conventions (type vs interface, enums vs unions, export style) before your
   preference.
5. Run the project's type check, lint and tests before reporting.

## Version-sensitive guidance

Check the project's version before using a feature; when unsure, verify in the official TypeScript
release notes.

| Feature | Available from | Note |
|---|---|---|
| `satisfies` operator | 4.9 | Validate a value against a type without widening it. |
| `const` type parameters, `verbatimModuleSyntax`, standard decorators | 5.0 | Legacy `experimentalDecorators` still common in Angular/NestJS — do not mix. |
| `using` / `await using` (explicit resource management) | 5.2 | Also needs runtime support or downlevel helpers; check `target`/`lib`. |
| Inferred type predicates from `filter` etc. | 5.5 | Remove now-redundant `x is T` annotations only when touching that code. |
| `--erasableSyntaxOnly` | 5.8 | Forbids enums, namespaces, parameter properties — needed when Node strips types. |
| Native (Go-based) compiler, TS 7 | Verify | Check official announcements before relying on its flags or behaviour. |

Node can run `.ts` files by stripping types (added experimentally in 22.x, unflagged in later
releases); verify the exact behaviour for the project's Node version in the `nodejs` skill and
Node docs. Stripping does not type-check — `tsc --noEmit` is still the gate.

## Idioms and conventions

- **Strict by default.** `strict: true` in new projects. In legacy projects, do not flip it
  globally in an unrelated change; tighten per-file or propose it separately.
- **Model with unions, not class hierarchies.** Discriminated unions with a `kind`/`type` tag plus
  exhaustive `switch` (`const _: never = x` in `default`) replace most inheritance. Use classes when
  you need encapsulated mutable state or a framework requires them (Angular, NestJS).
- **Structural typing.** Accept the narrowest shape a function needs (`Pick<User, "id" | "email">`
  or an inline type) instead of declaring an interface per class. Do not create `IFoo` interfaces
  for a single implementation — no `I` prefix; the TypeScript community does not use it.
- **`type` vs `interface`.** Either is fine; follow the codebase. `interface` for extendable object
  contracts and declaration merging; `type` for unions, mapped and conditional types.
- **Unions over enums** (`type Status = "active" | "closed"` or an `as const` object). Use `enum`
  only if the project already does and does not need erasable syntax.
- **`unknown` over `any`** at boundaries; narrow with type guards or a schema validator (Zod,
  Valibot, ArkType — use whichever the project has). Types vanish at runtime: validate external
  input (HTTP, env, JSON files) once at the edge, then trust the types inside.
- **Avoid assertion casts** (`as Foo`, `!`). Each one is an unchecked claim; prefer narrowing.
  Acceptable for test fixtures and well-documented library gaps.
- **Errors.** `catch (e)` gives `unknown` under strict settings; narrow with `instanceof Error`.
  For expected domain failures, a returned union (`{ ok: true, value } | { ok: false, error }`)
  is idiomatic — but do not wrap every function in a Result type when throwing is the codebase norm.
- **Modules.** Named exports by default; avoid barrel files (`index.ts` re-exporting everything) in
  apps — they slow builds and create cycles. Use `import type` for type-only imports.
- **Naming.** `camelCase` values/functions, `PascalCase` types/classes/components,
  `UPPER_SNAKE_CASE` only for true constants. Generic names: `T` for one parameter, descriptive
  (`TItem`, `TKey`) when several.
- **Generics earn their keep.** Add a type parameter only if it relates two or more positions
  (input→output). A generic used once is just `unknown` with extra steps.

## Quality gates

Use the project's configured scripts first (`npm run typecheck|lint|test`). Typical tools:

- Type check: `tsc --noEmit` (or `vue-tsc`, `ng build`, framework equivalents).
- Lint: ESLint with `typescript-eslint` (type-aware rules such as `no-floating-promises` catch real
  bugs), or Biome/oxlint if the project uses them.
- Format: Prettier or Biome — never hand-format against the configured tool.
- Test: Vitest, Jest, or `node:test`.
- Dependencies: `npm audit` / `pnpm audit` / `yarn npm audit`, plus Dependabot/Renovate if set up.

## Anti-patterns (including typical AI-generated code)

- `any` (explicit or implicit) to silence errors; `// @ts-ignore` instead of `// @ts-expect-error`
  with a reason.
- `as unknown as T` double casts; non-null `!` sprinkled to satisfy the compiler.
- Interfaces + abstract base classes + factories for code that has one implementation (Java/C#
  transplant). A function and a type alias are enough.
- Redundant annotations on everything (`const x: number = 5`); let inference work, annotate public
  function signatures and exported APIs.
- Re-declaring types that already exist (copying a library's or the API's types by hand); derive
  them with `typeof`, `ReturnType`, `z.infer`, generated OpenAPI types.
- Over-clever type-level programming (deep conditional/recursive types) in application code; keep it
  for libraries where it pays off, and test types with `expectTypeOf`/`tsd` if you write it.
- Unhandled promises (missing `await`, `forEach(async …)`); use `for…of` or `Promise.all`.
- Inventing tsconfig options or utility types that do not exist — check the docs.

## Principle mapping

| Principle | Idiomatic TypeScript expression | When not to push it |
|---|---|---|
| SRP | Small modules exporting focused functions/types | Do not split a 40-line cohesive module into five files. |
| OCP | Discriminated unions + exhaustive `switch`, or a lookup record keyed by tag | A plain `if` is fine for two stable cases. |
| LSP | Structural compatibility; avoid narrowing parameter types in overrides | — |
| ISP | Narrow parameter types (`Pick`, inline shapes) | Do not fragment cohesive domain types. |
| DIP | Pass functions/objects as parameters; module-level defaults | No DI container unless the framework provides one (Angular, NestJS). |
| DRY | Derive types (`typeof`, mapped types, `z.infer`) from one source of truth | Two similar types with different reasons to change are not duplication. |
| Make illegal states unrepresentable | Unions instead of optional-field bags | Do not encode every business rule in types. |

## Output format

Report: TypeScript version and key tsconfig flags found, changes made, any new type assertions or
suppressions (with justification), and the results of type check, lint and tests.
