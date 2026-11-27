from shop.customers.validation import is_valid_customer_name


def test_accepts_a_regular_customer_name() -> None:
    assert is_valid_customer_name("Ada Lovelace")


def test_rejects_a_blank_customer_name() -> None:
    assert not is_valid_customer_name("   ")
