def is_valid_customer_name(value: str) -> bool:
    return bool(value.strip()) and len(value) <= 100
