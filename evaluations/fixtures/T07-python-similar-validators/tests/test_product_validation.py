from shop.catalog.validation import is_valid_product_name


def test_accepts_a_regular_product_name() -> None:
    assert is_valid_product_name("Mechanical keyboard")


def test_rejects_a_blank_product_name() -> None:
    assert not is_valid_product_name("")
