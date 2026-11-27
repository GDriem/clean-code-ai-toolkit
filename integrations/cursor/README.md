# Cursor

Docs: <https://cursor.com/docs/context/skills> · Rules: <https://cursor.com/docs/context/rules>

| Scope | Folders |
|-------|---------|
| Project | `.agents/skills/`, `.cursor/skills/` (compatibility: `.claude/skills/`, `.codex/skills/`) |
| User | `~/.agents/skills/`, `~/.cursor/skills/` (only `~/.cursor/skills/` syncs to Cloud Agents) |

## Install

```bash
scripts/install.sh --target . --bundle frontend --tech auto --agent cursor   # -> .cursor/skills
```

## Project instructions

Cursor reads `AGENTS.md` (root and nested). Project rules live in `.cursor/rules/*.mdc`; the
installer does not create rules. If your team standardizes on rules, create
`.cursor/rules/clean-code-ai-toolkit.mdc` with the content of
[../agents-md-snippet.md](../agents-md-snippet.md) and `alwaysApply: true` in its frontmatter.

## How to verify

Cursor Settings → Rules & Skills (or type `/` in the agent chat) and check the toolkit skills appear.
