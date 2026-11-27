using System.Globalization;

namespace CleanCode.Before.Ex05_Srp;

// SMELL: one class, four reasons to change: validation rules, pricing/tax, storage, and customer messaging.
public class OrderProcessor
{
    public List<string> Database = new(); // SMELL: persistence detail baked into the business class
    public List<string> Outbox = new();   // SMELL: so is the email "sender"

    public decimal PlaceOrder(string email, List<(decimal Price, int Quantity)> lines)
    {
        // 1) validation
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Invalid email");
        if (lines == null || lines.Count == 0)
            throw new ArgumentException("Order has no lines");

        // 2) pricing
        decimal subtotal = 0;
        foreach (var line in lines)
            subtotal += line.Price * line.Quantity;
        var total = subtotal + Math.Round(subtotal * 0.21m, 2);

        // 3) persistence (pretend this is SQL)
        Database.Add(email + ";" + total.ToString(CultureInfo.InvariantCulture));

        // 4) notification (pretend this is SMTP)
        Outbox.Add("To: " + email + " | Your order total is " + total.ToString("0.00", CultureInfo.InvariantCulture));

        return total;
    }
}
