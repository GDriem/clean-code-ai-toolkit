using System.Globalization;

namespace CleanCode.After.Ex16_UnionTypes;

/// <summary>
/// Same deterministic rules as the "before" variants:
/// amount &lt;= 0 invalid; &gt; 1000 declined; &gt;= 500 pending review; otherwise approved.
/// </summary>
public sealed class PaymentProcessor(TimeProvider timeProvider)
{
    private static readonly TimeSpan ReviewWindow = TimeSpan.FromHours(24);

    public PaymentResult Process(decimal amount)
    {
        // Implicit conversions from each case type to the union keep the happy path readable.
        if (amount <= 0)
        {
            return new InvalidAmount(amount, "Amount must be positive");
        }

        if (amount > 1000)
        {
            return new PaymentDeclined("Insufficient funds");
        }

        if (amount >= 500)
        {
            return new PaymentPending($"REV-{Cents(amount)}", timeProvider.GetUtcNow() + ReviewWindow);
        }

        return new PaymentApproved($"AUTH-{Cents(amount)}", amount);

        // What is NOT here: a gateway timeout or a lost connection. Those are exceptional failures that this
        // method cannot handle, so they would surface as exceptions (HttpRequestException, TimeoutException...)
        // and be turned into a 500 ProblemDetails at the HTTP boundary. Unions model EXPECTED outcomes.
    }

    private static string Cents(decimal amount) => ((long)(amount * 100)).ToString(CultureInfo.InvariantCulture);
}
