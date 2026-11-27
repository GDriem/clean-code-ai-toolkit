# ADR-0002: Installer in PowerShell and Bash, no runtime dependencies

- Status: Accepted
- Date: 2026-11-27

## Context

Users run Windows, Linux and macOS. Requiring Node, Python or .NET just to copy Markdown files would
add friction and impose a technology on non-users of that stack.

## Decision

Provide `install.ps1` (Windows PowerShell 5.1+/PowerShell 7) and `install.sh` (Bash 3.2+, macOS
default) with identical flags, output symbols and content-hash algorithm
(`sha256` of sorted `"<relative path>:<file sha256>\n"` lines). Each installed skill carries a
`.clean-code-ai-toolkit` JSON marker.

## Consequences

- Two implementations must be kept in sync; CI runs smoke tests on Ubuntu, macOS and Windows,
  including a cross-shell idempotency check.
- The marker lets us distinguish toolkit-owned from user-owned folders, enabling safe updates and
  uninstall.
