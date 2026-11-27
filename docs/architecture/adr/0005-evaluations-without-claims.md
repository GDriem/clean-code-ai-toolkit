# ADR-0005: Evaluations without claimed results

- Status: Accepted
- Date: 2026-11-27

## Context

It is tempting to claim "skills improve code quality by X%". Without controlled, repeated runs such
claims are marketing, not engineering.

## Decision

Ship a reproducible methodology (`evaluations/`): fixed tasks including negative and
over-application traps, a 0–3 rubric, four conditions (no skills, core, core + technology,
skills + quality gates) and run templates. The repository contains **no** result data until real
runs are recorded with model, agent version and toolkit commit.

## Consequences

- The talk presents the method and invites the community to run it.
- Results, when added, must include raw data so others can re-score them.
