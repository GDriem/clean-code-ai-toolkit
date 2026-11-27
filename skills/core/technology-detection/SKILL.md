---
name: technology-detection
description: >-
  Identify a repository's technology context before changing code: languages, frameworks, runtime
  and SDK versions, package managers, architecture, conventions, linters/formatters, test strategy,
  CI and existing agent instructions — per module in monorepos and polyglot repositories. Produces a
  Technology Profile and selects which toolkit skills apply. Use at the start of any task in an
  unfamiliar codebase, before adding dependencies or choosing tools, when a repo mixes stacks, or
  when asked "what stack is this?". Keywords: detect stack, tech stack, project analysis, monorepo,
  csproj, package.json, pyproject, go.mod, pom.xml, gradle, Cargo.toml, lockfile, CI, AGENTS.md.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# Technology Detection

## Purpose

Ground every decision in the project's real context instead of assumptions. Find out what the
project actually uses — and which versions — so that generated code, tools and advice fit. Evidence
comes from files in the repository; state uncertainty when evidence is missing.

## When to use

- First contact with a repository, or a part of it you have not worked in.
- Before adding a dependency, choosing a test/lint/benchmark tool or proposing an architecture change.
- Monorepos and polyglot repositories, where each module may differ.
- When another skill says "detect the existing setup".

## When not to use

- The context is already known in this session and nothing relevant changed — reuse the profile.
- A trivial edit (typo, comment) where stack details do not affect the change.
- Do not scan the whole tree of a huge repository when the task is confined to one module; detect
  that module and its parents (root config, shared props, CI).

## Workflow

1. **Read existing agent and contributor instructions first**: `AGENTS.md`, `CLAUDE.md`,
   `.github/copilot-instructions.md`, `.cursor/rules/`, `CONTRIBUTING.md`, `README.md`,
   architecture docs/ADRs. They override toolkit defaults.
2. **Inventory manifests** (optionally with the helper scripts below). Locate every build/package
   manifest and group them by directory: each group is a candidate module.
3. **For each module, read the manifests** to extract language, framework, runtime/SDK versions and
   key dependencies (see the signal table and `references/detection-signals.md`).
4. **Identify package managers from lockfiles**, not assumptions (e.g. `pnpm-lock.yaml` means pnpm).
5. **Detect conventions and quality tools**: `.editorconfig`, linters, formatters, analyzers,
   type-checking strictness, commit hooks.
6. **Detect the testing strategy**: frameworks, test project/folder layout, integration/e2e setup,
   coverage configuration.
7. **Read CI definitions** to learn the real build, test and release commands and the versions CI
   uses — CI is often the most reliable source of truth.
8. **Infer architecture** from folder structure and project references (layers, modules, services,
   front end/back end split). Mark inferences as such.
9. **Write the Technology Profile** using `assets/technology-profile-template.md`, then select skills.

## Key signals

| Ecosystem | Manifests and config | Versions come from |
|---|---|---|
| .NET | `*.sln`, `*.slnx`, `*.csproj`/`*.fsproj`, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `NuGet.config` | `<TargetFramework(s)>`, `global.json` `sdk.version`, central package versions |
| JS / TS | `package.json`, `package-lock.json`, `pnpm-lock.yaml`, `yarn.lock`, `bun.lockb`/`bun.lock`, `tsconfig.json`, `angular.json`, `vite.config.*`, `next.config.*`, `nuxt.config.*`, `pnpm-workspace.yaml`, `nx.json`, `turbo.json` | `engines`, `packageManager`, dependency ranges, `.nvmrc`/`.node-version` |
| Python | `pyproject.toml`, `requirements*.txt`, `setup.py`/`setup.cfg`, `poetry.lock`, `uv.lock`, `Pipfile` | `requires-python`, `.python-version`, tool sections |
| Java / Kotlin | `pom.xml`, `build.gradle(.kts)`, `settings.gradle(.kts)`, `gradle.properties`, wrappers | `maven.compiler.release`/`java.version`, toolchain `languageVersion` |
| Go | `go.mod`, `go.work` | `go` and `toolchain` directives |
| Rust | `Cargo.toml`, `Cargo.lock`, `rust-toolchain.toml` | `edition`, `rust-version` |
| Quality | `.editorconfig`, `eslint.config.*`/`.eslintrc*`, `.prettierrc*`, `ruff.toml`/`[tool.ruff]`, `.golangci.yml`, `checkstyle.xml`, `.stylecop`/analyzers | Tool config files |
| CI | `.github/workflows/*.yml`, `azure-pipelines.yml`, `.gitlab-ci.yml`, `Jenkinsfile` | Setup steps (`setup-dotnet`, `setup-node`, images) |
| Containers / infra | `Dockerfile`, `compose.yaml`, `*.bicep`, `*.tf`, Helm charts | Base image tags, provider versions |

## Rules and heuristics

- **Evidence over assumptions.** Cite the file for every fact in the profile. If a version is not
  pinned anywhere, write "not pinned" — never guess "latest".
- **Never assume one stack.** Detect per module; a repository can hold a .NET API, an Angular SPA,
  Python scripts and Terraform at once.
- **Lockfile beats manifest** for the installed version; manifest ranges are only constraints.
- **CI and toolchain files beat local machine state.** The installed SDK on your machine may differ
  from `global.json`, `.nvmrc` or the CI image.
- **Prefer reading files to running tools.** Detection must be read-only: do not install, restore,
  build or upgrade anything to "find out".
- **Respect conflicting signals**: report them (e.g. `package-lock.json` and `yarn.lock` both
  present) instead of silently choosing one.
- **Generated and vendored folders are noise**: skip `node_modules`, `bin`, `obj`, `dist`, `build`,
  `vendor`, `.venv`, `target`, `.git`.
- *Don't* over-invest: stop once you know enough for the task at hand.

## Helper scripts (optional)

`scripts/detect-stack.ps1` (PowerShell 7+) and `scripts/detect-stack.sh` (POSIX shell with common
utilities) produce a quick, read-only Markdown inventory: manifest files grouped by directory,
detected ecosystems and key versions. They have no dependencies and do not modify anything.

```text
pwsh scripts/detect-stack.ps1 [-Path <dir>] [-MaxDepth 4]
bash scripts/detect-stack.sh [dir] [max-depth]
```

They are **optional helpers** with simple pattern matching. You can always inspect the files
directly, and you must confirm important facts by reading the manifests yourself.

## Skill selection

Map detected technologies to toolkit skills. Always apply core skills relevant to the task (e.g.
`testing`, `secure-coding`, `performance-engineering`); add these when the stack is present:

| Detected | Select |
|---|---|
| `*.csproj`, `*.sln(x)`, `global.json` | `modern-dotnet`, plus `backend` for services/APIs |
| `tsconfig.json` or TypeScript dependency | `typescript` |
| `react` / `next` dependency | `react`, `frontend` |
| `@angular/core` dependency or `angular.json` | `angular`, `frontend`, `typescript` |
| `vue` / `nuxt` dependency | `vue`, `frontend` |
| Node server framework (express, fastify, nestjs, hono...) or `engines.node` on a service | `nodejs`, `backend` |
| `pyproject.toml`, `requirements*.txt` | `python` (+ `backend` for web/API frameworks) |
| `pom.xml`, `build.gradle(.kts)` | `java` (+ `backend` for Spring/Quarkus/Micronaut services) |
| `go.mod` | `go` (+ `backend` for services) |

Only select skills that are installed; if a matching skill is missing, say so and continue with
core skills and the project's own conventions.

## Anti-patterns

- Assuming .NET (or Node, or Python) because of the repository name or the first file seen.
- Reporting the newest framework version instead of the one the project targets.
- Recommending tools that duplicate ones already configured (a second linter, a second test runner).
- Running `install`, `restore` or upgrade commands during detection.
- Producing a profile with no file references.

## Output format

Fill `assets/technology-profile-template.md`. Keep it short; one row per module. Include the skill
selection table and an "Open questions / uncertainties" section. When reporting inline, summarize:

```text
Modules: 2 (src/Api: .NET net8.0 SDK 8.0.x; web/: Angular 18, pnpm, TS strict)
Tests:   xUnit + Testcontainers (api), Vitest + Playwright (web)
CI:      GitHub Actions (build, test, lint)
Skills:  modern-dotnet, backend, angular, typescript, frontend, testing
Unknown: no Node version pinned (.nvmrc missing)
```

## References

- `references/detection-signals.md` — open when a manifest or config file is unfamiliar, or to
  interpret framework-specific signals (meta-frameworks, monorepo tools, test and lint configs).
- `assets/technology-profile-template.md` — the output template.
