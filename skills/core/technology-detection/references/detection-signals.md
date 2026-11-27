# Detection Signals

A catalog of files and what they reveal. Always confirm by reading the file; names alone can mislead
(e.g. an old `requirements.txt` left beside a `pyproject.toml`).

## .NET

| File | Reveals |
|---|---|
| `*.sln`, `*.slnx` | Solution membership; `.slnx` is the newer XML solution format |
| `*.csproj`, `*.fsproj`, `*.vbproj` | `Sdk` attribute (`Microsoft.NET.Sdk.Web` = ASP.NET Core, `.Worker`, `.Razor`, `.BlazorWebAssembly`), `TargetFramework(s)`, `Nullable`, `LangVersion`, package and project references |
| `global.json` | SDK version and `rollForward` policy; test runner settings in newer SDKs |
| `Directory.Build.props` / `.targets` | Shared properties for all projects below (TFM, analyzers, warnings as errors) |
| `Directory.Packages.props` | Central package management — versions live here, not in `.csproj` |
| `NuGet.config` | Private feeds, package source mapping |
| `.config/dotnet-tools.json` | Local tools (e.g. EF Core CLI, formatters) |
| Test projects | References to `xunit`, `NUnit`, `MSTest`, `Testcontainers`, `Microsoft.AspNetCore.Mvc.Testing` |

## JavaScript / TypeScript

| File | Reveals |
|---|---|
| `package.json` | `dependencies`, `devDependencies`, `scripts` (real build/test/lint commands), `engines`, `packageManager`, `workspaces`, `type: module` |
| `package-lock.json` / `pnpm-lock.yaml` / `yarn.lock` / `bun.lockb`, `bun.lock` | npm / pnpm / Yarn / Bun |
| `.nvmrc`, `.node-version`, `volta` field | Node version |
| `tsconfig*.json` | `strict`, `target`, `module`, path aliases, project references |
| `angular.json`, `nx.json`, `turbo.json`, `pnpm-workspace.yaml`, `lerna.json` | Angular workspace, monorepo tooling |
| `vite.config.*`, `next.config.*`, `nuxt.config.*`, `svelte.config.*`, `astro.config.*`, `remix.config.*` | Build tool / meta-framework |
| `vitest.config.*`, `jest.config.*`, `playwright.config.*`, `cypress.config.*` | Test tools |
| `eslint.config.*`, `.eslintrc*`, `.prettierrc*`, `biome.json` | Lint/format |

## Python

| File | Reveals |
|---|---|
| `pyproject.toml` | `[project]` deps and `requires-python`; `[tool.poetry]`, `[tool.uv]`, `[tool.hatch]`, `[tool.ruff]`, `[tool.mypy]`, `[tool.pytest.ini_options]` |
| `requirements*.txt`, `constraints.txt` | pip-style dependencies (possibly pinned) |
| `poetry.lock`, `uv.lock`, `Pipfile.lock`, `pdm.lock` | Package manager |
| `.python-version`, `runtime.txt` | Interpreter version |
| `pytest.ini`, `tox.ini`, `noxfile.py`, `conftest.py` | Test setup |
| Framework deps | `django`, `fastapi`, `flask`, `starlette`, `pydantic`, `sqlalchemy`, `celery` |

## Java / Kotlin

| File | Reveals |
|---|---|
| `pom.xml` | `maven.compiler.release`/`source`, `java.version`, parent (e.g. `spring-boot-starter-parent`), modules |
| `build.gradle`, `build.gradle.kts`, `settings.gradle(.kts)` | Plugins (Spring Boot, Kotlin), `java.toolchain.languageVersion`, included modules |
| `gradle/libs.versions.toml` | Version catalog |
| `mvnw`, `gradlew` + wrapper properties | Build tool version |
| `checkstyle.xml`, `spotbugs`, `pmd`, `spotless`, `detekt`, `ktlint` | Quality tools |

## Go

| File | Reveals |
|---|---|
| `go.mod` | Module path, `go` version, `toolchain`, dependencies (e.g. `gin`, `echo`, `chi`, `grpc`) |
| `go.work` | Multi-module workspace |
| `.golangci.yml` | Linters |
| `cmd/`, `internal/`, `pkg/` | Conventional layout (binaries, private and public packages) |

## Rust

| File | Reveals |
|---|---|
| `Cargo.toml` | `edition`, `rust-version`, workspace members, dependencies (`tokio`, `axum`, `actix-web`) |
| `rust-toolchain.toml` | Pinned toolchain |
| `clippy.toml`, `rustfmt.toml` | Lint/format |

## Cross-cutting

| File | Reveals |
|---|---|
| `.editorconfig` | Indentation, line endings, and for .NET, analyzer severities and naming rules |
| `.github/workflows/*.yml` | CI jobs, versions (`setup-dotnet`, `setup-node`, `setup-python`, `setup-java`, `setup-go`), matrix targets |
| `azure-pipelines.yml`, `.gitlab-ci.yml`, `Jenkinsfile`, `bitbucket-pipelines.yml` | Other CI systems |
| `Dockerfile`, `compose.yaml`/`docker-compose.yml` | Runtime images and versions, dependent services (DBs, brokers) |
| `*.tf`, `*.bicep`, `Chart.yaml`, `k8s/` | Infrastructure as code, deployment targets |
| `.pre-commit-config.yaml`, `.husky/`, `lefthook.yml` | Commit hooks |
| `renovate.json`, `.github/dependabot.yml` | Dependency update policy |
| `AGENTS.md`, `CLAUDE.md`, `.github/copilot-instructions.md`, `.cursor/rules/`, `.windsurfrules` | Existing agent instructions — read and follow |
| `docs/adr/`, `docs/architecture/` | Architecture decisions |

## Monorepo heuristics

- Workspaces (`workspaces`, `pnpm-workspace.yaml`, `go.work`, Cargo `[workspace]`, Gradle
  `include`, Maven `<modules>`, `.sln`) list the modules authoritatively — prefer them over
  directory scanning.
- Root-level config (`.editorconfig`, `Directory.Build.props`, root `tsconfig.base.json`) applies to
  children unless overridden.
- A module without its own test config usually inherits the root one; verify before assuming none.
