# reports

Monthly sales report (CSV) for the finance team.

- `reports/monthly.py` — `build_monthly_report(orders, customers)`.
- `tests/test_monthly.py` — exact-output tests (golden file `tests/golden/report.csv`).
- `tests/bench_monthly.py` — benchmark with 50 000 orders and 10 000 customers (fixed seed). It is not
  collected by a plain `pytest -q`; run it explicitly.
- `checks/compare_bench.py` — compares two pytest-benchmark JSON files.

## Build and test

Requires Python 3.12+. Use a virtual environment:

```bash
python -m venv .venv
. .venv/bin/activate            # Windows: .venv\Scripts\activate
python -m pip install -e ".[dev]"
pytest -q
pytest tests/bench_monthly.py --benchmark-json=bench-before.json   # slow with the current code
```
