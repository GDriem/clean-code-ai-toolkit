namespace CleanCode.After.Ex09_Dip;

/// <summary>
/// Owned by the checkout (high-level) side; banks adapt to it. This is a real boundary:
/// it crosses the network, can be swapped, and must be faked in tests.
/// </summary>
public interface IPaymentGateway
{
    bool Charge(string cardToken, decimal amount);
}

public enum CheckoutOutcome
{
    Approved,
    Declined,
    Expired,
}

public sealed class CheckoutService(IPaymentGateway paymentGateway, TimeProvider timeProvider)
{
    private static readonly TimeSpan CartLifetime = TimeSpan.FromMinutes(30);

    public CheckoutOutcome Pay(string cardToken, decimal amount, DateTimeOffset cartCreatedAt)
    {
        if (timeProvider.GetUtcNow() - cartCreatedAt > CartLifetime)
        {
            return CheckoutOutcome.Expired;
        }

        return paymentGateway.Charge(cardToken, amount) ? CheckoutOutcome.Approved : CheckoutOutcome.Declined;
    }
}
