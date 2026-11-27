---
name: python
description: >-
  Idiomatic (Pythonic) guidance: PEP 8 naming, modules over classes, dataclasses, protocols and
  duck typing, exceptions and context managers, type hints by version (3.10 unions and match, 3.11
  Self/exception groups, 3.12 type parameter syntax), packaging with pyproject.toml, and quality
  gates (ruff, black, mypy/pyright, pytest, pip-audit). Use when editing .py files or a project with
  pyproject.toml, requirements.txt, setup.py, Pipfile, poetry.lock or uv.lock. Complements clean-code,
  testing, backend and secure-coding.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# Python

## Purpose

Help the agent write Python that reads as Python: simple functions and modules, data classes for
data, duck typing and protocols instead of interface hierarchies, exceptions for errors, and type
hints that help readers and checkers without turning Python into Java. General design rules live in
`clean-code` and `solid-principles`.

## When to use / When not to use

Use when `.py` files, `pyproject.toml`, `requirements*.txt`, `setup.py/cfg`, `Pipfile`,
`poetry.lock`, `uv.lock`, `tox.ini`, `noxfile.py` or `.python-version` exist.

Do not use for Jupyter-only exploratory analysis where the user wants speed over structure (apply
lightly), or for Cython/PyO3 extension internals.

## Workflow

1. Find the Python version: `requires-python` in `pyproject.toml`, `.python-version`, Dockerfile,
   CI matrix, `tox`/`nox` config. Write code for the **lowest** supported version.
2. Find the package manager (uv, Poetry, PDM, pip + requirements, Hatch) and use it — don't add a
   second one.
3. Read tool config in `pyproject.toml` (`[tool.ruff]`, `[tool.mypy]`, `[tool.pytest.ini_options]`).
4. Detect the framework (Django, FastAPI, Flask, pandas-heavy code) and follow its conventions.
5. Run formatter, linter, type checker and tests.

## Version-sensitive guidance

Verify against "What's New in Python 3.x" when unsure.

- **3.8+**: walrus `:=`, positional-only parameters `/`, `typing.Protocol`, `Literal`, `Final`,
  `TypedDict`.
- **3.9+**: built-in generics `list[int]`, `dict[str, int]`; `str.removeprefix`; `zoneinfo`.
- **3.10+**: `X | Y` unions in annotations, structural pattern matching (`match`/`case`),
  `ParamSpec`, `TypeAlias`, `dataclass(slots=True, kw_only=True)`.
- **3.11+**: `ExceptionGroup`/`except*`, `asyncio.TaskGroup`, `tomllib`, `typing.Self`,
  `add_note()` on exceptions, notable performance gains.
- **3.12+**: type parameter syntax `def first[T](xs: list[T]) -> T`, `type Alias = …` statement,
  `@typing.override`, f-string grammar relaxations.
- **3.13+**: `TypeIs`, type parameter defaults, experimental free-threaded build and JIT — do not
  assume a free-threaded runtime unless the project targets it explicitly.
- **3.14+**: deferred evaluation of annotations, template strings (t-strings); verify details in the
  release notes before using.

For older targets use `from __future__ import annotations` and `typing` equivalents (`Optional`,
`Union`, `List`) as the codebase does. Use `typing_extensions` for backports if already a dependency.

## Idioms and conventions

- **PEP 8 naming**: `snake_case` functions/variables/modules, `PascalCase` classes, `UPPER_SNAKE`
  constants, `_leading_underscore` for internal. No `get_`/`set_` methods — use attributes, then
  `@property` if logic is needed later.
- **Functions and modules first.** A module is already a namespace and a singleton. Use a class when
  it holds state plus behaviour, not as a bag of `@staticmethod`s.
- **Data**: `@dataclass` (often `frozen=True`) or `NamedTuple` for records; Pydantic/attrs/msgspec
  when the project already uses them (Pydantic at I/O boundaries for validation).
- **Duck typing + `Protocol`** for abstractions. Use `abc.ABC` only when you want enforced
  inheritance or shared implementation. No interface per class.
- **EAFP**: `try`/`except` specific exceptions over pre-checks when it reads better; never bare
  `except:` or `except Exception: pass`. Raise domain exceptions subclassing a project base error;
  chain with `raise … from err`.
- **Context managers** (`with`) for every resource; write your own with `contextlib.contextmanager`.
- **Iteration**: comprehensions and generators for simple transforms (not nested 3 levels deep);
  `enumerate`, `zip(strict=True)` (3.10+), `itertools`, `pathlib.Path` over `os.path`.
- **No mutable default arguments** (`def f(x=[])`) — use `None` and create inside.
- **Imports**: absolute imports, no wildcard; avoid import-time side effects; `if __name__ == "__main__":`
  for scripts.
- **Structure**: `src/` layout for libraries; packages by feature; `pyproject.toml` as the single
  config source.
- **Logging**: `logger = logging.getLogger(__name__)`; lazy formatting (`logger.info("x=%s", x)`);
  no `print` in libraries/services.
- **Async**: only where I/O concurrency is needed and the stack is async (FastAPI, aiohttp). Never
  call blocking I/O inside `async def`; use `asyncio.TaskGroup` (3.11+) for structured concurrency.
- **Dependency injection**: pass collaborators as parameters (with defaults) or use the framework's
  mechanism (FastAPI `Depends`, pytest fixtures). No DI container frameworks unless already present.

## Quality gates

Use what `pyproject.toml`/CI configures; typical set:

- Format: `ruff format` or `black` (+ `isort` or ruff's import sorting).
- Lint: `ruff check` (or flake8/pylint in older projects).
- Types: `mypy` or `pyright` (`basedpyright`); respect the configured strictness and don't add
  blanket `# type: ignore` — use `# type: ignore[code]` with a reason.
- Tests: `pytest` (with fixtures and `parametrize`); `unittest` only if the project uses it;
  `coverage`/`pytest-cov`.
- Security: `pip-audit` (or `uv`/Poetry audit plugins, Safety), `bandit` or ruff's `S` rules.

## Anti-patterns (including typical AI-generated code)

- Java-style classes: `AbstractUserServiceFactory`, getters/setters, an ABC per concrete class,
  `Manager`/`Helper` classes of static methods.
- Bare `except`, `except Exception` that logs and continues, returning `None` to signal errors.
- Type hints that lie (`-> dict` returning `None` sometimes) or `Any` everywhere; or, conversely,
  over-engineered generics in simple scripts.
- `isinstance` ladders where polymorphism or `match` (3.10+) is clearer — or `match` used for
  simple `if/else` (overuse).
- Mutable default arguments, `global` state, modifying a list while iterating it.
- String-building SQL, `eval`/`exec`, `pickle`/`yaml.load` on untrusted data, `subprocess` with
  `shell=True` and user input (see `secure-coding`).
- Using syntax newer than `requires-python` (e.g. `type X = …` in a 3.10 project).
- Re-implementing the standard library (`collections.Counter`, `functools.cache`, `pathlib`).
- Pinning nothing, or adding dependencies outside the project's package manager.

## Principle mapping

| Principle | Pythonic expression | When not to push it |
|---|---|---|
| SRP | Small functions and focused modules | Scripts may be one file. |
| OCP | Dispatch dicts, `functools.singledispatch`, plugins via entry points | `if/elif` for two or three stable cases is fine. |
| LSP | Subclasses/protocol implementers honour the same contract | — |
| ISP | Small `Protocol`s describing only what a function uses | Don't create protocols nobody else implements. |
| DIP | Parameters with defaults, callables as strategies, framework `Depends` | No containers; "just pass it in". |
| DRY | Functions, decorators, fixtures | Duplication across tests is often clearer than clever fixtures. |
| Zen of Python | "Simple is better than complex", "Explicit is better than implicit" | — |

## Output format

Report: Python version target and tooling detected, changes made, any new dependencies (via which
manager), and results of format, lint, type check, tests and audit.

## References

- [references/typing.md](references/typing.md) — open when adding or reviewing type hints,
  generics, protocols, or choosing between `TypedDict`, dataclasses and Pydantic.
