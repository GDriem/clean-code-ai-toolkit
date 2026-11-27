"""Deterministic sample data shared by the golden test and the benchmark."""

import random
from datetime import date

from reports.monthly import Customer, Order

COUNTRIES = ["AR", "BR", "CL", "CO", "ES", "MX", "PE", "UY"]


def make_dataset(order_count: int, customer_count: int, seed: int) -> tuple[list[Order], list[Customer]]:
    rng = random.Random(seed)
    customers = [
        Customer(id=customer_id, name=f"Customer {customer_id:05d}", country=rng.choice(COUNTRIES))
        for customer_id in range(1, customer_count + 1)
    ]
    rng.shuffle(customers)
    orders = [
        Order(
            id=order_id,
            customer_id=rng.randint(1, customer_count),
            placed_on=date(2026, 10, rng.randint(1, 31)),
            amount=round(rng.uniform(5, 500), 2),
        )
        for order_id in range(1, order_count + 1)
    ]
    return orders, customers
