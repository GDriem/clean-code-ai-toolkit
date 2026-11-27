using System.Globalization;

namespace CleanCode.Tests;

using After = CleanCode.After.Ex18_ModernPerformance;
using Before = CleanCode.Before.Ex18_ModernPerformance;

/// <summary>Performance refactorings must not change behaviour: same outputs, then measure (see benchmarks).</summary>
public sealed class Ex18_ModernPerformanceTests
{
    private static readonly (string Sku, decimal Price, int Quantity)[] Lines =
    [
        ("BOOK", 35.00m, 2),
        ("MUG", 12.50m, 1),
        ("RETURNED", 9.99m, 0),
        ("STICKER", 3.99m, 10),
    ];

    private static Before.OrderLine[] BeforeLines => [.. Lines.Select(l => new Before.OrderLine(l.Sku, l.Price, l.Quantity))];

    private static After.OrderLine[] AfterLines => [.. Lines.Select(l => new After.OrderLine(l.Sku, l.Price, l.Quantity))];

    [Fact]
    public void Csv_export_is_identical()
    {
        const string expected =
            "sku,quantity,unit_price,line_total\nBOOK,2,35.00,70.00\nMUG,1,12.50,12.50\nRETURNED,0,9.99,0.00\nSTICKER,10,3.99,39.90\n";

        Assert.Equal(expected, Before.OrderExports.BuildCsv(BeforeLines));
        Assert.Equal(expected, After.OrderExports.BuildCsv(AfterLines));
    }

    [Theory]
    [InlineData(2026, 123, "ORD-2026-000123")]
    [InlineData(2026, 0, "ORD-2026-000000")]
    [InlineData(2027, 1234567, "ORD-2027-1234567")]
    public void Order_reference_round_trips(int year, int number, string expected)
    {
        Assert.Equal(expected, Before.OrderExports.FormatOrderReference(year, number));
        Assert.Equal(expected, After.OrderExports.FormatOrderReference(year, number));
        Assert.Equal(number, Before.OrderExports.ParseOrderNumber(expected));
        Assert.Equal(number, After.OrderExports.ParseOrderNumber(expected));
    }

    [Theory]
    [InlineData("ES", "0.21")]
    [InlineData("de", "0.19")]
    [InlineData("US", "0")]
    public void Tax_lookup_is_identical(string country, string expected)
    {
        var rate = decimal.Parse(expected, CultureInfo.InvariantCulture);
        Assert.Equal(rate, Before.TaxRates.For(country));
        Assert.Equal(rate, After.TaxRates.For(country));
    }

    [Fact]
    public void Linq_and_loop_sum_agree() =>
        Assert.Equal(Before.OrderMath.SumPaidLines(BeforeLines), After.OrderMath.SumPaidLines(AfterLines));

    [Fact]
    public void Presized_collection_expression_has_same_content()
    {
        var after = After.OrderMath.SkusOf(AfterLines);

        Assert.Equal(Before.OrderMath.SkusOf(BeforeLines), after);
        Assert.True(after.Capacity >= Lines.Length);
    }
}
