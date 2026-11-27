# Skill Authoring Guide

This guide is the contract every skill in this repository follows. It is derived from the
[Agent Skills specification](https://agentskills.io/specification) plus a few project conventions.

## 1. Layout

```text
skills/<category>/<skill-name>/
├── SKILL.md            # required — metadata + core instructions (< 500 lines, ideally < 250)
├── references/         # optional — deep material loaded only when needed
│   └── <topic>.md
├── scripts/            # optional — executable helpers (provide .ps1 AND .sh when OS-specific)
└── assets/             # optional — templates, checklists, schemas
```

- `<category>` is one of `core`, `domains`, `technologies`. Categories exist **only in this source repository**.
  Installers copy each skill into a flat `skills/<skill-name>/` folder, which is what agents expect.
- `<skill-name>` must equal the `name` field: lowercase `a-z`, `0-9`, single hyphens, 1–64 chars,
  no leading/trailing hyphen, no `--`.
- Skill names are globally unique across categories.

## 2. Frontmatter

```yaml
---
name: clean-code
description: >-
  What the skill does AND when to use it, with trigger keywords (max 1024 chars).
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core            # core | domains | technologies
  version: "1.0.0"
---
```

Rules:

- Only spec fields: `name`, `description`, `license`, `compatibility`, `metadata`, `allowed-tools`.
- `metadata` values are strings.
- Use `compatibility` only when the skill really has environment requirements.
- Do not use `allowed-tools` (experimental, inconsistent across agents).

## 3. Body structure (recommended)

1. **Purpose** — one paragraph.
2. **When to use / When not to use** — explicit triggers and anti-triggers.
3. **Workflow** — numbered, actionable steps.
4. **Rules / Heuristics** — short, testable statements. Each rule that can be over-applied names its
   counter-rule ("Do X — but not when Y").
5. **Anti-patterns / Overengineering guardrails**.
6. **Output format** — what the agent should report.
7. **References** — relative Markdown links to `references/*.md`, one level deep, with a sentence on
   *when* to open each file.

## 4. Writing style

- English, imperative mood, concrete. Prefer "Rename `d` to `elapsedDays` when…" over "use good names".
- Technology-agnostic in `core` and `domains`. Code snippets in core skills use pseudo-code or show
  two or more languages; idiomatic details belong in `technologies/*`.
- Never invent APIs, versions or benchmark numbers. When a fact depends on a version, tell the agent
  to verify against the project's actual version and official docs.
- Refer to other skills **by name** (e.g. "see the `refactoring` skill"), never by repository path,
  because installed layouts are flat and may contain only a subset.
- Every principle must include *when not to apply it*. The toolkit's value is judgement, not dogma.
- Keep `SKILL.md` lean (target ≤ 5,000 tokens). Move catalogs, long examples and checklists to
  `references/`.

## 5. Shared agent workflow

Every skill assumes the global workflow described in [AGENTS.md](../../AGENTS.md):
understand → detect context → read conventions → select skills → analyze impact → simplest solution →
implement → review → security/performance → verify → report.
Skills must complement project instructions, never override them.

## 6. Validation

Run `scripts/validate-skills.ps1` (Windows/PowerShell) or `scripts/validate-skills.sh` (Linux/macOS).
CI runs the same checks on every push.
