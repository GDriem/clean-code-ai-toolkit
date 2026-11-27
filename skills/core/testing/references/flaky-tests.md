# Flaky Tests

A flaky test passes and fails without code changes. It erodes trust in the whole suite, so treat it
as a defect: diagnose the cause, do not just add retries.

## Diagnose

1. **Reproduce.** Run the test repeatedly in isolation and in the full suite, ideally with random
   ordering and parallelism enabled (e.g. a loop of N runs; pytest `-p randomly`, `go test -count=N
   -race -shuffle=on`, Jest/Vitest `--sequence.shuffle`, JUnit random method order). Record the seed.
2. **Compare environments.** Passes locally, fails in CI? Check CPU count, time zone, locale, file
   system case sensitivity, line endings, available ports, container startup time.
3. **Classify** using the table below, then fix the root cause.

| Symptom | Likely cause | Fix |
|---|---|---|
| Fails near midnight, month end, DST | Reads the real clock | Inject a clock / time provider |
| Fails only in the full suite | Shared state (static, singleton, DB rows, env vars, files) | Isolate state per test; reset in teardown |
| Fails with a different test order | Order dependency | Make each test set up its own data |
| Fails under load / in CI | Timing assumptions, `sleep`, short timeouts | Await completion; poll a condition with a generous timeout |
| Different results each run | Unseeded randomness, unordered collections, unordered queries | Seed and log; sort or use set comparison; add `ORDER BY` |
| Network errors, timeouts | Calls a real external service | Stub at the boundary; use containers for owned dependencies |
| Port already in use | Fixed ports | Bind to port 0 / let the framework choose |
| UI e2e element not found | Racing the render | Use auto-waiting locators and web-first assertions (e.g. Playwright `expect(locator)`) |
| Data race, intermittent wrong value | Real concurrency bug in code | Fix the production code; the test found a bug |

## Policy

- **Quarantine, don't delete.** Move a confirmed flaky test to a quarantined category that still runs
  and reports, with an issue link and owner. Set a deadline to fix or remove it.
- **Retries are a diagnostic, not a fix.** Automatic retries hide real concurrency bugs. If the team
  uses retries in e2e suites, track retry rates and investigate tests that need them.
- **Never "fix" by increasing a sleep.** Replace sleeps with explicit waiting on a condition.
- **Assume the code may be wrong.** Intermittent failures sometimes reveal race conditions or
  non-idempotent operations in production code.

## Prevention checklist

- [ ] No direct calls to the system clock, random generator or GUID generator in logic under test
      when the value affects assertions.
- [ ] No dependence on collection or row order unless guaranteed.
- [ ] No shared mutable fixtures across tests; each test can run alone.
- [ ] No real third-party network calls.
- [ ] Unique, disposable resources (temp dirs, DB schemas, queue names) per test or per worker.
- [ ] Culture, locale and time zone fixed in the test setup when formatting is asserted.
- [ ] Async work awaited; no fire-and-forget in tests.
