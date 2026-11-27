namespace Shop.Pricing;

public static class OrderPricing
{
    public static decimal ApplyDiscount(decimal subtotal, Customer customer) =>
        customer.IsVip ? subtotal * 0.90m : subtotal;
}
