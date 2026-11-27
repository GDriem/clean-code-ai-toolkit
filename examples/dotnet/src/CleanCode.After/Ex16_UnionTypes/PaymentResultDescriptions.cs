namespace CleanCode.After.Ex16_UnionTypes;

public static class PaymentResultDescriptions
{
    // Exhaustive: no "_ =>" default arm is needed (or wanted). Delete any arm and the build fails with CS8509.
    // A default(PaymentResult) would hold null contents; we never create one, so no "null =>" arm is needed here.
    public static string Describe(PaymentResult result) => result switch
    {
        PaymentApproved approved => $"approved:{approved.AuthorizationCode}",
        PaymentDeclined declined => $"declined:{declined.Reason}",
        InvalidAmount => "invalid",
        PaymentPending pending => $"pending:{pending.ReviewReference}",
    };

    /// <summary>Pattern combinators ("or") also count towards exhaustiveness.</summary>
    public static bool NeedsCustomerAction(PaymentResult result) => result switch
    {
        PaymentDeclined or InvalidAmount => true,
        PaymentApproved or PaymentPending => false,
    };
}
