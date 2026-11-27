# Code Review Report

<!--
Instructions for the agent:
- Replace every <placeholder>. Delete sections that do not apply and say why in "Limitations".
- Order findings by severity: Critical, High, Medium, Low, Informational.
- Every finding needs evidence and a confidence level. Do not invent findings to fill sections.
- Keep example fixes short; they illustrate, they do not rewrite.
-->

## Summary

- **Scope reviewed:** <PR / branch / commit range / files>
- **Intent of the change:** <one sentence, from ticket/PR description>
- **Overall assessment:** <two to three sentences on quality and main risks>
- **Recommendation:** <Ready to merge | Merge after addressing High/Critical | Needs rework | Needs discussion>
  *(A recommendation only; the merge decision belongs to the human reviewers.)*

| Severity | Count |
| --- | --- |
| Critical | <n> |
| High | <n> |
| Medium | <n> |
| Low | <n> |
| Informational | <n> |

## Findings

### [<SEVERITY>] <Short title>

- **Location:** `<path/to/file.ext>:<line or range>`
- **Kind:** <Defect | Preference | Architecture>
- **Description:** <what is wrong>
- **Evidence:** <code excerpt, failing scenario, input → output, or reasoning>
- **Impact:** <effect on users, data, operations, maintainers>
- **Principle affected:** <e.g. correctness, input validation, SRP, DRY (knowledge), fail fast>
- **Recommendation:** <smallest change that resolves it>
- **Example fix:** *(optional)*

  ```<language>
  <short snippet>
  ```

- **Confidence:** <High | Medium | Low> — <what would confirm it, if not High>

<!-- Repeat the block above for each finding. Group repeated instances of the same issue into one
finding with a list of locations. -->

## AI-generated code checks

*(Include when the change was produced or assisted by AI, or when unsure.)*

- Hallucinated or version-incompatible APIs: <none found | findings ref>
- Silent behavior changes: <none found | findings ref>
- Over-abstraction / unused code: <none found | findings ref>
- Tests asserting implementation instead of behavior: <none found | findings ref>

## Positive observations

- <Notable good practice worth keeping, if any>

## Verification performed

- **Build:** <passed | failed | not run — reason>
- **Tests:** <passed (n) | failed (details) | not run — reason>
- **Linters / type checks / security scanners:** <results or not run>
- **Manual checks:** <callers inspected, APIs verified against docs/version, etc.>

## Limitations

- <Files or dimensions not reviewed and why; context that was unavailable; assumptions made>
