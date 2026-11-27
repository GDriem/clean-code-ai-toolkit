# ADR-0004: .NET 11 / C# 15 for the demo, never required by skills

- Status: Accepted
- Date: 2026-11-27

## Context

The DevFest talk uses C#. .NET 11 (STS) is GA and C# 15 adds union types and closed hierarchies,
which are central to the "explicit business outcomes" message. .NET 8 and 9 reached end of support
on 2026-11-10.

## Decision

The demo in `examples/dotnet` targets `net11.0` (SDK pinned via `global.json`, roll-forward
`latestFeature`). The `modern-dotnet` skill detects the project's TFM and language version and
never upgrades it; it offers compatible alternatives (e.g. abstract record hierarchies) for older
targets. Core skills contain no .NET dependency.

## Consequences

- Attendees need the .NET 11 SDK to run the demo.
- "Before" code compiles with relaxed warnings; "After", API, tests and benchmarks build with
  warnings as errors and `AnalysisLevel=latest-recommended`.
