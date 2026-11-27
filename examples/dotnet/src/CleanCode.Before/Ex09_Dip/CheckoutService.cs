namespace CleanCode.Before.Ex09_Dip;

// Low-level detail: pretend this calls a bank's HTTP API.
// (Deterministic "sandbox" behavior so the example stays testable: approves up to 1,000.)
public class BankApiGateway
{
    public bool Charge(string cardToken, decimal amount) => amount <= 1_000m;
}

public class CheckoutService
{
    // SMELL: high-level policy creates and depends on a concrete low-level class.
    // You cannot swap the bank, nor test checkout without "calling the bank".
    private readonly BankApiGateway _gateway = new BankApiGateway();

    public string Pay(string cardToken, decimal amount, DateTime cartCreatedAtUtc)
    {
        // SMELL: hidden dependency on the system clock; "30 minutes later" cannot be tested.
        if (DateTime.UtcNow - cartCreatedAtUtc > TimeSpan.FromMinutes(30))
            return "Expired"; // SMELL: stringly-typed result

        return _gateway.Charge(cardToken, amount) ? "Approved" : "Declined";
    }
}
