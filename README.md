# Clean Code AI Toolkit

> The goal is not to make AI write more code.
> The goal is to make AI produce software that humans can understand, maintain, evolve, secure and
> trust — regardless of the technology stack.

A reusable, technology-agnostic set of **[Agent Skills](https://agentskills.io/specification)** that
help AI coding agents generate, modify, refactor and review code with sound engineering judgement —
plus a .NET 11 / C# 15 demo, a Mentimeter challenge and an evaluation method.

Created for the DevFest talk **"Clean Code y otros hacks en tiempos de AI with C#"**
(Spanish material in [docs/devfest](docs/devfest/README.md)).

---

## Philosophy

- Clean Code over Clever Code
- Simplicity over unnecessary abstraction
- Composition over inheritance — when appropriate
- Explicit over implicit
- Convention over unnecessary configuration
- Evidence over assumptions
- Maintainability over premature optimization
- Security and quality by design
- Context-aware engineering
- Human accountability over blind AI trust

Clean Code and SOLID are **not** dogma here. Every skill states *when not to apply* a principle, and
none of them introduces interfaces, factories, layers or dependencies without a technical reason.

## How it works

```mermaid
flowchart TD
    Dev([Developer]) -->|request| Agent[AI Agent]
    Agent -->|1. detect stack, versions, conventions| TD[technology-detection skill]
    TD -->|technology profile| Agent
    Agent -->|2. load only relevant skills| Skills["Skills<br/>core · backend/frontend · technology"]
    Skills -->|guidance + guardrails| Agent
    Agent -->|3. simplest change that meets the requirement| Code[Code change]
    Code --> QG{"Quality gates<br/>build · tests · linters · analyzers · scanners"}
    QG -->|fail: evidence| Agent
    QG -->|pass| Report[Report: results, unverified items, risks]
    Report --> Review([Human review])
    Review -->|changes requested| Agent
    Review -->|approved| Merge[(Merge)]
```

Skills give the agent judgement; quality gates give evidence; humans keep accountability.

## Quick start

```bash
git clone https://github.com/<your-user>/clean-code-ai-toolkit.git
cd clean-code-ai-toolkit

# Preview, then install core + backend + auto-detected technology skills into your project
scripts/install.sh --target ../my-project --bundle backend --tech auto --dry-run
scripts/install.sh --target ../my-project --bundle backend --tech auto --with-agents-md
```

```powershell
./scripts/install.ps1 -Target ..\my-project -Bundle backend -Tech auto -DryRun
./scripts/install.ps1 -Target ..\my-project -Bundle backend -Tech auto -WithAgentsMd
```

Then ask your agent something like *"Review the changes in this branch"* or *"Add a cancellation
endpoint to orders"* and it will pick up the relevant skills.

## Installation

| Need | Command |
|------|---------|
| All skills | `--bundle all` |
| Only general skills | `--bundle core` (default) |
| Backend | `--bundle backend` |
| Frontend | `--bundle frontend` |
| Full stack | `--bundle fullstack` |
| Technology specializations | `--tech modern-dotnet,react` or `--tech auto` |
| Individual skills | `--bundle none --skills code-review,secure-coding` |
| A specific agent | `--agent claude` · `copilot` · `codex` · `cursor` |
| Every project of your user | `--scope user` |
| Update | run the same command again (`~ updated` / `= unchanged`) |
| Uninstall | `--uninstall` (only removes what the toolkit installed) |
| Preview | `--dry-run` |

Idempotent, never overwrites user-owned folders, Windows/Linux/macOS. Full guide:
[docs/installation](docs/installation/README.md).

## Supported AI agents

All of them read the `SKILL.md` format natively; the installer only chooses the folder.

| Agent | Project folder | Details |
|-------|---------------|---------|
| Claude Code | `.claude/skills/` | [integrations/claude-code](integrations/claude-code/README.md) |
| GitHub Copilot (VS Code, CLI, cloud agent) | `.github/skills/` · `.claude/skills/` · `.agents/skills/` | [integrations/github-copilot](integrations/github-copilot/README.md) |
| OpenAI Codex | `.agents/skills/` | [integrations/codex](integrations/codex/README.md) |
| Cursor | `.agents/skills/` · `.cursor/skills/` | [integrations/cursor](integrations/cursor/README.md) |

Default `--agent all` writes to `.claude/skills/` and `.agents/skills/`, which covers all four.

## Available skills

| Category | Skill | Purpose |
|----------|-------|---------|
| Core | [`clean-code`](skills/core/clean-code/SKILL.md) | Naming, DRY (code vs knowledge), KISS, YAGNI, functions, smells, errors, comments |
| Core | [`solid-principles`](skills/core/solid-principles/SKILL.md) | SRP, OCP, LSP, ISP, DIP — when to apply, when not, overengineering risks |
| Core | [`code-review`](skills/core/code-review/SKILL.md) | Structured reviews with severity, evidence, confidence; AI-generated code |
| Core | [`refactoring`](skills/core/refactoring/SKILL.md) | Safe, incremental, behaviour-preserving refactoring |
| Core | [`testing`](skills/core/testing/SKILL.md) | Unit, integration, e2e, deterministic tests, meaningful assertions |
| Core | [`secure-coding`](skills/core/secure-coding/SKILL.md) | OWASP-based secure development, secrets, dependencies, AI-specific risks |
| Core | [`performance-engineering`](skills/core/performance-engineering/SKILL.md) | Measure first: profiling, benchmarking, queries, caching, concurrency |
| Core | [`technology-detection`](skills/core/technology-detection/SKILL.md) | Per-module stack/version/convention detection and skill selection |
| Domain | [`backend`](skills/domains/backend/SKILL.md) | APIs, domain modeling, transactions, idempotency, resilience, observability |
| Domain | [`frontend`](skills/domains/frontend/SKILL.md) | Composition, state, accessibility, UI states, forms, rendering performance |
| Technology | [`modern-dotnet`](skills/technologies/modern-dotnet/SKILL.md) | Version-aware modern .NET / C# (up to .NET 11 / C# 15) |
| Technology | [`typescript`](skills/technologies/typescript/SKILL.md) | Type safety and idiomatic TypeScript |
| Technology | [`react`](skills/technologies/react/SKILL.md) | Version-aware React |
| Technology | [`angular`](skills/technologies/angular/SKILL.md) | Version-aware Angular |
| Technology | [`vue`](skills/technologies/vue/SKILL.md) | Vue 3 (and Vue 2 maintenance) |
| Technology | [`nodejs`](skills/technologies/nodejs/SKILL.md) | Idiomatic Node.js services and tooling |
| Technology | [`python`](skills/technologies/python/SKILL.md) | Pythonic code, typing, tooling |
| Technology | [`java`](skills/technologies/java/SKILL.md) | Modern Java (LTS-aware) |
| Technology | [`go`](skills/technologies/go/SKILL.md) | Idiomatic Go |

## Supported technologies

General skills work with any stack. Specializations exist for .NET/C#, TypeScript/JavaScript,
React, Angular, Vue, Node.js, Python, Java and Go. Polyglot repositories and monorepos are detected
per module. New specializations are welcome — see [CONTRIBUTING.md](CONTRIBUTING.md).

## Usage examples

| You ask | What the skills add |
|---------|---------------------|
| "Add a second discount type" | A proportional change — no factory/strategy framework for two cases (`solid-principles`, `clean-code`) |
| "Review this PR" | Findings by severity with file:line, evidence, impact, confidence; defects separated from preferences (`code-review`) |
| "Make this endpoint faster" | Measure first, hypothesis, benchmark, report numbers with environment (`performance-engineering`) |
| "Refactor the checkout" | Baseline tests first, small verified steps, no functional changes mixed in (`refactoring`) |
| "Model payment outcomes" in a net11.0 project | C# 15 union + exhaustive switch; in net8.0, a compatible alternative with trade-offs (`modern-dotnet`) |

## Before/After examples (.NET 11 / C# 15)

[`examples/dotnet`](examples/dotnet/README.md) is an order & payment domain with **19
Before/After examples** — Meaningful Names, DRY, KISS, YAGNI, SOLID (×5), Small Functions,
Boy Scout Rule, Code Smells, Refactoring, Overengineering, Error Handling, **Union Types**, Pattern
Matching, Modern .NET Performance (BenchmarkDotNet) and AI-generated code review — each with tests
proving that behaviour is preserved, plus a minimal API.

```bash
cd examples/dotnet
dotnet test --solution CleanCode.slnx
```

## Clean Code Challenge

Mentimeter-ready quiz in [challenges/](challenges/README.md): Clean Code, SOLID, Overengineering,
Modern C#, Union Types, AI-generated code, Skills & Quality Gates. Questions and solutions live in
separate files so answers are never on screen by accident.

## Evaluations

[evaluations/](evaluations/README.md) defines a reproducible way to compare *no skills*, *core
skills*, *core + technology skills* and *skills + quality gates* on the same tasks — including
traps where applying a principle makes the design worse. **No results are claimed yet.**

## Architecture

Single source of truth in `skills/<category>/<skill>/`, flat copies per agent, hash-tagged for safe
updates. See [docs/architecture](docs/architecture/README.md) and the
[Skill Authoring Guide](docs/architecture/skill-authoring-guide.md).

```text
skills/            core · domains · technologies (source of truth)
scripts/           install.ps1 / install.sh · validate-skills.ps1 / validate-skills.sh
integrations/      per-agent notes + AGENTS.md snippet
examples/dotnet/   .NET 11 / C# 15 Before/After, tests, API, benchmarks
challenges/        questions/ and solutions/
evaluations/       rubric, tasks, fixtures, run templates
docs/              architecture, installation, best-practices, devfest (es)
.github/workflows/ quality gates for this repository
```

## Limitations

- Skills are **instructions, not guarantees**. Agents may ignore or misapply them; keep quality gates
  and human review.
- Agent discovery paths come from vendor docs (verified 2026-11-27) and change frequently.
- Loading inside each agent's UI was not automatically tested; the installer and file layout were.
- The `modern-dotnet` skill reflects documentation up to .NET 11 / C# 15; always verify against the
  project's actual SDK.
- Benchmark numbers, when present, are indicative for the recorded hardware only.
- No evaluation results are published yet.

## Contributing

Contributions are welcome — accuracy over volume. See [CONTRIBUTING.md](CONTRIBUTING.md),
[SECURITY.md](SECURITY.md) and [CHANGELOG.md](CHANGELOG.md). Agents working on this repository
should read [AGENTS.md](AGENTS.md).

## License

[MIT](LICENSE)
