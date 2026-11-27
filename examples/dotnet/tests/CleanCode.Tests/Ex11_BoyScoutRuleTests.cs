namespace CleanCode.Tests;

using After = CleanCode.After.Ex11_BoyScoutRule;
using Before = CleanCode.Before.Ex11_BoyScoutRule;

public sealed class Ex11_BoyScoutRuleTests
{
    public static TheoryData<(string Sku, decimal Price, int Quantity)[], string, decimal> Scenarios => new()
    {
        { [("A", 10m, 2)], "ES", 29.19m },                 // small order pays shipping
        { [("A", 50m, 3)], "PT", 175.28m },                // volume discount + free shipping, banker's rounding
        { [("A", 30m, 2), ("B", 20m, 1)], "FR", 100.99m }, // several lines
        { [("A", 120m, 1)], "US", 118.99m },               // unknown country: no VAT
    };

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void Before_and_after_compute_the_same_total((string Sku, decimal Price, int Quantity)[] lines, string country, decimal expected)
    {
        var before = new Before.InvoiceCalculator().Calc([.. lines], country);
        var after = After.InvoiceCalculator.CalculateTotal(
            [.. lines.Select(l => new After.InvoiceLine(l.Sku, l.Price, l.Quantity))], country);

        Assert.Equal(expected, before);
        Assert.Equal(expected, after);
    }
}
