using System.Globalization;

namespace CleanCode.After.Ex17_PatternMatching;

public static class PaymentFees
{
    private const decimal CardFeeCap = 15m;

    // Tuple + type + property + relational patterns: the fee table reads like the business rule.
    public static decimal CalculateFee(PaymentMethod method, decimal amount) => (method, amount) switch
    {
        (Card { Brand: "AMEX" }, _) => Round(amount * 0.035m),
        (Card, >= 1000m) => CardFeeCap,
        (Card, _) => Round(amount * 0.015m),
        (BankTransfer, < 100m) => 1m,
        (BankTransfer, _) => 0m,
        (Wallet { Provider: "PayPal" }, _) => Round((amount * 0.029m) + 0.30m),
        (Wallet, _) => Round(amount * 0.02m),
        (GiftCard, _) => 0m,
        // No "_ => throw": the closed hierarchy makes this switch exhaustive. Add a new payment method
        // and the compiler points at every switch that must handle it.
    };

    public static string Describe(PaymentMethod method) => method switch
    {
        Card { Last4: var last4 } => $"Card ending {last4}",
        BankTransfer { Iban: [var a, var b, var c, var d, ..] } => $"Transfer from {a}{b}{c}{d}****",
        BankTransfer => "Transfer",
        Wallet { Provider: var provider } => $"{provider} wallet",
        GiftCard => "Gift card",
    };

    // List patterns describe the SHAPE of the data instead of index arithmetic.
    public static string SummarizeSkus(IReadOnlyList<string> skus) => skus switch
    {
        [] => "empty order",
        [var only] => $"single item: {only}",
        [var first, var second] => $"two items: {first}, {second}",
        [var first, .., var last] => string.Create(CultureInfo.InvariantCulture, $"{skus.Count} items: {first} ... {last}"),
    };

    private static decimal Round(decimal value) => Math.Round(value, 2);
}
