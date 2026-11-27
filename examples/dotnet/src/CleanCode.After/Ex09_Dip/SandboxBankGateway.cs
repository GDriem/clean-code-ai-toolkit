namespace CleanCode.After.Ex09_Dip;

/// <summary>Low-level detail that depends on the abstraction (the arrow now points up).</summary>
public sealed class SandboxBankGateway : IPaymentGateway
{
    private const decimal SandboxCardLimit = 1_000m;

    public bool Charge(string cardToken, decimal amount) => amount <= SandboxCardLimit;
}
