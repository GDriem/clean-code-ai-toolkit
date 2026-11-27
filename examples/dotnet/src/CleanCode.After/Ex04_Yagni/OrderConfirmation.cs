using System.Globalization;

namespace CleanCode.After.Ex04_Yagni;

public sealed record EmailMessage(string Subject, string Body);

public static class OrderConfirmation
{
    public static EmailMessage ComposeEmail(string orderId, decimal total) => new(
        Subject: $"Order {orderId} confirmed",
        Body: string.Create(CultureInfo.InvariantCulture, $"Order {orderId} confirmed. Total: {total:0.00}"));
}
