namespace CleanCode.Before.Ex16_UnionTypes;

// Variant 3: null means "something went wrong".
// SMELL: null carries no information, and forgetting the null check is a NullReferenceException later.
// SMELL: callers may also misread null as "pending" or "not processed yet" - the type cannot tell.
public class NullPaymentProcessor
{
    public string Process(decimal amount) =>
        SimulatedGateway.Decide(amount) == "APPROVED" ? "AUTH-" + SimulatedGateway.Cents(amount) : null;
}
