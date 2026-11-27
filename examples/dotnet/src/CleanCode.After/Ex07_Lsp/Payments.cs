using System.Globalization;

namespace CleanCode.After.Ex07_Lsp;

/// <summary>
/// Contract: every payment can be reversed, and reversing never throws.
/// HOW it is reversed (money back to card, store credit...) is the subtype's business.
/// </summary>
public abstract record Payment(decimal Amount)
{
    public abstract string Reverse();
}

public sealed record CardPayment(decimal Amount) : Payment(Amount)
{
    public override string Reverse() =>
        string.Create(CultureInfo.InvariantCulture, $"Refunded {Amount:0.00} to card");
}

public sealed record GiftCardPayment(decimal Amount) : Payment(Amount)
{
    public override string Reverse() =>
        string.Create(CultureInfo.InvariantCulture, $"Issued {Amount:0.00} as store credit");
}

public static class RefundService
{
    // No type checks: any Payment is substitutable for any other.
    public static IReadOnlyList<string> RefundOrder(IEnumerable<Payment> payments) =>
        [.. payments.Select(payment => payment.Reverse())];
}
