namespace Shop.Pricing.Tests;

public sealed class OrderPricingTests
{
    [Fact]
    public void Vip_customer_gets_ten_percent_off()
    {
        var customer = new Customer("c-1", IsVip: true, IsStudent: false);

        var total = OrderPricing.ApplyDiscount(200m, customer);

        Assert.Equal(180m, total);
    }

    [Fact]
    public void Regular_customer_pays_the_subtotal()
    {
        var customer = new Customer("c-2", IsVip: false, IsStudent: false);

        var total = OrderPricing.ApplyDiscount(200m, customer);

        Assert.Equal(200m, total);
    }
}
