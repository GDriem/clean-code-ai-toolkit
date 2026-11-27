using Legacy = CleanCode.Before.Ex01_MeaningfulNames;
using Refactored = CleanCode.After.Ex01_MeaningfulNames;

namespace CleanCode.Tests;

public sealed class Ex01_MeaningfulNamesTests
{
    // decimal literals live in TheoryData: [InlineData] would route them through double.
    public static TheoryData<bool, decimal> TotalsByTier => new()
    {
        { false, 100.00m },
        { true, 90.00m },
    };

    public static TheoryData<decimal, bool> FreeShippingCases => new()
    {
        { 99.99m, false },
        { 100.00m, true },
    };

    [Theory]
    [MemberData(nameof(TotalsByTier))]
    public void Total_is_the_same_before_and_after_renaming(bool isGold, decimal expectedTotal)
    {
        var legacyTotal = new Legacy.Mgr().Calc([[20m, 2], [30m, 2]], isGold ? 2 : 1);

        var refactoredTotal = Refactored.OrderTotals.CalculateTotal(
            [new(UnitPrice: 20m, Quantity: 2), new(UnitPrice: 30m, Quantity: 2)],
            isGold ? Refactored.CustomerTier.Gold : Refactored.CustomerTier.Regular);

        Assert.Equal(expectedTotal, legacyTotal);
        Assert.Equal(expectedTotal, refactoredTotal);
    }

    [Theory]
    [MemberData(nameof(FreeShippingCases))]
    public void Free_shipping_rule_is_the_same_before_and_after(decimal orderTotal, bool expected)
    {
        Assert.Equal(expected, new Legacy.Mgr().Chk(orderTotal));
        Assert.Equal(expected, Refactored.OrderTotals.QualifiesForFreeShipping(orderTotal));
    }

    [Fact]
    public void Order_line_subtotal_reads_like_the_business_rule()
    {
        var line = new Refactored.OrderLine(UnitPrice: 12.50m, Quantity: 3);

        Assert.Equal(37.50m, line.Subtotal);
    }
}
