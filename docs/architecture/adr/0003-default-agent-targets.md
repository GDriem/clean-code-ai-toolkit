# ADR-0003: Default agent targets `.claude/skills` and `.agents/skills`

- Status: Accepted
- Date: 2026-11-27

## Context

Official docs (checked 2026-11-27): Claude Code reads `.claude/skills`; Codex reads `.agents/skills`;
GitHub Copilot reads `.github/skills`, `.claude/skills` and `.agents/skills`; Cursor reads
`.agents/skills`, `.cursor/skills` and (compat) `.claude/skills`.

## Decision

`--agent all` (default) installs into `.claude/skills` and `.agents/skills`, which together cover all
four agents. Agent-specific folders (`.github/skills`, `.cursor/skills`) are available explicitly.

## Consequences

- Two copies instead of four. Copilot and Cursor may see each skill twice (same name, same content);
  if that is a problem, target a single agent explicitly.
- Paths are a moving target; integration pages document sources and the date they were verified.
