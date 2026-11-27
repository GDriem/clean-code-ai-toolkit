namespace CleanCode.Tests;

using After = CleanCode.After.Ex17_PatternMatching;
using Before = CleanCode.Before.Ex17_PatternMatching;

public sealed class Ex17_PatternMatchingTests
{
    public static TheoryData<string, decimal, decimal> FeeScenarios => new()
    {
        { "card:AMEX", 200m, 7.00m },
        { "card:VISA", 200m, 3.00m },
        { "card:VISA", 1000m, 15m },
        { "bank", 50m, 1m },
        { "bank", 100m, 0m },
        { "wallet:PayPal", 100m, 3.20m },
        { "wallet:ApplePay", 100m, 2.00m },
        { "gift", 80m, 0m },
    };

    [Theory]
    [MemberData(nameof(FeeScenarios))]
    public void Same_fee_before_and_after(string method, decimal amount, decimal expected)
    {
        Assert.Equal(expected, new Before.PaymentFees().CalculateFee(BeforeMethod(method), amount));
        Assert.Equal(expected, After.PaymentFees.CalculateFee(AfterMethod(method), amount));
    }

    [Theory]
    [InlineData("card:VISA", "Card ending 4242")]
    [InlineData("bank", "Transfer from ES91****")]
    [InlineData("wallet:PayPal", "PayPal wallet")]
    [InlineData("gift", "Gift card")]
    public void Same_description_before_and_after(string method, string expected)
    {
        Assert.Equal(expected, new Before.PaymentFees().Describe(BeforeMethod(method)));
        Assert.Equal(expected, After.PaymentFees.Describe(AfterMethod(method)));
    }

    [Theory]
    [InlineData(new string[0], "empty order")]
    [InlineData(new[] { "A" }, "single item: A")]
    [InlineData(new[] { "A", "B" }, "two items: A, B")]
    [InlineData(new[] { "A", "B", "C", "D" }, "4 items: A ... D")]
    public void List_patterns_match_the_legacy_index_logic(string[] skus, string expected)
    {
        Assert.Equal(expected, new Before.PaymentFees().SummarizeSkus(skus));
        Assert.Equal(expected, After.PaymentFees.SummarizeSkus(skus));
    }

    private static Before.PaymentMethod BeforeMethod(string spec) => spec.Split(':') switch
    {
        ["card", var brand] => new Before.Card { Brand = brand, Last4 = "4242" },
        ["bank"] => new Before.BankTransfer { Iban = "ES9121000418450200051332" },
        ["wallet", var provider] => new Before.Wallet { Provider = provider },
        _ => new Before.GiftCard { Balance = 100m },
    };

    private static After.PaymentMethod AfterMethod(string spec) => spec.Split(':') switch
    {
        ["card", var brand] => new After.Card(brand, "4242"),
        ["bank"] => new After.BankTransfer("ES9121000418450200051332"),
        ["wallet", var provider] => new After.Wallet(provider),
        _ => new After.GiftCard(100m),
    };
}
