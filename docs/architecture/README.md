# Architecture

## Goals

1. **One source of truth** for every skill, regardless of the AI agent.
2. **Progressive disclosure**: agents load ~100 tokens of metadata per skill at startup, the
   `SKILL.md` body only when relevant, and `references/` only when needed.
3. **Composable**: general skills work alone; domain and technology skills add depth.
4. **Non-invasive**: installing never changes the target project's build, runtime or dependencies.
5. **Verifiable**: skills are validated in CI; claims in the .NET sample are compiled and tested.

## Components

```mermaid
flowchart LR
    subgraph Repo["clean-code-ai-toolkit (source)"]
        S1["skills/core/*"]
        S2["skills/domains/*"]
        S3["skills/technologies/*"]
        V["scripts/validate-skills.*"]
        I["scripts/install.*"]
    end
    subgraph Project["Your project"]
        C[".claude/skills/"]
        A[".agents/skills/"]
        G[".github/skills/"]
        U[".cursor/skills/"]
        M["AGENTS.md (optional block)"]
    end
    S1 & S2 & S3 --> V
    S1 & S2 & S3 --> I
    I -->|flat copy + marker| C & A & G & U
    I -->|delimited block| M
```

## Skill layers

| Layer | Skills | Depends on |
|-------|--------|-----------|
| Core | `clean-code`, `solid-principles`, `code-review`, `refactoring`, `testing`, `secure-coding`, `performance-engineering`, `technology-detection` | nothing |
| Domains | `backend`, `frontend` | core (by name, optional) |
| Technologies | `modern-dotnet`, `typescript`, `react`, `angular`, `vue`, `nodejs`, `python`, `java`, `go` | core/domains (by name, optional) |

Skills reference each other **by name**. If a referenced skill is not installed, the agent simply
continues with the general guidance; no skill fails because another is missing.

## Runtime flow (agent with skills installed)

```mermaid
sequenceDiagram
    actor Dev as Developer
    participant Agent as AI Agent
    participant TD as technology-detection
    participant Skills as Relevant skills
    participant QG as Quality gates
    actor Rev as Human reviewer
    Dev->>Agent: Request (feature, fix, review)
    Agent->>TD: Detect stack, versions, conventions (per module)
    TD-->>Agent: Technology profile + skill selection
    Agent->>Skills: Load only the relevant SKILL.md (+ references on demand)
    Agent->>Agent: Simplest solution that meets the requirement
    Agent->>QG: Build, tests, linters, analyzers, scanners
    QG-->>Agent: Evidence (pass/fail)
    Agent-->>Dev: Change + verification report + risks + what was NOT verified
    Dev->>Rev: Pull request
    Rev-->>Dev: Human accountability: approve / request changes
```

## Decisions

Architecture Decision Records live in [adr/](adr/):

- [ADR-0001 Single source of truth with flat install](adr/0001-single-source-flat-install.md)
- [ADR-0002 Installer in PowerShell and Bash, no runtime dependencies](adr/0002-dual-shell-installer.md)
- [ADR-0003 Default agent targets `.claude/skills` and `.agents/skills`](adr/0003-default-agent-targets.md)
- [ADR-0004 .NET 11 / C# 15 for the demo, never required by skills](adr/0004-dotnet-11-demo.md)
- [ADR-0005 Evaluations without claimed results](adr/0005-evaluations-without-claims.md)

See also the [Skill Authoring Guide](skill-authoring-guide.md).
