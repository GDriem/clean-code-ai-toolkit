# GitHub Copilot

Docs:
<https://code.visualstudio.com/docs/copilot/customization/agent-skills> ·
<https://docs.github.com/en/copilot/concepts/agents/about-agent-skills>

| Scope | Folders |
|-------|---------|
| Project | `.github/skills/`, `.claude/skills/`, `.agents/skills/` |
| User | `~/.copilot/skills/`, `~/.agents/skills/` (`COPILOT_HOME` overrides `~/.copilot`) |

Works in VS Code agent mode, the Copilot CLI and the Copilot cloud agent.

## Install

```bash
scripts/install.sh --target . --bundle fullstack --tech auto --agent copilot   # -> .github/skills
scripts/install.sh --target . --bundle fullstack                             # default 'all' also works
```

## Project instructions

Copilot reads `AGENTS.md` and `.github/copilot-instructions.md`. Using `--with-agents-md` is enough.
If you prefer the Copilot-specific file, copy the content of
[../agents-md-snippet.md](../agents-md-snippet.md) into `.github/copilot-instructions.md` manually —
the installer does not edit it.

## How to verify

VS Code: open the Chat view → Agent mode → *Configure Skills* / Agent Customizations and check the
skills are listed. Copilot CLI: `/skills list`.
