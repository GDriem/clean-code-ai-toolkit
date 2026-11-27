# Installation

The toolkit is installed by **copying skill folders** into the locations your AI agent scans.
Nothing is added to your build, runtime or dependencies.

## Requirements

| OS | Script | Requirement |
|----|--------|-------------|
| Windows | `scripts/install.ps1` | Windows PowerShell 5.1 or PowerShell 7+ |
| Linux / macOS | `scripts/install.sh` | Bash 3.2+ (macOS default works), coreutils, `sha256sum` or `shasum` |
| Windows (alt.) | `scripts/install.sh` | Git Bash or WSL |

Both scripts are behaviourally identical and use the same content hash, so you can switch between them.

## Get the toolkit

```bash
git clone https://github.com/<your-user>/clean-code-ai-toolkit.git
cd clean-code-ai-toolkit
```

## Choose what to install

| Option | Values | Default |
|--------|--------|---------|
| Bundle (`-Bundle` / `--bundle`) | `core`, `backend` (core + backend), `frontend` (core + frontend), `fullstack` (core + both domains), `all`, `none` | `core` |
| Technologies (`-Tech` / `--tech`) | `modern-dotnet` (alias `dotnet`), `typescript`, `react`, `angular`, `vue`, `nodejs`, `python`, `java`, `go`, or `auto` | none |
| Individual skills (`-Skills` / `--skills`) | any skill name, comma separated | none |
| Agents (`-Agent` / `--agent`) | `all`, `claude`, `copilot`, `codex`, `cursor`, `agents` | `all` |
| Scope (`-Scope` / `--scope`) | `project` (into `--target`), `user` (into your home directory) | `project` |

`--tech auto` inspects the target project (up to 4–5 levels, ignoring `node_modules`, `bin`, `obj`, …)
and adds the matching technology skills — per module, so a monorepo with a .NET API and a React app
gets both `modern-dotnet` and `react`.

Run `--list` to see every available skill.

### Where files go

| Agent | Project scope | User scope |
|-------|---------------|------------|
| `all` (default) | `.claude/skills/` + `.agents/skills/` | `~/.claude/skills/` + `~/.agents/skills/` |
| `claude` | `.claude/skills/` | `~/.claude/skills/` |
| `copilot` | `.github/skills/` | `~/.copilot/skills/` |
| `codex` / `agents` | `.agents/skills/` | `~/.agents/skills/` |
| `cursor` | `.cursor/skills/` | `~/.cursor/skills/` |

See [integrations/](../../integrations/README.md) for the official documentation behind each path.

## Common recipes

```bash
# Preview a full-stack install with auto-detected technologies
scripts/install.sh --target ../shop --bundle fullstack --tech auto --dry-run

# Backend API in .NET, for Claude Code and Copilot only, plus the AGENTS.md workflow block
scripts/install.sh --target ../orders-api --bundle backend --tech modern-dotnet --agent claude,copilot --with-agents-md

# Only two skills, for every project of the current user
scripts/install.sh --scope user --bundle none --skills code-review,secure-coding
```

```powershell
./scripts/install.ps1 -Target ..\shop -Bundle fullstack -Tech auto -DryRun
./scripts/install.ps1 -Target ..\orders-api -Bundle backend -Tech modern-dotnet -Agent claude,copilot -WithAgentsMd
./scripts/install.ps1 -Scope user -Bundle none -Skills code-review,secure-coding
```

## Output

```text
+ clean-code installed
~ backend updated
= testing unchanged
! refactoring exists and was not installed by the toolkit; skipped (use --force to replace)
- react removed
Summary: 1 installed, 1 updated, 1 unchanged, 1 skipped, 1 removed
```

## Safety guarantees

- **Idempotent**: re-running with the same options reports `unchanged` and writes nothing.
- **Never overwrites your files**: each installed skill contains a `.clean-code-ai-toolkit` marker
  (version + content hash). A folder without the marker is yours and is skipped. `--force` replaces
  it after moving the original to `<agent dir>/../.clean-code-ai-toolkit-backups/`.
- **Updates**: pull the repository and run the same command again; changed skills show `~ updated`.
  Local edits to an installed skill are detected (hash mismatch) and overwritten by an update —
  to customise a skill, copy it under a different name.
- **Dry-run**: `--dry-run` / `-DryRun` prints every change and writes nothing.
- **Uninstall**: `--uninstall` removes only marker-tagged folders (all known agent folders unless
  `--agent` is given; only the selected skills if `--bundle`, `--tech` or `--skills` is given) and,
  with `--with-agents-md`, the delimited block from `AGENTS.md`.

## AGENTS.md block

`--with-agents-md` adds the content of
[integrations/agents-md-snippet.md](../../integrations/agents-md-snippet.md) between
`<!-- clean-code-ai-toolkit:start -->` and `<!-- clean-code-ai-toolkit:end -->`. Existing content is
preserved; re-running refreshes only the block. `CLAUDE.md`, `.github/copilot-instructions.md` and
`.cursor/rules/` are never modified.

## Troubleshooting

| Symptom | Fix |
|---------|-----|
| PowerShell blocks the script | `pwsh -ExecutionPolicy Bypass -File scripts/install.ps1 …` (current process only) |
| `Permission denied` on Linux/macOS | `bash scripts/install.sh …` or `chmod +x scripts/*.sh` |
| Agent doesn't list the skills | Restart the agent session; check the folder for your agent in [integrations/](../../integrations/README.md) |
| Claude Code ignores `AGENTS.md` | Your project has `CLAUDE.md`; add `@AGENTS.md` to it |
