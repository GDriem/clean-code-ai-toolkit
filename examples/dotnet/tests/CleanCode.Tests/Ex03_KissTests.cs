using Legacy = CleanCode.Before.Ex03_Kiss;
using Refactored = CleanCode.After.Ex03_Kiss;

namespace CleanCode.Tests;

public sealed class Ex03_KissTests
{
    public static TheoryData<decimal, bool, decimal> ShippingCases => new()
    {
        { 10.00m, false, 4.99m },
        { 49.99m, false, 4.99m },
        { 50.00m, false, 0.00m },
        { 10.00m, true, 0.00m },
        { 80.00m, true, 0.00m },
    };

    [Theory]
    [MemberData(nameof(ShippingCases))]
    public void Shipping_fee_is_the_same_before_and_after(decimal subtotal, bool isPremium, decimal expectedFee)
    {
        Assert.Equal(expectedFee, new Legacy.ShippingRuleEngine().ShippingFee(subtotal, isPremium));
        Assert.Equal(expectedFee, Refactored.Shipping.Fee(subtotal, isPremium));
    }

    [Fact]
    public void Premium_members_always_ship_for_free()
    {
        Assert.True(Refactored.Shipping.IsFree(subtotal: 0.01m, isPremiumMember: true));
    }
}
