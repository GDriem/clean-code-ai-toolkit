# Quality Gates

Skills are **instructions** to an agent. They are not guarantees. Quality gates are the automated,
verifiable checks that catch what instructions miss — for humans and AI alike.

> Rule of thumb: if a rule matters, encode it in a tool that fails the build; use skills for the
> judgement that tools can't express (naming, scope, proportionality, trade-offs).

## Gates by stack

Adopt what fits the project. Never impose another ecosystem's tooling.

| Gate | .NET | TypeScript / JS | Python | Java | Go |
|------|------|-----------------|--------|------|----|
| Formatter | `dotnet format` | Prettier / Biome | Ruff format / Black | Spotless / google-java-format | `gofmt` |
| Linter / analyzers | Roslyn analyzers (`AnalysisLevel`) | ESLint / Biome | Ruff | Checkstyle, PMD, Error Prone | `go vet`, golangci-lint |
| Type checking | compiler + nullable reference types | `tsc --noEmit` (strict) | mypy / pyright | compiler | compiler |
| Unit / integration tests | xUnit, NUnit, MSTest; Testcontainers | Vitest / Jest; Playwright | pytest | JUnit 5; Testcontainers | `go test` |
| Dependency vulnerabilities | `dotnet list package --vulnerable` | `npm audit` / `pnpm audit` | `pip-audit` | OWASP Dependency-Check | `govulncheck` |
| Security scanning (SAST) | CodeQL, Security Code Scan | CodeQL, Semgrep | CodeQL, Bandit, Semgrep | CodeQL, SpotBugs | CodeQL, gosec |
| Secrets | Gitleaks / GitHub secret scanning | same | same | same | same |
| Benchmarks (when a perf claim exists) | BenchmarkDotNet | Tinybench / Vitest bench | pytest-benchmark | JMH | `go test -bench` |

## .NET configuration used in this repository

See [`examples/dotnet`](../../examples/dotnet):

- **`global.json`** pins the SDK (`rollForward: latestFeature`) and opts into Microsoft.Testing.Platform.
- **`Directory.Build.props`** — shared settings: `Nullable`, `ImplicitUsings`,
  `AnalysisLevel=latest-recommended`, `EnforceCodeStyleInBuild`, `TreatWarningsAsErrors`.
- **Proportional warnings-as-errors**: the intentionally flawed `CleanCode.Before` project opts out;
  everything else fails on warnings. In a legacy codebase, start with *new* warnings as errors
  (`WarningsAsErrors` for specific IDs) instead of flipping the switch on thousands of warnings.
- **`Directory.Packages.props`** — Central Package Management: one place to review versions.
- **`.editorconfig`** — style and analyzer severities; each disabled rule has a reason comment.
- **CI** — [`.github/workflows/dotnet.yml`](../../.github/workflows/dotnet.yml): restore → build
  (Release) → `dotnet format --verify-no-changes` → tests → vulnerable package check.

## Toolkit's own gates

- [`.github/workflows/skills.yml`](../../.github/workflows/skills.yml): skill validation
  (spec + conventions) and installer smoke tests on Ubuntu, macOS and Windows.

## Gates for AI-generated changes

AI changes deserve the same gates as human changes, plus a few habits:

1. **Run everything locally before proposing** — the agent should report the commands and results.
2. **Report what was not verified** — "I could not run integration tests (no Docker)" is valuable.
3. **Diff size alarm** — a request that should touch 2 files but touches 20 needs a human look.
4. **New dependency review** — verify the package exists, is maintained and is the one intended
   (watch for hallucinated or typosquatted names).
5. **Human review is mandatory** — gates reduce risk; accountability stays with people.
