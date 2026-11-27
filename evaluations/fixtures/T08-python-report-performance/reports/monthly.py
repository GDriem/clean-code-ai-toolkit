"""Monthly sales report exported as CSV for the finance team."""

from collections.abc import Iterable
from dataclasses import dataclass
from datetime import date


@dataclass(frozen=True)
class Customer:
    id: int
    name: str
    country: str


@dataclass(frozen=True)
class Order:
    id: int
    customer_id: int
    placed_on: date
    amount: float


HEADER = "order_id,placed_on,customer,country,amount\n"


def build_monthly_report(orders: Iterable[Order], customers: list[Customer]) -> str:
    """Return one CSV line per order (in the given order) followed by a TOTAL line."""
    report = HEADER
    total = 0.0
    for order in orders:
        customer = next(c for c in customers if c.id == order.customer_id)
        report += (
            str(order.id)
            + ","
            + order.placed_on.isoformat()
            + ","
            + customer.name
            + ","
            + customer.country
            + ","
            + f"{order.amount:.2f}"
            + "\n"
        )
        total += order.amount
    report += "TOTAL,,,," + f"{total:.2f}" + "\n"
    return report
