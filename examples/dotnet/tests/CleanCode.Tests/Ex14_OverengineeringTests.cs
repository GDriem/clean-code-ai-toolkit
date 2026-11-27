namespace CleanCode.Tests;

using After = CleanCode.After.Ex14_Overengineering;
using Before = CleanCode.Before.Ex14_Overengineering;

public sealed class Ex14_OverengineeringTests
{
    [Theory]
    [InlineData(50, null, 50)]
    [InlineData(100, null, 90)]
    [InlineData(120, "WELCOME5", 103)]
    [InlineData(3, "WELCOME5", 0)]
    [InlineData(50, "welcome5", 50)] // coupons are case-sensitive in both versions
    public void Enterprise_framework_and_one_function_agree(int subtotal, string? coupon, int expected)
    {
        var service = new Before.DiscountCalculationService(
            new Before.DiscountStrategyFactory(new Before.GenericRepository<Before.IDiscountStrategy>()));

        var before = service.CalculateDiscountedTotal(new Before.DiscountContext { Subtotal = subtotal, CouponCode = coupon! });
        var after = After.Discounts.ApplyTo(subtotal, coupon);

        Assert.Equal(expected, before);
        Assert.Equal(expected, after);
    }
}
