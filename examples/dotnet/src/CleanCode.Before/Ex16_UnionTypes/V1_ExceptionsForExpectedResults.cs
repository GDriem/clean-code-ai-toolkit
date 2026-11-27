namespace CleanCode.Before.Ex16_UnionTypes;

// Variant 1: generic exceptions for EXPECTED results.
// SMELL: a declined card is a normal business outcome, yet the caller must wrap every call in try/catch,
//        exceptions are expensive, and nothing in the signature says which ones can be thrown.
public class ExceptionPaymentProcessor
{
    // Returns the authorization code... or throws. Which exceptions? Read the implementation to find out.
    public string Process(decimal amount)
    {
        switch (SimulatedGateway.Decide(amount))
        {
            case "INVALID":
                throw new ArgumentException("Amount must be positive"); // SMELL: user input error modelled as a bug
            case "DECLINED":
                throw new Exception(SimulatedGateway.InsufficientFunds); // SMELL: generic Exception
            case "PENDING":
                throw new InvalidOperationException("REV-" + SimulatedGateway.Cents(amount)); // SMELL: pending is not an error!
            default:
                return "AUTH-" + SimulatedGateway.Cents(amount);
        }
    }
}

// Typical caller: catch order matters, and a catch-all hides real infrastructure failures.
public static class ExceptionPaymentCaller
{
    public static string Describe(ExceptionPaymentProcessor processor, decimal amount)
    {
        try
        {
            return "approved:" + processor.Process(amount);
        }
        catch (ArgumentException)
        {
            return "invalid";
        }
        catch (InvalidOperationException ex)
        {
            return "pending:" + ex.Message; // SMELL: data smuggled through the exception message
        }
        catch (Exception ex) // SMELL: catch-all; a timeout would be reported as "declined"
        {
            return "declined:" + ex.Message;
        }
    }
}
