# Security Policy

## Supported versions

Only the latest release on the `main` branch receives fixes.

## Reporting a vulnerability

Please **do not open a public issue** for security problems. Use GitHub's
[private vulnerability reporting](https://docs.github.com/code-security/security-advisories/guidance-on-reporting-and-writing-information-about-vulnerabilities/privately-reporting-a-security-vulnerability)
("Security" tab → "Report a vulnerability") on this repository.

Include: affected file(s), reproduction steps, impact and, if possible, a suggested fix.
You can expect an acknowledgement within 7 days.

## Scope

- **Installer scripts** (`scripts/install.*`): they write into user projects and home directories.
  Path traversal, overwriting user files or deleting files not installed by the toolkit are in scope.
- **Skill content**: instructions that could lead an agent to weaken security (e.g. recommending
  disabled TLS validation, logging secrets, unsafe deserialization) are treated as security bugs.
- **Sample code** in `examples/` is educational. "Before" samples are intentionally flawed and are
  not vulnerabilities by themselves, unless they could harm a user who runs them as documented.

## Notes on AI agents

Skills are instructions, not guarantees. Always review AI-generated changes and keep automated
quality and security gates (dependency scanning, static analysis, tests) in your pipeline.
