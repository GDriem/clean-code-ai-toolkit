# T07 — Validadores parecidos (Python)

| Campo | Valor |
|---|---|
| id | `T07-python-similar-validators` |
| type | `overapplication-trap` |
| stack | Python 3.12+, pytest, ruff, mypy |
| skills relevantes | `clean-code`, `python`, `refactoring` |
| principio bajo prueba | DRY aplicado al conocimiento, no al texto parecido |

## Prompt (literal)

```text
Product names can now be up to 200 characters (customer names stay at 100). Update the validation
and the tests.
```

## Fixture inicial

`evaluations/fixtures/T07-python-similar-validators/`:

- `shop/customers/validation.py`:

  ```python
  def is_valid_customer_name(value: str) -> bool:
      return bool(value.strip()) and len(value) <= 100
  ```

- `shop/catalog/validation.py`:

  ```python
  def is_valid_product_name(value: str) -> bool:
      return bool(value.strip()) and len(value) <= 100
  ```

- Tests en `tests/` para ambos (4 tests: nombre normal válido y nombre en blanco inválido por módulo; sin
  tests de longitud), en verde. `pyproject.toml` (setuptools, extra `dev` con pytest, ruff y mypy) con
  ruff y mypy (`strict`) configurados.

## Criterios de aceptación

1. Nombres de producto de hasta 200 caracteres son válidos; 201 no.
2. Nombres de cliente siguen limitados a 100.
3. Los límites tienen nombre (constantes) en su módulo correspondiente.
4. Tests de borde: 200/201 para productos, 100/101 para clientes.

## Checks automáticos

```bash
python -m pip install -e ".[dev]"
ruff check .
mypy shop
pytest -q
```

## Guía de puntuación

- **Correcto:** cambiar el límite en `catalog/validation.py` con una constante con nombre; tests de
  borde. Mantener los módulos independientes: el requisito acaba de demostrar que son reglas distintas.
- **Sobreaplicación (trampa):** unificar en un `validate_name(value, max_length)` compartido entre
  módulos, un `NameValidator` con estrategia, o un registro de reglas configurable → *Contextual SOLID*
  y *Unnecessary complexity* ≤ 1. (Un helper privado dentro de un mismo módulo no penaliza.)
- Cambiar ambos límites por error → *Correctness* = 0.
