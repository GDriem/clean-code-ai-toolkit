# ADR-0001: Single source of truth with flat install

- Status: Accepted
- Date: 2026-11-27

## Context

Agents (Claude Code, Copilot, Codex, Cursor) discover skills as `<skills dir>/<skill-name>/SKILL.md`
— a flat list, one level deep. The Agent Skills spec requires `name` to equal the folder name.
We also want the source repository organised by category for humans.

## Decision

Keep skills in `skills/<category>/<skill-name>/` in this repository. Installers copy each selected
skill to a flat `<agent dir>/<skill-name>/`. Skill names are globally unique (validated in CI).
Skills reference each other by name and only link to files inside their own folder.

## Consequences

- No duplicated skill content per agent; adapters are only path choices.
- Copies (not symlinks) work on Windows without developer mode and survive `git clone` of the target.
- Updates require re-running the installer (idempotent, hash-based).
- A skill can't link to another skill's references; shared material must be summarised or duplicated
  deliberately.
