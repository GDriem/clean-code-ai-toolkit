using System.Globalization;

namespace CleanCode.Before.Ex16_UnionTypes;

// Deterministic fake gateway shared by the four "before" variants of this example, so that the only
// thing that changes between files is HOW the outcome is communicated to the caller.
//   amount <= 0        -> invalid amount
//   amount > 1000      -> declined (insufficient funds)
//   500 <= amount      -> pending (manual fraud review)
//   otherwise          -> approved
internal static class SimulatedGateway
{
    public const string InsufficientFunds = "Insufficient funds";

    public static string Decide(decimal amount) =>
        amount <= 0 ? "INVALID"
        : amount > 1000 ? "DECLINED"
        : amount >= 500 ? "PENDING"
        : "APPROVED";

    public static string Cents(decimal amount) => ((long)(amount * 100)).ToString(CultureInfo.InvariantCulture);
}
