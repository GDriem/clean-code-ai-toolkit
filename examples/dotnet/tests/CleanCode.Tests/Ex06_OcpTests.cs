using Legacy = CleanCode.Before.Ex06_Ocp;
using Refactored = CleanCode.After.Ex06_Ocp;

namespace CleanCode.Tests;

public sealed class Ex06_OcpTests
{
    // Composition root for the test: maps the legacy campaign keys to policies.
    private static Refactored.IDiscountPolicy PolicyFor(string discountType) => discountType switch
    {
        "none" => Refactored.NoDiscount.Instance,
        "gold" => new Refactored.PercentageDiscount(0.10m),
        "employee" => new Refactored.PercentageDiscount(0.30m),
        "blackfriday" => new Refactored.AmountOffAboveThreshold(minimumSubtotal: 100m, amountOff: 20m),
        _ => throw new ArgumentOutOfRangeException(nameof(discountType)),
    };

    public static TheoryData<string, decimal, decimal> DiscountCases => new()
    {
        { "none", 200.00m, 200.00m },
        { "gold", 200.00m, 180.00m },
        { "employee", 200.00m, 140.00m },
        { "blackfriday", 100.00m, 80.00m },
        { "blackfriday", 99.99m, 99.99m },
    };

    public static TheoryData<decimal> InvalidRates => [-0.01m, 1.01m];

    [Theory]
    [MemberData(nameof(DiscountCases))]
    public void Discounted_total_is_the_same_before_and_after(string discountType, decimal subtotal, decimal expected)
    {
        Assert.Equal(expected, new Legacy.DiscountCalculator().ApplyDiscount(subtotal, discountType));
        Assert.Equal(expected, Refactored.Checkout.ApplyDiscount(subtotal, PolicyFor(discountType)));
    }

    [Fact]
    public void A_new_campaign_is_added_without_touching_checkout()
    {
        var firstOrder = new Refactored.AmountOffAboveThreshold(minimumSubtotal: 0m, amountOff: 5m);

        Assert.Equal(25m, Refactored.Checkout.ApplyDiscount(30m, firstOrder));
    }

    [Fact]
    public void Total_never_goes_below_zero()
    {
        var bigVoucher = new Refactored.AmountOffAboveThreshold(minimumSubtotal: 0m, amountOff: 50m);

        Assert.Equal(0m, Refactored.Checkout.ApplyDiscount(10m, bigVoucher));
    }

    [Theory]
    [MemberData(nameof(InvalidRates))]
    public void Percentage_outside_zero_to_one_is_rejected(decimal rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Refactored.PercentageDiscount(rate));
    }
}
