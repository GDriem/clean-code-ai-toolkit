# Claude Code

Docs: <https://code.claude.com/docs/en/skills> · <https://code.claude.com/docs/en/memory>

| Scope | Folder |
|-------|--------|
| Project | `.claude/skills/<skill>/SKILL.md` (discovered from the working directory up to the repo root) |
| User | `~/.claude/skills/<skill>/SKILL.md` |

## Install

```bash
scripts/install.sh --target /path/to/project --bundle fullstack --tech auto --agent claude
scripts/install.sh --scope user --bundle core --agent claude          # all your projects
```

```powershell
./scripts/install.ps1 -Target C:\src\my-api -Bundle backend -Tech auto -Agent claude
```

## Project instructions

Claude Code reads `CLAUDE.md`. It also reads `AGENTS.md`, but by default only when the project has no
`CLAUDE.md`. If you have both, add this line to `CLAUDE.md` so the toolkit workflow block is loaded:

```markdown
@AGENTS.md
```

## How to verify

Run `/skills` (or ask "what skills are available?") inside Claude Code in the project. The toolkit
skills (`clean-code`, `code-review`, …) should be listed. Ask for a code review and check that the
report follows the `code-review` severity format.
