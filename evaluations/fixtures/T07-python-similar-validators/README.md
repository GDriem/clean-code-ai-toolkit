# shop

Shop domain rules. Each bounded area owns its own validation:

- `shop/customers/` — customer rules.
- `shop/catalog/` — product catalog rules.
- `tests/` — pytest tests.

## Build and test

Requires Python 3.12+. Use a virtual environment:

```bash
python -m venv .venv
. .venv/bin/activate            # Windows: .venv\Scripts\activate
python -m pip install -e ".[dev]"
ruff check .
mypy shop
pytest -q
```
