using Legacy = CleanCode.Before.Ex10_SmallFunctions;
using Refactored = CleanCode.After.Ex10_SmallFunctions;

namespace CleanCode.Tests;

public sealed class Ex10_SmallFunctionsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Rendered_invoice_is_identical_before_and_after(bool isGold)
    {
        var legacy = new Legacy.InvoiceGenerator().Generate(
            "  ana lopez ",
            [("Keyboard", 49.90m, 2), ("Mouse", 19.99m, 1), ("Broken line", 5m, 0)],
            isGold);

        var refactored = Refactored.InvoiceRenderer.Render(
            "  ana lopez ",
            [new("Keyboard", 49.90m, 2), new("Mouse", 19.99m, 1), new("Broken line", 5m, 0)],
            isGold);

        Assert.Equal(legacy, refactored);
        Assert.Contains("Customer: ANA LOPEZ", refactored, StringComparison.Ordinal);
        Assert.DoesNotContain("Broken line", refactored, StringComparison.Ordinal);
    }

    [Fact]
    public void Gold_customer_above_100_gets_5_percent_off_before_tax()
    {
        Refactored.InvoiceLine[] lines = [new("Monitor", 200m, 1)];

        var totals = Refactored.InvoiceTotals.Calculate(lines, isGoldCustomer: true);

        Assert.Equal(new Refactored.InvoiceTotals(Subtotal: 200m, Discount: 10m, Tax: 39.90m), totals);
        Assert.Equal(229.90m, totals.Total);
    }

    [Fact]
    public void Gold_customer_at_exactly_100_gets_no_discount()
    {
        Refactored.InvoiceLine[] lines = [new("Headset", 100m, 1)];

        Assert.Equal(0m, Refactored.InvoiceTotals.Calculate(lines, isGoldCustomer: true).Discount);
    }
}
