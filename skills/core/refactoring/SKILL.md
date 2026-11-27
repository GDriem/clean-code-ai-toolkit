---
name: refactoring
description: >-
  Restructure existing code safely and incrementally without changing observable behavior:
  understand behavior and contracts, establish a green baseline, add characterization tests when
  tests are missing, apply small verified steps from a refactoring catalog (Extract Function, Rename,
  Introduce Parameter Object, Replace Conditional with Polymorphism, Split Phase, Replace Primitive
  with Value Object, Remove Dead Code, and more), and report what was preserved. Includes legacy-code
  strategies (seams, characterization tests, strangler). Use when asked to refactor, clean up,
  restructure, simplify, untangle or modernize code, reduce technical debt, or prepare code for a
  change.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# Refactoring

## Purpose

Improve the internal structure of code **without changing its observable behavior**, in small steps
that are each verified, so that the codebase is easier to understand and change. Refactoring is a
means, not a goal: do it when it makes a concrete change easier, reduces a real risk, or was
explicitly requested — and keep it proportional.

## When to use

- The user asks to refactor, clean up, simplify or restructure code.
- A feature or fix is hard to implement because of the current structure ("make the change easy,
  then make the easy change").
- Code review identified smells worth addressing (see the `code-review` and `clean-code` skills).
- Legacy code must be brought under test before changing it.

## When not to use

- The task is a functional change (new feature, bug fix). Do the functional change; refactor only
  what is needed to enable it, as separate steps — and do not mix the two without authorization.
- Code that is stable, rarely read and not scheduled for change: the risk may outweigh the benefit.
- Big-bang rewrites. If the user asks for one, propose an incremental alternative and explain risks.
- When no verification is possible (no tests, cannot build, cannot run) and characterization tests
  cannot be added — report the risk and ask before proceeding.

## Workflow

### Before

1. **Understand the current behavior.** Read the code, its callers and its tests. Write down the
   observable behavior: inputs, outputs, side effects, error cases, performance characteristics
   that callers rely on.
2. **Identify contracts and dependencies.** Public APIs, serialized formats, database schemas,
   reflection/DI registrations, configuration keys, external consumers. These are not refactoring
   targets without authorization — changing them changes behavior for someone.
3. **Inventory existing tests.** Which behaviors are covered? Which are not?
4. **Establish a baseline.** Build and run the tests (and linters/type checks) **before** changing
   anything. Record the result. If the baseline is red, stop and report: you cannot prove behavior
   preservation from a red baseline.
5. **Assess risk.** Concurrency, I/O, money, security, data migrations, hot paths, missing tests.
6. **Choose a proportional goal.** State the target in one sentence ("Separate parsing from pricing
   in `OrderImporter`") and the smallest set of refactorings that reaches it.
7. **Add characterization tests if coverage is missing** for the behavior you will touch. They pin
   down *what the code does today* (even if it looks wrong) — see
   [references/legacy-code-strategies.md](references/legacy-code-strategies.md).

### During

8. **One refactoring at a time.** Apply a single catalog step (rename, extract, move…).
9. **Verify after each step.** Build and run the relevant tests. Green → continue. Red → revert the
   step (do not debug forward through several changes).
10. **Prefer automated, tool-supported refactorings** (IDE rename/extract) where available; they
    are safer than manual edits.
11. **Keep refactoring separate from functional change.** If you discover a bug, **do not fix it
    silently**: record it, keep current behavior (the characterization test documents it), and
    report it. Fix only if the user authorizes, as a separate, clearly labeled change.
12. **Stay in scope.** No drive-by renames across the codebase, no reformatting unrelated files.

### After

13. **Run all available checks:** full build, full test suite, linters, type checks, formatters.
14. **Confirm behavior preserved:** tests green, public contracts unchanged, no new warnings.
15. **Remove scaffolding** that is no longer needed (temporary adapters), but keep useful
    characterization tests (rename them to describe behavior).
16. **Report** using the output format below.

## Rules and heuristics

- **Behavior preservation is the definition.** If observable behavior changes, it is not a
  refactoring — it is a functional change and needs authorization.
- **Small steps beat clever leaps.** Each step should be reviewable in seconds and revertible.
- **Tests first when absent.** No safety net → build one (characterization tests) before moving code.
- **Refactor toward simplicity.** The result should have equal or less conceptual weight. Do not
  introduce interfaces, factories, patterns or layers unless they remove a concrete, present cost
  (see the `solid-principles` skill).
- **Respect the rule of three** before extracting shared abstractions; do not merge independent
  concepts that only look alike (see DRY in the `clean-code` skill).
- **Polymorphism is not always better than a conditional.** Replace a conditional with polymorphism
  when the same switch repeats in many places or variants grow; keep a single exhaustive
  `switch`/pattern match when the set is closed and local.
- **Preserve performance characteristics** that callers rely on; measure if a step could affect a
  hot path.
- **Public API changes** (rename, signature change, removal) require authorization, deprecation and
  migration — even if behavior-equivalent internally.
- **Stop when the goal is reached.** More cleanup goes into a separate proposal.

## Anti-patterns

- Refactoring and changing behavior in the same step or commit.
- Refactoring with a red or unknown baseline.
- Large, unverified batches of edits ("I'll run the tests at the end").
- Editing tests to make them pass after a refactoring (a refactoring should not require changing
  behavioral tests; only tests coupled to implementation details may need updates — say so).
- Introducing abstraction layers "while we're here".
- Rewriting from scratch when incremental change is possible.

## Output format

Report:

1. **Goal** — the one-sentence objective and why it was worth doing.
2. **Baseline** — build/test status before changes.
3. **Steps applied** — ordered list of catalog refactorings, with files touched.
4. **Tests added** — characterization or unit tests, and what behavior they pin.
5. **Verification** — build, tests, linters after the change, with results.
6. **Behavior preserved** — explicit statement, plus any contract checked (APIs, schemas).
7. **Findings not acted on** — suspected bugs, further smells, larger refactorings proposed
   separately, and risks that remain.

## References

- [references/refactoring-catalog.md](references/refactoring-catalog.md) — open when choosing a
  specific refactoring: motivation, mechanics, when not to apply, examples.
- [references/legacy-code-strategies.md](references/legacy-code-strategies.md) — open when the code
  lacks tests, is hard to isolate, or needs gradual replacement (seams, characterization tests,
  strangler).
