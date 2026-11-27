# Integrations

All agents below support the open [Agent Skills](https://agentskills.io/specification) `SKILL.md`
format natively, so the toolkit ships **one** copy of each skill and the installer only decides
**where** to copy it. No per-agent rewrites of skill content exist in this repository.

| Agent | Project skills folder | User skills folder | Reads `AGENTS.md` | Notes |
|-------|----------------------|--------------------|-------------------|-------|
| [Claude Code](claude-code/README.md) | `.claude/skills/` | `~/.claude/skills/` | Yes, by default only when no `CLAUDE.md` exists | Import with `@AGENTS.md` from `CLAUDE.md` |
| [GitHub Copilot](github-copilot/README.md) | `.github/skills/`, `.claude/skills/`, `.agents/skills/` | `~/.copilot/skills/`, `~/.agents/skills/` | Yes | VS Code agent mode, Copilot CLI, cloud agent |
| [OpenAI Codex](codex/README.md) | `.agents/skills/` | `~/.agents/skills/` | Yes (native) | Restart Codex if a new skill doesn't appear |
| [Cursor](cursor/README.md) | `.agents/skills/`, `.cursor/skills/` (compat: `.claude/skills/`) | `~/.agents/skills/`, `~/.cursor/skills/` | Yes | Rules live in `.cursor/rules/*.mdc` |

`~` is `%USERPROFILE%` on Windows and `$HOME` on Linux/macOS.

## Default target: `--agent all`

`all` installs into **two** folders that together cover the four agents without redundant copies:

- `.claude/skills/` → Claude Code (also read by Copilot and Cursor)
- `.agents/skills/` → Codex (also read by Copilot and Cursor)

Use `--agent copilot` (`.github/skills/`) or `--agent cursor` (`.cursor/skills/`) if your team
prefers the agent-specific folders.

## Project instructions

The installer can add a delimited block to your project's `AGENTS.md`
(`--with-agents-md`, content in [agents-md-snippet.md](agents-md-snippet.md)). It never edits
`CLAUDE.md`, `.github/copilot-instructions.md` or `.cursor/rules/`; see each agent page for the
one-line manual step if you use those files.

## Verification status

Paths were taken from each vendor's official documentation on 2026-11-27 (links on each page).
The installer was tested on Windows (PowerShell 7 and Git Bash). Loading inside each agent UI must be
confirmed by the user — see "How to verify" on each page. Agents change quickly: if a path changes,
please open an issue.
