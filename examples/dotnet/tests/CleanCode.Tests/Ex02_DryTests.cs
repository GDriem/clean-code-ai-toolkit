using Legacy = CleanCode.Before.Ex02_Dry;
using Refactored = CleanCode.After.Ex02_Dry;

namespace CleanCode.Tests;

public sealed class Ex02_DryTests
{
    public static TheoryData<decimal, decimal> TotalsWithTax => new()
    {
        { 100.00m, 121.00m },
        { 19.99m, 24.19m },
        { 0.00m, 0.00m },
    };

    public static TheoryData<decimal, string> TaxLines => new()
    {
        { 100.00m, "VAT (21%): 21.00" },
        { 19.99m, "VAT (21%): 4.20" },
    };

    public static TheoryData<decimal> Subtotals => [12.34m, 999.99m];

    [Theory]
    [MemberData(nameof(TotalsWithTax))]
    public void Total_with_tax_is_the_same_before_and_after(decimal subtotal, decimal expectedTotal)
    {
        Assert.Equal(expectedTotal, new Legacy.OrderPricing().TotalWithTax(subtotal));
        Assert.Equal(expectedTotal, Refactored.OrderPricing.TotalWithTax(subtotal));
    }

    [Theory]
    [MemberData(nameof(TaxLines))]
    public void Tax_line_is_the_same_before_and_after(decimal subtotal, string expectedLine)
    {
        Assert.Equal(expectedLine, new Legacy.InvoicePrinter().TaxLine(subtotal));
        Assert.Equal(expectedLine, Refactored.InvoicePrinter.TaxLine(subtotal));
    }

    [Theory]
    [MemberData(nameof(Subtotals))]
    public void Order_total_and_invoice_tax_line_always_agree(decimal subtotal)
    {
        var tax = Refactored.OrderPricing.TotalWithTax(subtotal) - subtotal;

        Assert.EndsWith(tax.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), Refactored.InvoicePrinter.TaxLine(subtotal));
    }

    [Theory]
    [InlineData("AB12CD34", true)]
    [InlineData("ab12cd34", false)]
    [InlineData("AB12CD3", false)]
    [InlineData("AB12-D34", false)]
    [InlineData(null, false)]
    public void Sku_and_coupon_validation_is_the_same_before_and_after(string? code, bool expected)
    {
        Assert.Equal(expected, new Legacy.Catalog().CanAddProduct(code!));
        Assert.Equal(expected, new Legacy.Marketing().CanRedeemCoupon(code!));
        Assert.Equal(expected, Refactored.Sku.IsValid(code));
        Assert.Equal(expected, Refactored.CouponCode.IsValid(code));
    }
}
