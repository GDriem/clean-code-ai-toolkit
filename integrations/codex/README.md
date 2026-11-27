# OpenAI Codex (CLI / IDE)

Docs: <https://developers.openai.com/codex/skills> · AGENTS.md: <https://developers.openai.com/codex/guides/agents-md>

| Scope | Folders |
|-------|---------|
| Project | `.agents/skills/` (current dir, parents, repo root) |
| User | `~/.agents/skills/` |

## Install

```bash
scripts/install.sh --target . --bundle backend --tech auto --agent codex   # -> .agents/skills
```

Restart Codex if a newly installed skill does not appear.

## Project instructions

`AGENTS.md` is Codex's native instructions file; `--with-agents-md` adds the toolkit block.
Codex reads `AGENTS.override.md` before `AGENTS.md` in each directory — if your project uses an
override file, copy the block there manually.

## How to verify

Ask Codex to list available skills, or mention a skill by name (e.g. "use the code-review skill").
