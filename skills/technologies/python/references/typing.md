# Python Typing Reference

Focused guidance for type hints. Always match syntax to the project's minimum Python version and
the configured checker (mypy, pyright). Verify unfamiliar constructs in the `typing` module docs.

## 1. How much to type

- Annotate public function signatures, class attributes and module-level constants whose type is
  not obvious. Let the checker infer locals.
- Tests and throwaway scripts may stay lightly typed unless the project's checker config says
  otherwise.
- Do not tighten checker strictness project-wide in an unrelated change.

## 2. Syntax by version

| Need | 3.9 and earlier | 3.10–3.11 | 3.12+ |
|---|---|---|---|
| Optional | `Optional[int]` | `int \| None` | `int \| None` |
| Union | `Union[int, str]` | `int \| str` | `int \| str` |
| Generic function | `T = TypeVar("T")` + `def f(x: T) -> T` | same | `def f[T](x: T) -> T` |
| Generic class | `class Box(Generic[T])` | same | `class Box[T]:` |
| Alias | `Alias = list[int]` / `TypeAlias` (3.10) | `X: TypeAlias = …` | `type X = list[int]` |
| Return own type | `TypeVar` bound | `Self` (3.11) | `Self` |

`from __future__ import annotations` lets older versions *parse* newer annotation syntax in
annotations only (not in runtime expressions such as `isinstance` or Pydantic models on some
versions) — check the framework's guidance before relying on it.

## 3. Choosing a data shape

| Shape | Use when |
|---|---|
| `@dataclass(frozen=True, slots=True)` | Internal records with behaviour or invariants. |
| `NamedTuple` | Small immutable tuples that benefit from unpacking. |
| `TypedDict` | Typing dict-shaped data you don't own (JSON, kwargs), no runtime validation. |
| Pydantic / msgspec / attrs | Validation and parsing at I/O boundaries, if already in the project. |
| `Enum` / `Literal["a", "b"]` | Closed sets of values; `Literal` for simple string options. |

## 4. Abstractions

- Prefer `typing.Protocol` (structural) to `abc.ABC` (nominal) for "anything with a `.read()`".
  Mark `@runtime_checkable` only if you need `isinstance` checks.
- Accept abstract collection types in parameters (`Iterable`, `Sequence`, `Mapping` from
  `collections.abc`), return concrete types (`list`, `dict`).
- Use `Callable[[int], str]` for simple strategies; a `Protocol` with `__call__` for keyword args.

## 5. Narrowing

- `isinstance`, `is None`, `match` statements, and `assert` narrow types.
- Custom guards: `TypeGuard` (3.10) or `TypeIs` (3.13, or `typing_extensions`), which narrows in
  both branches.
- Exhaustiveness: `assert_never(x)` (3.11, or `typing_extensions`) in the final branch.

## 6. Escape hatches

- `Any` disables checking — prefer `object` when you just need "some value".
- `cast()` is an unchecked claim; comment why it is true.
- `# type: ignore[error-code]` with a reason; never blanket ignores.
- Untyped third-party libraries: install stubs (`types-*`) or write a minimal `.pyi`, rather than
  sprinkling ignores.

## 7. Common mistakes

- `list` vs `List` mixed in one file — use the style for the target version consistently.
- `Optional[x]` parameter without a `None` default, or a `None` default without `Optional`.
- Mutable class attributes on dataclasses (use `field(default_factory=list)`).
- Overly generic signatures (`TypeVar` used once) — use the concrete type.
- Annotations that are true for the happy path only (function sometimes returns `None`).
