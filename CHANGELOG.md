# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses
[Semantic Versioning](https://semver.org/).

## [0.1.0] - 2026-11-27

### Added

- 19 Agent Skills following the [Agent Skills specification](https://agentskills.io/specification):
  - Core: `clean-code`, `solid-principles`, `code-review`, `refactoring`, `testing`, `secure-coding`,
    `performance-engineering`, `technology-detection`.
  - Domains: `backend`, `frontend`.
  - Technologies: `modern-dotnet`, `typescript`, `react`, `angular`, `vue`, `nodejs`, `python`,
    `java`, `go`.
- Cross-platform installer (`scripts/install.ps1`, `scripts/install.sh`): bundles, technology
  auto-detection, per-agent targets (Claude Code, GitHub Copilot, Codex, Cursor), project/user scope,
  dry-run, idempotent update, safe uninstall, optional `AGENTS.md` block.
- Skill validator (`scripts/validate-skills.*`).
- .NET 11 / C# 15 demo solution with 19 Before/After examples, tests, minimal API and
  BenchmarkDotNet performance lab.
- Mentimeter-ready Clean Code Challenge (questions and solutions separated).
- Evaluation methodology, rubric and tasks (no results claimed).
- DevFest documentation in Spanish.
- GitHub Actions quality gates.
