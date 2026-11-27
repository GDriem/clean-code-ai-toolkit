namespace Payments;

/// <summary>Thrown when the card processor declines a charge (insufficient funds, expired card, ...).</summary>
public sealed class PaymentDeclinedException : Exception
{
    public PaymentDeclinedException()
        : this("unknown")
    {
    }

    public PaymentDeclinedException(string reason)
        : base($"Payment declined: {reason}")
    {
        Reason = reason;
    }

    public PaymentDeclinedException(string reason, Exception innerException)
        : base($"Payment declined: {reason}", innerException)
    {
        Reason = reason;
    }

    public string Reason { get; }
}
