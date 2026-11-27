# Technology Profile — <repository or module name>

> Generated: <date> · Scope: <whole repository | path> · Evidence: every fact cites a file.

## Summary

<2–4 sentences: what the system is, main stacks, repository shape (single project, monorepo,
polyglot).>

## Modules

| Path | Language(s) | Framework / type | Runtime / SDK version | Package manager | Evidence |
|---|---|---|---|---|---|
| `src/Api` | C# | ASP.NET Core Web API | net8.0 (SDK from `global.json`) | NuGet (central versions) | `src/Api/Api.csproj`, `global.json` |
| `web/` | TypeScript | Angular SPA | Node not pinned | pnpm | `web/package.json`, `pnpm-lock.yaml` |

## Architecture (inferred)

- Style: <layered | clean/hexagonal | modular monolith | microservices | serverless | unknown>
- Notable boundaries: <projects/packages and their references>
- Data stores and external services: <from config, compose files, IaC>

## Conventions and quality tools

| Concern | Tool / setting | Evidence |
|---|---|---|
| Formatting | <.editorconfig, prettier, ruff format, gofmt...> | |
| Linting / analyzers | <eslint, ruff, golangci-lint, Roslyn analyzers, checkstyle...> | |
| Type checking | <TS strict, mypy/pyright, nullable reference types...> | |
| Commit / PR hooks | <husky, pre-commit, lefthook...> | |

## Testing strategy

| Module | Unit | Integration / e2e | Coverage / other | Evidence |
|---|---|---|---|---|
| | | | | |

## Build, CI and delivery

- CI system and key jobs: <...>
- Build / test commands used by CI: <...>
- Versions pinned in CI: <...>
- Containers / IaC: <...>

## Existing agent instructions

- <AGENTS.md / CLAUDE.md / copilot-instructions / .cursor/rules: key rules that take precedence>

## Compatibility constraints

- <minimum runtime versions, supported browsers, OS targets, multi-targeting, public API stability>

## Skill selection

| Module / concern | Skills | Reason |
|---|---|---|
| | | |

## Open questions / uncertainties

- <conflicting signals, unpinned versions, inferences that need confirmation>
