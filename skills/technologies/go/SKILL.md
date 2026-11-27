---
name: go
description: >-
  Idiomatic Go guidance: small consumer-defined interfaces, explicit error handling with wrapping
  (errors.Is/As, %w), context propagation, goroutines and channels with clear ownership, package
  design, generics used sparingly, log/slog, version-aware features (generics 1.18, slog 1.21,
  loop variable semantics 1.22, range-over-func 1.23) and quality gates (gofmt, go vet, staticcheck,
  golangci-lint, go test -race, govulncheck). Use when a project has go.mod or .go files.
  Complements backend, testing, secure-coding and performance-engineering.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# Go

## Purpose

Help the agent write Go that looks like the standard library: plain structs and functions, small
interfaces declared where they are used, errors as values handled explicitly, and concurrency with
obvious ownership and cancellation. Go deliberately favours clarity over abstraction; resist
importing patterns from Java, C# or TypeScript. General design rules are in `clean-code`.

## When to use / When not to use

Use when `go.mod`, `go.work`, `.go` files, `.golangci.yml` or a `Makefile` invoking `go` exist.

Do not use for cgo/assembly internals beyond the Go side, or for TinyGo-specific constraints
without checking TinyGo docs.

## Workflow

1. Read the `go` directive (and `toolchain`, if present) in `go.mod`. It sets the language version
   and feature availability; write code valid for it.
2. Inspect the layout (`cmd/`, `internal/`, flat package) and the dependencies already used (router,
   logger, DB access, test helpers). Prefer the standard library when it suffices.
3. Follow existing error, logging and context conventions.
4. Run `gofmt`/`goimports`, `go vet`, the configured linter, `go test -race ./...`, `govulncheck`.

## Version-sensitive guidance

Check `go.mod`; when unsure, verify in the Go release notes (go.dev/doc/devel/release).

| Version | Relevant features |
|---|---|
| 1.13 | `errors.Is`, `errors.As`, `%w` wrapping in `fmt.Errorf`. |
| 1.18 | Generics (type parameters, constraints, `any`, `comparable`); fuzzing; workspaces. |
| 1.20 | `errors.Join`, multiple `%w` in one `fmt.Errorf`; `context.WithCancelCause`. |
| 1.21 | `log/slog`; `slices`, `maps`, `cmp` packages; `min`/`max`/`clear` built-ins; `toolchain` directive. |
| 1.22 | Per-iteration loop variables (no more `v := v` copies); `range` over integers; method and wildcard patterns in `net/http.ServeMux`. |
| 1.23 | Range-over-func iterators and the `iter` package; iterator helpers in `slices`/`maps`. |
| 1.24 | Generic type aliases; `tool` directive in `go.mod`; `testing.B.Loop`; `os.Root`. |
| 1.25+ | Further additions (e.g. `testing/synctest`, `sync.WaitGroup.Go`) — confirm in release notes. |

The loop-variable change applies per module based on the `go` directive: in modules declaring
`go 1.21` or lower, the old shared-variable semantics still apply.

## Idioms and conventions

- **Formatting is not negotiable**: `gofmt`/`goimports` output only.
- **Naming**: short, clear names; `MixedCaps`, never underscores; acronyms consistent case
  (`userID`, `HTTPServer`). Package names are short, lowercase, singular, no `util`/`common`/`base`.
  Don't stutter (`user.User` is fine, `user.UserService` usually is not). Getters have no `Get`
  prefix (`Name()`, `SetName()`).
- **Errors are values.** Return `error` as the last result; check it immediately; add context with
  `fmt.Errorf("load config %s: %w", path, err)`. Inspect with `errors.Is`/`errors.As`, not string
  matching. Handle an error once — log *or* return, not both. `panic` only for programmer errors
  or impossible states, never for control flow across package boundaries.
- **Interfaces are small and defined by the consumer**, next to the code that uses them. Accept
  interfaces, return concrete types. Don't declare an interface before there's a second
  implementation or a test seam that needs it.
- **Zero values are useful**: design structs so `var x T` works where possible. Constructors
  (`NewX`) only when initialisation is required.
- **`context.Context`** is the first parameter of functions doing I/O or long work; never stored in
  structs; pass `ctx` down, honour `ctx.Done()`. Values in context only for request-scoped data
  (trace IDs), never for optional parameters.
- **Concurrency**: "share memory by communicating" when it simplifies, but a `sync.Mutex` is fine
  and often simpler. Every goroutine has an owner and an exit path (context cancellation, closed
  channel, `WaitGroup`/`errgroup`). The sender closes channels. Don't start goroutines in libraries
  without letting the caller control lifetime.
- **Generics** for type-safe containers and algorithms over many types (`slices`-like helpers).
  Don't make business logic generic, and don't use generics where an interface or concrete type
  is clearer.
- **Package layout**: organise by domain, not by layer; use `internal/` to hide implementation;
  `cmd/<app>/main.go` for binaries. Avoid premature `pkg/`, and avoid the "standard project
  layout" repo cargo cult for small services.
- **Logging**: `log/slog` (1.21+) or the project's logger, structured key-values; libraries accept a
  `*slog.Logger` or return errors rather than logging.
- **Dependency injection**: explicit constructor arguments wired in `main`. No DI frameworks or
  reflection-based containers unless already in the project.
- **Tests**: table-driven tests with `t.Run` subtests, `t.Helper()`, `t.Cleanup()`; standard
  `testing` package first; fakes over mocking frameworks; `httptest` for HTTP.
- **Functional options** only for constructors with many optional settings; a config struct is often
  simpler.

## Quality gates

- `gofmt -l .` (empty output) / `goimports`.
- `go vet ./...`.
- `staticcheck ./...` or `golangci-lint run` with the repo config.
- `go test -race ./...` (and `-cover`); fuzz tests where parsers handle untrusted input.
- `govulncheck ./...` for known vulnerabilities in reachable code.
- `go mod tidy` leaves `go.mod`/`go.sum` unchanged.

## Anti-patterns (including typical AI-generated code)

- Interfaces for every struct (`UserServiceInterface`), declared in the producer package, with one
  implementation. Java-style `AbstractX`, getters/setters, factories, DI containers.
- `if err != nil { return err }` without context, or `log.Println(err); return err` (double handling).
- Ignoring errors with `_` without a comment; comparing `err.Error()` strings.
- `panic` in library code for recoverable failures.
- Goroutines without cancellation (leaks), unbuffered channel deadlocks, `time.Sleep` for
  synchronisation, unguarded map writes from multiple goroutines.
- `context.Background()` deep inside request handling instead of the incoming `ctx`.
- Generic helpers (`Map`, `Filter`) re-implemented everywhere; prefer a plain `for` loop or `slices`.
- Using features newer than the `go` directive (e.g. `for i := range 10` in a `go 1.21` module).
- Huge `utils` packages; deep package hierarchies mimicking Java namespaces.
- `init()` with side effects (network, global registration) beyond trivial setup.

## Principle mapping

| Principle | Idiomatic Go expression | When not to push it |
|---|---|---|
| SRP | Small packages with a clear purpose; small functions | Don't split a package that is cohesive just because it grew. |
| OCP | Small interfaces and function values; embedding for composition | No plugin systems for two variants. |
| LSP | Implicit interface satisfaction; behaviour must match documented contract | — |
| ISP | One- or two-method interfaces (`io.Reader`) defined by consumers | Don't create interfaces nobody consumes. |
| DIP | Constructor parameters typed as consumer-side interfaces; wiring in `main` | Concrete types are fine inside a package. |
| DRY | Functions and, for type-generic algorithms, generics | "A little copying is better than a little dependency." |
| Composition over inheritance | Struct embedding and interfaces (there is no inheritance) | Don't use embedding just to forward methods implicitly. |

## Output format

Report: Go version from `go.mod`, features used (confirmed available), files changed, and results
of gofmt, vet, linters, race-enabled tests and govulncheck.

## References

- [references/error-handling.md](references/error-handling.md) — open when designing error types,
  wrapping, sentinel errors, or deciding where to log versus return.
