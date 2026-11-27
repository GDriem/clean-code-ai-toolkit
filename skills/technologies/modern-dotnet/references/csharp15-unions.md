# C# 15 union types and closed hierarchies

Open this file when modeling a closed set of outcomes or states (payment result, workflow state,
parse result) or when replacing exception-driven control flow. Requires C# 15 (default for
`net11.0`). For older projects, jump to section 5.

Snippets in this file were compiled with .NET SDK 11.0.100.

## 1. Choosing a tool

| Need | Use |
|---|---|
| "One of these unrelated types" (e.g. outcome DTOs that already exist) | `union` declaration |
| A family of related types you own, with shared base members | `closed` record/class hierarchy |
| Value-type cases in a hot path without boxing | Custom union with `HasValue`/`TryGetValue` |
| Adapt an existing hand-written result type to union pattern matching | `[Union]` + `IUnion` on that type |
| Only two outcomes, one of them "absent" | Nullable return (`T?`) is often enough |
| Unexpected failures (I/O down, bugs) | Exceptions — not unions |

Do not convert every method to return a union. Use them where callers must handle each expected
outcome differently.

## 2. Union declarations

```csharp
public sealed record PaymentApproved(string AuthorizationCode);
public sealed record PaymentDeclined(string Reason);

public union PaymentResult(PaymentApproved, PaymentDeclined);

PaymentResult result = new PaymentApproved("AUTH-1"); // implicit conversion from each case type

static string Describe(PaymentResult r) => r switch
{
    PaymentApproved a => $"approved {a.AuthorizationCode}",
    PaymentDeclined d => $"declined {d.Reason}",
    null => "no result", // see "default value" below
};
```

Facts:

- The compiler generates a `struct` marked `[System.Runtime.CompilerServices.Union]` implementing
  `IUnion`, with a public constructor per case type and an `object? Value` property.
- Implicit conversions exist from each case type, so methods can `return new PaymentDeclined(…)`.
- `switch` over the case types is exhaustive: adding a case produces warnings at every
  non-exhaustive switch — that is the main benefit.
- Value-type cases are **boxed** (storage is a single `object?`).
- **Default value**: `default(PaymentResult)` contains `null`. The compiler only warns about an
  unhandled `null` when a case type's null state is "maybe null"; with non-nullable case types it
  does **not** warn, and an unmatched default value fails at runtime. Add a `null` arm whenever
  defaults can reach the switch (uninitialized fields, arrays, `default`, deserialization).
- System.Text.Json in .NET 11 adds union support; check the serialization docs for the shape it
  produces before exposing unions in public APIs.

## 3. Custom unions

Write one by hand when you need a class-based union, custom storage, no boxing for value-type
cases, or to adapt an existing type:

```csharp
[System.Runtime.CompilerServices.Union]
public struct Shape : System.Runtime.CompilerServices.IUnion
{
    private readonly object? _value;

    public Shape(Circle value) { _value = value; }
    public Shape(Rectangle value) { _value = value; }

    public object? Value => _value;
}
```

- Basic pattern: `[Union]` attribute, one public single-parameter constructor per case type, and a
  public `Value` property of type `object?`/`object`.
- Optional non-boxing access pattern: `bool HasValue { get; }` and one
  `bool TryGetValue(out TCase value)` per case type. The compiler then uses `TryGetValue` for type
  patterns and `HasValue` for null patterns.
- The compiler assumes soundness (`Value` is always `null` or a case-type value, including for
  `default`), stability, creation equivalence and access-pattern consistency. Test these.
- Factory-style creation and private constructors are possible through a nested `IUnionMembers`
  provider interface; read the C# reference "Union types" page before using it.

## 4. Closed hierarchies

```csharp
public closed record class GateState;
public sealed record class Open(DateTimeOffset Since) : GateState;
public sealed record class Closed : GateState;

static string Describe(GateState s) => s switch
{
    Open o => $"open since {o.Since:O}",
    Closed => "closed",
};
```

- `closed` makes the base implicitly abstract and restricts direct descendants to the **same
  assembly**, so the compiler knows all of them and checks switch exhaustiveness over direct
  descendants (missing cases produce CS8509).
- Prefer it over a union when the cases share data/behaviour on the base type or you own all
  cases. Prefer a union when cases are unrelated or come from elsewhere.
- Not for extensibility points meant to be implemented by other assemblies or plugins.

## 5. Alternatives before C# 15

When `union`/`closed` are not available (see version-matrix.md), choose the simplest of:

### 5.1 Abstract record with private constructor (closed by convention)

```csharp
using System.Diagnostics;

public abstract record PaymentResult
{
    private PaymentResult() { } // only nested types can derive

    public sealed record Approved(string AuthorizationCode) : PaymentResult;
    public sealed record Declined(string Reason) : PaymentResult;
}

static string Describe(PaymentResult result) => result switch
{
    PaymentResult.Approved a => $"approved {a.AuthorizationCode}",
    PaymentResult.Declined d => $"declined {d.Reason}",
    _ => throw new UnreachableException(), // compiler cannot prove exhaustiveness
};
```

Trade-off: closed in practice, but no compiler exhaustiveness check; the discard arm hides newly
added cases until runtime. Mitigate with tests per case.

### 5.2 Small `Result<T>` / `Result<T, TError>`

Good for "success or a domain error". Keep it tiny (no monadic extension zoo unless the team
wants it). Trade-off: errors are often a single error type, so distinguishing cases needs an enum
or a nested hierarchy.

### 5.3 An existing library (OneOf-style)

Use only if the project already depends on it or the team agrees; it adds a dependency and its own
conventions. Do not add one for a single method.

### 5.4 Nullable return or `bool TryX(out T)`

For "found / not found" this remains the clearest option on every version.

## 6. Migration guidance

When a project moves to `net11.0`, migrate hand-rolled closed hierarchies to `closed` (cheap,
gains exhaustiveness) opportunistically as files are touched. Migrate result types to unions only
where the exhaustiveness check pays for the churn; do not rewrite stable public APIs just for the
syntax.
