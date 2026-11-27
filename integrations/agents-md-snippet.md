## Engineering quality (clean-code-ai-toolkit)

Agent Skills from clean-code-ai-toolkit are installed in this repository. They complement — never
override — the instructions above and the project's own conventions.

For every code change:

1. Understand the requirement; ask when it is ambiguous.
2. Detect the technology context (`technology-detection` skill) and read existing conventions.
3. Select only the relevant skills (`clean-code`, `solid-principles`, `testing`, `secure-coding`,
   `performance-engineering`, `backend`, `frontend`, technology skills).
4. Analyze impact and choose the simplest solution that meets the requirement.
5. Implement following project conventions; no new abstractions, layers or dependencies without a
   concrete justification.
6. Review the change (`code-review` skill), including security and performance.
7. Run the available verifications (build, tests, linters, analyzers) and report results, skipped
   checks, limitations and risks.

Do not perform mass refactorings, technology migrations, version upgrades, breaking changes or
out-of-scope edits without explicit authorization.
