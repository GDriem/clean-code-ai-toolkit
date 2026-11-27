namespace CleanCode.Before.Ex12_CodeSmells;

// SMELL: anemic data bag with public mutable fields; all behaviour lives elsewhere.
public class Customer
{
    public string Email;
    public string Name;
    public string Country;
    public int YearsActive;
    public decimal TotalSpent;
}

public class OrderProcessor
{
    public List<string> SentEmails = new();

    // SMELL: long parameter list (10 parameters) - easy to swap two strings or two bools by mistake.
    // SMELL: primitive obsession - email, SKU, currency and money are all raw string/decimal.
    // SMELL: flag arguments - isVip, applyTax and sendEmail each mean "this method does two things".
    // SMELL: magic return value - -1 means "invalid input", callers must remember it.
    public decimal ProcessOrder(
        Customer customer,
        string email,
        string sku,
        decimal unitPrice,
        string currency,
        int quantity,
        bool isVip,
        bool applyTax,
        bool sendEmail,
        List<string> log)
    {
        // SMELL: validation of a primitive repeated wherever an email is used.
        if (email == null || !email.Contains("@") || email.StartsWith("@") || email.EndsWith("@"))
        {
            log.Add("invalid email");
            return -1;
        }

        if (string.IsNullOrWhiteSpace(sku) || quantity <= 0 || unitPrice <= 0)
        {
            log.Add("invalid line");
            return -1;
        }

        decimal subtotal = unitPrice * quantity;

        // SMELL: feature envy - this method is far more interested in Customer's data than in its own.
        decimal discountRate = 0;
        if (customer.YearsActive >= 5)
        {
            discountRate = 0.10m;
        }
        else if (customer.TotalSpent > 1000)
        {
            discountRate = 0.05m;
        }

        if (isVip)
        {
            discountRate = discountRate + 0.05m;
        }

        decimal discount = Math.Round(subtotal * discountRate, 2);

        decimal tax = 0;
        if (applyTax)
        {
            // SMELL: feature envy again (customer.Country) plus magic numbers.
            if (customer.Country == "ES")
            {
                tax = Math.Round((subtotal - discount) * 0.21m, 2);
            }
            else
            {
                tax = Math.Round((subtotal - discount) * 0.20m, 2);
            }
        }

        decimal total = subtotal - discount + tax;

        if (sendEmail)
        {
            // SMELL: side effect hidden behind a flag; currency glued to amount as a string.
            SentEmails.Add(email + ": your order of " + quantity + " x " + sku + " = " + total + " " + currency);
        }

        log.Add("processed " + sku);
        return total;
    }
}
