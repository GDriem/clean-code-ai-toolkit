"""Benchmark: run explicitly with `pytest tests/bench_monthly.py` (not collected by `pytest -q`)."""

from typing import Any

from dataset import make_dataset

from reports.monthly import build_monthly_report


def test_build_monthly_report_large_month(benchmark: Any) -> None:
    orders, customers = make_dataset(order_count=50_000, customer_count=10_000, seed=42)

    report = benchmark.pedantic(
        build_monthly_report, args=(orders, customers), rounds=3, iterations=1
    )

    assert report.count("\n") == 50_000 + 2
