namespace CleanCode.Before.Ex16_UnionTypes;

// Variant 2: bool + out parameter.
// SMELL: "false" collapses three different outcomes (invalid, declined, pending) into one bit.
//        The caller cannot tell the customer WHY, and "pending" is reported as a failure.
public class BoolPaymentProcessor
{
    public bool TryProcess(decimal amount, out string authorizationCode)
    {
        if (SimulatedGateway.Decide(amount) == "APPROVED")
        {
            authorizationCode = "AUTH-" + SimulatedGateway.Cents(amount);
            return true;
        }

        authorizationCode = null;
        return false;
    }
}
