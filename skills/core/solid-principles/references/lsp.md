# Liskov Substitution Principle (LSP)

## Intent

Objects of a subtype must be usable wherever the base type is expected **without the caller
noticing a difference in correctness**. A subtype must honor the base contract: it may not
strengthen preconditions, weaken postconditions, break invariants, or throw unexpected errors.
LSP applies to class inheritance and to interface implementations alike.

## When to apply

- Always, whenever you create a subclass or implement an interface. LSP is not optional once you
  subtype; the remedy for a violation is often to **stop subtyping** and use composition.
- When reviewing overrides, mocks/fakes used in tests, or alternative implementations of a port.

## When not to apply (or: where it is not the right lens)

- No subtyping exists — do not invent hierarchies to "satisfy" LSP.
- Implementation inheritance used privately for code reuse that is never exposed polymorphically
  (still prefer composition, but LSP does not bite if nobody substitutes).
- Contracts that explicitly declare optional capabilities (e.g. a stream with `canSeek`) — callers are
  expected to check. Prefer splitting interfaces (see ISP) when you design such APIs yourself.

## Frequent violations

- Overrides that throw `NotImplemented`/`NotSupported` for inherited operations.
- Callers that check `if (x is SpecialType)` before using the base type.
- Subtypes that require extra setup or narrower inputs than the base (`Square` rejecting widths
  different from heights).
- Subtypes that return `null`/empty where the base guarantees a value, or that silently skip work.
- Test doubles that behave differently from the real contract (e.g. an in-memory repository that
  never enforces unique keys), making tests pass while production fails.

## Incorrect example

```typescript
class FileStorage {
  write(path: string, data: Uint8Array): void { /* writes */ }
  read(path: string): Uint8Array { /* reads */ }
}

class ReadOnlyStorage extends FileStorage {
  override write(): void {
    throw new Error("Read-only");   // callers of FileStorage did not expect this
  }
}
```

## Correct example

```typescript
interface Readable { read(path: string): Uint8Array; }
interface Writable { write(path: string, data: Uint8Array): void; }

class FileStorage implements Readable, Writable { /* ... */ }
class ArchiveStorage implements Readable { /* ... */ }  // does not pretend to write
```

```csharp
// Composition instead of a misleading "is-a"
public sealed class Square
{
    public Square(double side) => Side = side;
    public double Side { get; }
    public double Area => Side * Side;
}
// Square does not inherit from a mutable Rectangle whose contract allows independent width/height.
```

## Trade-offs

- **Gain:** polymorphic code stays correct; no hidden special cases at call sites.
- **Cost:** sometimes more types (split interfaces) or less code reuse via inheritance.
- Inheritance remains valuable for genuine, stable *is-a* relationships and for framework
  extension points designed for it.

## Overengineering risks

- Creating deep hierarchies just to share a few lines — prefer extracting a function or composition.
- Splitting every interface into single-method interfaces "to be safe".

## Review criteria

- Does any override throw for an operation the base type supports?
- Does any caller type-check or downcast to decide how to use the object?
- Are preconditions in the subtype stricter, or guarantees weaker, than in the base?
- Would the base type's existing tests pass when run against the subtype? (Contract tests are a
  strong way to check this.)
- Do test doubles honor the same contract as the real implementation?
