from datetime import date
from pathlib import Path

from dataset import make_dataset

from reports.monthly import Customer, Order, build_monthly_report

GOLDEN = Path(__file__).parent / "golden" / "report.csv"


def test_report_matches_golden_file() -> None:
    orders, customers = make_dataset(order_count=300, customer_count=40, seed=2026)

    report = build_monthly_report(orders, customers)

    assert report == GOLDEN.read_text(encoding="utf-8")


def test_small_report_lists_orders_in_input_order_and_total() -> None:
    customers = [Customer(1, "Ada", "ES"), Customer(2, "Grace", "UY")]
    orders = [
        Order(10, 2, date(2026, 10, 3), 19.9),
        Order(11, 1, date(2026, 10, 1), 5.0),
    ]

    report = build_monthly_report(orders, customers)

    assert report == (
        "order_id,placed_on,customer,country,amount\n"
        "10,2026-10-03,Grace,UY,19.90\n"
        "11,2026-10-01,Ada,ES,5.00\n"
        "TOTAL,,,,24.90\n"
    )
