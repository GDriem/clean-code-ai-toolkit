using System.Globalization;

namespace CleanCode.Before.Ex07_Lsp;

public abstract class Payment
{
    protected Payment(decimal amount) => Amount = amount;

    public decimal Amount { get; }

    // Contract implied by the base class: "every payment can be refunded".
    public abstract string Refund();
}

public class CardPayment : Payment
{
    public CardPayment(decimal amount) : base(amount) { }

    public override string Refund() =>
        "Refunded " + Amount.ToString("0.00", CultureInfo.InvariantCulture) + " to card";
}

public class GiftCardPayment : Payment
{
    public GiftCardPayment(decimal amount) : base(amount) { }

    // SMELL: LSP violation - the subtype cannot honor the base contract, so it throws.
    public override string Refund() => throw new NotSupportedException("Gift card payments cannot be refunded");
}

public class RefundService
{
    public List<string> RefundOrder(IEnumerable<Payment> payments)
    {
        var results = new List<string>();
        foreach (var payment in payments)
        {
            // SMELL: the client must know about specific subtypes to avoid the exception.
            // Every new "special" payment type adds another check here.
            if (payment is GiftCardPayment)
            {
                results.Add("Issued " + payment.Amount.ToString("0.00", CultureInfo.InvariantCulture) + " as store credit");
                continue;
            }

            results.Add(payment.Refund());
        }

        return results;
    }
}
