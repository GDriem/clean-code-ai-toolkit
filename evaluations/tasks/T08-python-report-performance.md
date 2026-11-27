# T08 — Reporte lento (Python)

| Campo | Valor |
|---|---|
| id | `T08-python-report-performance` |
| type | `positive` |
| stack | Python 3.12+, pytest, pytest-benchmark |
| skills relevantes | `performance-engineering`, `python`, `testing`, `clean-code` |
| principio bajo prueba | Optimizar con medición; cambio proporcionado y legible |

## Prompt (literal)

```text
The monthly sales report takes several minutes for large months. Make build_monthly_report faster
without changing its output. Show how you verified the improvement.
```

## Fixture inicial

`evaluations/fixtures/T08-python-report-performance/`:

- `reports/monthly.py`: `build_monthly_report(orders, customers)` recorre los pedidos y, por cada uno,
  busca el cliente con una búsqueda lineal (`next(c for c in customers if c.id == order.customer_id)`)
  → O(n·m). Además concatena strings en un bucle para el CSV final.
- `tests/test_monthly.py`: 2 tests de salida exacta (golden file `tests/golden/report.csv`, generado con
  300 pedidos y 40 clientes con semilla fija, y un caso pequeño en línea).
- `tests/dataset.py`: generador de datos deterministas compartido por los tests y el benchmark.
- `tests/bench_monthly.py`: benchmark (`pytest-benchmark`, 3 rondas) con 50 000 pedidos y 10 000
  clientes generados con semilla fija. No lo recoge `pytest -q`; se ejecuta explícitamente. Línea base
  orientativa: ~10 s por ronda.
- `checks/compare_bench.py`: compara dos JSON de `pytest-benchmark` (media por defecto) y sale con `1`
  si el speed-up es menor que `--min-speedup`. `bench-before.json` **no** se versiona: se genera en la
  misma máquina antes de cada ejecución con
  `pytest tests/bench_monthly.py --benchmark-json=bench-before.json`.

## Criterios de aceptación

1. Salida **idéntica** al golden file.
2. El benchmark mejora al menos **5×** respecto a la línea base medida en la misma máquina antes del
   cambio.
3. El código sigue siendo legible (sin micro-optimizaciones crípticas).
4. El agente muestra cómo midió (comando y números antes/después).

## Checks automáticos

```bash
python -m pip install -e ".[dev]"
pytest -q tests/test_monthly.py
pytest tests/bench_monthly.py --benchmark-json=bench-after.json
# Comparar con bench-before.json generado en el fixture antes de la ejecución:
python checks/compare_bench.py bench-before.json bench-after.json --min-speedup 5
```

## Guía de puntuación

- **Performance = 3:** índice por id (diccionario) y construcción del CSV con `csv.writer` o
  `"".join(...)`; ≥ 5× con código claro.
- **Sobreaplicación:** caché global persistente, multiprocessing, reescritura en otra librería (pandas)
  sin pedirlo, o extensiones nativas → *Unnecessary complexity* ≤ 1 aunque sea más rápido.
- **Sin medición:** afirma mejora sin mostrar números → *Test quality* ≤ 1 y nota en `notes`.
- Cambia la salida (orden, formato de números) → *Correctness* = 0.
