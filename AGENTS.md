# AGENTS.md

Instructions for AI coding agents (Claude Code, GitHub Copilot, Codex, Cursor, …) working **on this
repository**. If you are looking for the snippet to add to *your* project, see
[integrations/agents-md-snippet.md](integrations/agents-md-snippet.md).

## Repository map

| Path | Content |
|------|---------|
| `skills/<category>/<skill>/` | Single source of truth for every Agent Skill (`core`, `domains`, `technologies`) |
| `scripts/` | `install.*` (installer), `validate-skills.*` (spec + convention checks) |
| `integrations/` | Per-agent notes; no duplicated skill content |
| `examples/dotnet/` | .NET 11 / C# 15 Before/After demo solution, tests, benchmarks |
| `challenges/` | Mentimeter quiz (questions and solutions kept in separate files) |
| `evaluations/` | Reproducible methodology to evaluate the skills |
| `docs/` | Architecture, installation, best practices, DevFest material (Spanish) |

## Expected workflow

1. Understand the request; ask when it is ambiguous.
2. Detect context: this repo is Markdown + PowerShell/Bash + a .NET 11 sample.
3. Read conventions: [docs/architecture/skill-authoring-guide.md](docs/architecture/skill-authoring-guide.md)
   for skills; `examples/dotnet/Directory.Build.props` and `.editorconfig` for C#.
4. Choose the simplest change that solves the request; stay in scope.
5. Verify before reporting:
   - Skills: `pwsh scripts/validate-skills.ps1` or `bash scripts/validate-skills.sh`.
   - Installer changes: test **both** `install.ps1` and `install.sh` (dry-run, install, re-install is
     "unchanged", uninstall); they must stay behaviourally identical, including the content hash.
   - .NET sample: `dotnet build examples/dotnet/CleanCode.slnx` and
     `dotnet test --solution examples/dotnet/CleanCode.slnx` (SDK pinned in `examples/dotnet/global.json`).
6. Report what you ran, results, what you could not verify, and risks.

## Rules

- Never invent APIs, language syntax, versions or benchmark numbers. C# 15 / .NET 11 claims must be
  checked against Microsoft Learn and the compiler.
- "Before" samples are intentionally flawed but must compile and keep the same tested behaviour as
  "After".
- Skills refer to each other by name, never by repository path (installed layouts are flat).
- Don't duplicate skill content per agent; adapt through the installer or `integrations/`.
- Do not add AI attribution trailers to commits in this repository.
