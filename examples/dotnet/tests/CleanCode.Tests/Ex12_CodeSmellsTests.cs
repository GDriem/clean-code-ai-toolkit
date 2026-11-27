using System.Globalization;

namespace CleanCode.Tests;

using After = CleanCode.After.Ex12_CodeSmells;
using Before = CleanCode.Before.Ex12_CodeSmells;

public sealed class Ex12_CodeSmellsTests
{
    [Theory]
    [InlineData(6, 0, false, true, "ES", "108.90")]    // loyal customer, Spanish VAT
    [InlineData(1, 2000, true, true, "FR", "108.00")]  // big spender + VIP, other VAT
    [InlineData(0, 0, false, false, "ES", "100.00")]   // tax exempt
    public void Same_total_before_and_after(int years, int spent, bool vip, bool applyTax, string country, string expected)
    {
        var log = new List<string>();
        var beforeTotal = new Before.OrderProcessor().ProcessOrder(
            new Before.Customer { Email = "ada@example.com", Country = country, YearsActive = years, TotalSpent = spent },
            "ada@example.com", "BOOK-1", 25m, "EUR", 4, vip, applyTax, sendEmail: false, log);

        Assert.True(After.Email.TryParse("ada@example.com", out var email));
        var customer = new After.Customer(email.Value, country, years, spent, IsVip: vip, IsTaxExempt: !applyTax);
        var line = new After.OrderLine(new After.Sku("BOOK-1"), new After.Money(25m, "EUR"), 4);
        var quote = After.OrderPricing.Quote(customer, line);

        // decimal is not allowed in attributes, and (decimal)108.9d is NOT exactly 108.9m: parse a string instead.
        var expectedTotal = decimal.Parse(expected, CultureInfo.InvariantCulture);
        Assert.Equal(expectedTotal, beforeTotal);
        Assert.Equal(expectedTotal, quote.Total.Amount);
        Assert.Equal("EUR", quote.Total.Currency);
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("@example.com")]
    [InlineData("ada@")]
    public void Invalid_email_magic_value_vs_impossible_state(string candidate)
    {
        var log = new List<string>();
        var beforeTotal = new Before.OrderProcessor().ProcessOrder(
            new Before.Customer(), candidate, "BOOK-1", 25m, "EUR", 1, false, true, false, log);

        Assert.Equal(-1m, beforeTotal); // caller must remember that -1 means "invalid"
        Assert.False(After.Email.TryParse(candidate, out _)); // an invalid Email cannot even be constructed
    }

    [Fact]
    public void Sending_email_is_no_longer_hidden_behind_a_flag()
    {
        var processor = new Before.OrderProcessor();
        processor.ProcessOrder(new Before.Customer { Country = "ES" }, "ada@example.com", "BOOK-1", 25m, "EUR", 1, false, true, sendEmail: true, []);
        Assert.Single(processor.SentEmails);

        Assert.True(After.Email.TryParse("ada@example.com", out var email));
        var customer = new After.Customer(email.Value, "ES", 0, 0m);
        var line = new After.OrderLine(new After.Sku("BOOK-1"), new After.Money(25m, "EUR"), 1);
        var message = After.OrderPricing.ConfirmationMessage(customer, line, After.OrderPricing.Quote(customer, line));
        Assert.Equal("ada@example.com: your order of 1 x BOOK-1 = 30.25 EUR", message);
    }

    [Fact]
    public void Money_refuses_to_mix_currencies() =>
        Assert.Throws<InvalidOperationException>(() => new After.Money(1m, "EUR") + new After.Money(1m, "USD"));

    [Fact]
    public void Order_line_rejects_non_positive_quantity() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new After.OrderLine(new After.Sku("X"), new After.Money(1m, "EUR"), 0));
}
