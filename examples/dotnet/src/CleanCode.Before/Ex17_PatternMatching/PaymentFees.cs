namespace CleanCode.Before.Ex17_PatternMatching;

// SMELL: open hierarchy - anyone can add a subclass and every if/else chain below silently misses it.
public abstract class PaymentMethod { }

public class Card : PaymentMethod
{
    public string Brand;
    public string Last4;
}

public class BankTransfer : PaymentMethod
{
    public string Iban;
}

public class Wallet : PaymentMethod
{
    public string Provider;
}

public class GiftCard : PaymentMethod
{
    public decimal Balance;
}

public class PaymentFees
{
    // SMELL: nested if/else with type checks and casts; rules are hard to see at a glance.
    public decimal CalculateFee(PaymentMethod method, decimal amount)
    {
        if (method is Card)
        {
            var card = (Card)method;
            if (card.Brand == "AMEX")
            {
                return Math.Round(amount * 0.035m, 2);
            }
            else
            {
                if (amount >= 1000)
                {
                    return 15m; // capped fee for big tickets
                }
                else
                {
                    return Math.Round(amount * 0.015m, 2);
                }
            }
        }
        else if (method.GetType().Name == "BankTransfer") // SMELL: type check by name string
        {
            if (amount < 100)
            {
                return 1m;
            }
            return 0m;
        }
        else if (method is Wallet)
        {
            var wallet = method as Wallet;
            if (wallet != null && wallet.Provider == "PayPal")
            {
                return Math.Round(amount * 0.029m + 0.30m, 2);
            }
            return Math.Round(amount * 0.02m, 2);
        }
        else if (method is GiftCard)
        {
            return 0m;
        }
        else
        {
            // SMELL: runtime failure for a case the compiler could have caught.
            throw new NotSupportedException("Unknown payment method " + method.GetType().Name);
        }
    }

    public string Describe(PaymentMethod method)
    {
        if (method is Card)
        {
            return "Card ending " + ((Card)method).Last4;
        }
        if (method is BankTransfer)
        {
            var iban = ((BankTransfer)method).Iban;
            return "Transfer from " + iban.Substring(0, 4) + "****";
        }
        if (method is Wallet)
        {
            return ((Wallet)method).Provider + " wallet";
        }
        if (method is GiftCard)
        {
            return "Gift card";
        }
        return "Unknown";
    }

    // SMELL: index juggling to inspect the shape of a list.
    public string SummarizeSkus(string[] skus)
    {
        if (skus == null || skus.Length == 0)
        {
            return "empty order";
        }
        if (skus.Length == 1)
        {
            return "single item: " + skus[0];
        }
        if (skus.Length == 2)
        {
            return "two items: " + skus[0] + ", " + skus[1];
        }
        return skus.Length + " items: " + skus[0] + " ... " + skus[skus.Length - 1];
    }
}
