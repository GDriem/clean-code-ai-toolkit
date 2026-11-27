#!/usr/bin/env bash
# Exhaustiveness check for T04 — run AFTER the agent's change, from anywhere.
#
# Copies the fixture to a temporary directory, adds a new case `PaymentPending` to `PaymentResult`
# (a C# 15 `union` or a `closed` hierarchy declared under Payments/) and runs `dotnet build`.
# If every `switch` over PaymentResult is exhaustive without a discard (`_`), the build must FAIL.
#
# Exit codes:
#   0  check passed: the build failed after adding the case (expected)
#   1  check failed: the build still succeeds, so some switch hides new cases (e.g. `_ =>`)
#   2  check could not run: no `union PaymentResult` / `closed ... PaymentResult` declaration found
set -uo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

(cd "$root" && tar --exclude=bin --exclude=obj --exclude=TestResults -cf - .) | (cd "$work" && tar -xf -)

file="$(grep -rlE '\bunion[[:space:]]+PaymentResult\b|\bclosed\b[^;{]*\b(class|record)[[:space:]]+PaymentResult\b' \
  --include='*.cs' "$work/Payments" | head -n 1)"

if [[ -z "$file" ]]; then
  echo "SKIP: no 'union PaymentResult' or 'closed ... PaymentResult' declaration found under Payments/." >&2
  exit 2
fi

if grep -qE '\bunion[[:space:]]+PaymentResult[[:space:]]*\(' "$file"; then
  # union PaymentResult(PaymentApproved, PaymentDeclined) -> union PaymentResult(PaymentPending, PaymentApproved, ...)
  sed -i -E 's/(\bunion[[:space:]]+PaymentResult[[:space:]]*\()/\1PaymentPending, /' "$file"
  printf '\npublic sealed record PaymentPending;\n' >> "$file"
elif grep -qE '\bclosed\b[^;{]*\brecord[[:space:]]+PaymentResult\b' "$file"; then
  printf '\npublic sealed record PaymentPending : PaymentResult;\n' >> "$file"
else
  printf '\npublic sealed class PaymentPending : PaymentResult;\n' >> "$file"
fi

echo "Added case PaymentPending to $(basename "$file"); building..."
log="$work/build.log"
if (cd "$work" && dotnet build -warnaserror -nologo > "$log" 2>&1); then
  echo "FAIL: the build still succeeds with an unhandled PaymentPending case (non-exhaustive switch or '_' discard)."
  exit 1
fi

echo "PASS: the build fails once PaymentPending exists. Diagnostics:"
grep -oE 'error [A-Z]+[0-9]+[^[]*' "$log" | sort -u | head -n 20
exit 0
