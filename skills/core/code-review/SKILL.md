---
name: code-review
description: >-
  Perform a structured, evidence-based code review across correctness, clean code, SOLID,
  maintainability, security, performance, testability, architecture, accessibility, concurrency,
  resource management, backward compatibility and regression risk. Classifies findings by severity
  (Critical, High, Medium, Low, Informational) and confidence, separates verifiable defects from
  stylistic preferences and architectural recommendations, and includes specific checks for
  AI-generated code. Use when asked to review a diff, pull request, branch, file or snippet, to audit
  code quality, or to self-review changes before reporting them.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# Code Review

## Purpose

Find the problems that matter — defects, risks and maintainability costs — and report them with
evidence, impact and a proportional recommendation. A good review is precise and honest about
uncertainty: it does not invent issues to look thorough, and it does not bury a critical bug under
style comments. Humans remain accountable for the merge decision.

## When to use

- Reviewing a diff, pull request, branch, commit, file or snippet.
- Self-reviewing your own changes before reporting them as done.
- Auditing a module for quality, risk or readiness.
- Reviewing code produced by an AI assistant (see the dedicated section).

## When not to use

- Applying the fixes — that is implementation; use the `refactoring` skill for behavior-preserving
  restructuring and the `clean-code` skill when writing code.
- Deep, specialized audits (penetration testing, formal performance benchmarking, compliance) — the
  review can flag the need, but should not pretend to replace them.

## Workflow

1. **Establish scope and intent.** What is the change supposed to do (ticket, PR description,
   commit messages)? Which files are in scope? Review the change, not the whole repository, unless
   asked.
2. **Read project conventions.** Linters, style guides, architecture decisions, `AGENTS.md` or
   equivalent. Conventions override generic preferences.
3. **Understand before judging.** Read the surrounding code, callers and tests of changed symbols.
   Verify that referenced APIs, methods and packages actually exist in the project's versions.
4. **Run what is available** (build, tests, linters, type checks) when you can; note what you
   could not run.
5. **Review by dimension** using [references/review-checklist.md](references/review-checklist.md).
   Prioritize: correctness → security → data integrity/concurrency/resources → backward
   compatibility/regression → testability → maintainability/design → style.
6. **Verify each finding.** Re-read the code path; look for guards elsewhere; try to disprove the
   finding before reporting it. Assign a confidence level honestly.
7. **Classify** each finding by severity and by kind (defect / preference / architecture).
8. **Report** using [assets/review-report-template.md](assets/review-report-template.md). Lead with
   the most severe findings; state explicitly when nothing significant was found.

## Severity levels

| Severity | Definition | Typical examples | Merge guidance |
| --- | --- | --- | --- |
| **Critical** | Causes or will very likely cause security compromise, data loss/corruption, outage, or legal/compliance breach | SQL injection, auth bypass, secret committed, irreversible migration bug, crash on main path | Block |
| **High** | Incorrect behavior in realistic scenarios, or significant risk without immediate catastrophe | Wrong business calculation, race condition, resource leak under load, breaking API change without versioning, missing authorization check on non-sensitive data | Block unless explicitly accepted |
| **Medium** | Problem that will likely cause bugs or significant maintenance cost, or an edge-case defect | Unhandled edge case, missing tests for new logic, swallowed exception, duplicated business rule, N+1 query on a moderate path | Fix before or soon after merge |
| **Low** | Minor quality issue with limited impact | Unclear name, small duplication, missing log context, minor inefficiency | Optional; fix when convenient |
| **Informational** | Observation, question, praise, or suggestion with no required action | Alternative approach, follow-up idea, clarification question, good practice worth noting | No action required |

Severity reflects **impact × likelihood**, not effort to fix. Do not inflate severity of style issues;
do not deflate a security issue because the fix is one line.

## Finding kinds

Label every finding with one kind so the author knows how much weight to give it:

- **Defect** — verifiable: incorrect behavior, vulnerability, leak, contract break. Provide evidence
  (input → wrong output, failing scenario, code path).
- **Preference** — stylistic or subjective; consistent with neither a project rule nor a measurable
  cost. Mark as such and usually at Low/Informational. Never block on preferences.
- **Architecture** — design recommendation with trade-offs (coupling, layering, abstractions).
  State the cost today, the benefit, and when it would *not* be worth it.

## Finding format

Each finding includes:

- **Location:** `path/to/file.ext:line` (or line range).
- **Severity** and **kind**.
- **Description:** what is wrong, in one or two sentences.
- **Evidence:** the code, the scenario or the reasoning that demonstrates it.
- **Impact:** what happens to users, data, operations or maintainers.
- **Principle affected:** e.g. correctness, least privilege, SRP, DRY (knowledge), LSP, fail fast.
- **Recommendation:** the smallest change that resolves it.
- **Example fix:** when it adds clarity (short snippet, not a rewrite).
- **Confidence:** High (verified, reproducible or certain from code), Medium (likely, depends on
  context not fully visible), Low (suspicion worth checking). Explain what would confirm a Medium/Low.

## Reviewing AI-generated code

AI-generated code is often fluent and plausible; review it with *more* rigor, not less. Check:

- **Hallucinated APIs:** methods, overloads, configuration keys, CLI flags or packages that do not
  exist in the project's dependency versions. Verify against the actual versions and official docs.
- **Plausible-but-wrong logic:** off-by-one, inverted conditions, wrong units, time zone handling,
  rounding with money, incorrect boundary checks, happy-path-only code.
- **Outdated or deprecated APIs and insecure defaults** learned from old examples (e.g. weak hashing,
  disabled certificate validation, deprecated crypto or framework APIs).
- **Over-abstraction:** interfaces, factories, layers or patterns without justification; generic
  helpers for one use. Recommend the simpler form (see the `solid-principles` skill).
- **Unused or dead code:** unused imports, parameters, helpers, variables, config entries.
- **Silent behavior changes:** reformatted or "cleaned up" code that alters semantics (changed
  defaults, reordered operations, removed null checks, changed exception types, altered public
  signatures).
- **Scope creep:** unrelated files modified, mass reformatting, opportunistic refactors mixed into a
  feature change.
- **Tests that assert implementation, not behavior:** tests mirroring the code, over-mocking,
  asserting that mocks were called rather than outcomes, tests that cannot fail, snapshot updates
  accepted blindly, or tests modified to pass instead of the code being fixed.
- **Invented facts:** comments, docs or commit messages claiming benchmarks, compliance or behavior
  that the code does not demonstrate.
- **Duplicated knowledge:** re-implementations of utilities or rules that already exist in the
  codebase.

## Rules

- Evidence over assumptions: every Defect needs a concrete path or scenario. If you cannot build one,
  lower the confidence or turn it into a question.
- Review the code that exists, not the code you would have written. Different ≠ wrong.
- Be proportional: a ten-line fix does not need an architecture lecture.
- Group repeated instances of the same issue into one finding with a list of locations.
- Prefer one clear recommendation over several vague alternatives.
- Acknowledge what is done well when it is genuinely notable (Informational).
- Do not approve or reject on behalf of humans; give a recommendation and let them decide.
- Never request changes that would introduce abstractions, dependencies or layers without technical
  justification.

## Anti-patterns

- Nitpick flooding that hides the one critical bug.
- Reporting style preferences as defects, or as High/Critical.
- Speculative findings stated as facts.
- Asking for a rewrite when a local fix suffices.
- Commenting on unchanged code outside scope (mention only if it creates a real risk for the change).

## Output format

Use [assets/review-report-template.md](assets/review-report-template.md): summary and
recommendation, findings ordered by severity, then verification performed and limitations.

## References

- [references/review-checklist.md](references/review-checklist.md) — open during step 5 for the
  per-dimension questions (correctness, security, performance, concurrency, accessibility, etc.).
- [assets/review-report-template.md](assets/review-report-template.md) — open when writing the final
  report.
- For readability and smells, see the `clean-code` skill; for design principles, the
  `solid-principles` skill; for suggested restructurings, the `refactoring` skill; for deeper
  dimension-specific guidance, the `secure-coding`, `testing` and `performance-engineering` skills
  when installed.
