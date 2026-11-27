# Go Error Handling

Focused guidance on idiomatic error design. Features: `errors.Is/As` and `%w` need Go 1.13+,
`errors.Join` and multiple `%w` need 1.20+. Check the `go` directive in `go.mod`.

## 1. Add context, then return

```go
cfg, err := loadConfig(path)
if err != nil {
    return fmt.Errorf("load config %q: %w", path, err)
}
```

- Context describes what *this* function was doing; don't repeat "failed to" at every level
  (messages chain: `start server: load config "app.yaml": open app.yaml: no such file`).
- Lowercase messages, no trailing punctuation (they get concatenated).
- Use `%w` when callers may need to inspect the cause; use `%v` to deliberately hide an
  implementation detail (e.g. a driver error) from your package's API.

## 2. Three kinds of errors

| Kind | Declare | Check | Use when |
|---|---|---|---|
| Sentinel | `var ErrNotFound = errors.New("not found")` | `errors.Is(err, ErrNotFound)` | Callers branch on a condition, no extra data. |
| Typed | `type ValidationError struct{ Field string }` + `Error()` | `var ve *ValidationError; errors.As(err, &ve)` | Callers need data from the error. |
| Opaque | `fmt.Errorf(...)` | Just `err != nil` | Callers only need to know it failed (the default). |

Start opaque. Export sentinels/types only when a caller actually needs to distinguish them — they
become part of your API.

## 3. Handle once

- Either handle the error (log it, retry, translate to an HTTP status, fall back) or return it —
  not both. Log at the top of the call chain (handler, `main`, worker loop).
- Translate errors at boundaries: map `sql.ErrNoRows` to your domain `ErrNotFound` in the
  repository, and domain errors to HTTP status codes in the handler.

## 4. Multiple errors

- `errors.Join(errs...)` (1.20+) combines errors; `errors.Is/As` see through it.
- `golang.org/x/sync/errgroup` for concurrent work that should stop at the first error and cancel
  the rest via context.
- Closing resources: capture `Close` errors where they matter (writes), e.g. with a named return
  and `defer func() { err = errors.Join(err, f.Close()) }()`.

## 5. panic and recover

- `panic` for programmer errors and impossible states (invariant violations), or in `MustX`
  helpers used at init with constant input (`regexp.MustCompile`).
- `recover` only at goroutine/request boundaries (HTTP servers already recover per request) to turn
  a crash into an error report. Never as general control flow.

## 6. Anti-patterns

- `if err != nil { return err }` everywhere with no context — debugging needs the trail.
- `strings.Contains(err.Error(), "not found")` — use `errors.Is/As`.
- Returning a typed nil pointer as `error` (`var e *MyErr; return e`) — the interface is non-nil.
  Return a literal `nil`.
- `_ = doThing()` without a comment explaining why ignoring is safe.
- Wrapping the same error twice in one function, or logging and returning.
- Custom `Result`/`Either` types or exceptions emulated with `panic` — not idiomatic in Go.
