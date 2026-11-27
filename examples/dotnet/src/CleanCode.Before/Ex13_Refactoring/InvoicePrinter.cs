using System.Globalization;

namespace CleanCode.Before.Ex13_Refactoring;

public class Item
{
    public string Name;
    public decimal Price;
    public int Qty;
    public string Category; // "food", "books", anything else is "general"
}

// Legacy code: no tests, one long method, and it is in production.
// Before touching it we pin its behaviour with characterization tests (see Ex13_RefactoringTests).
public class InvoicePrinter
{
    // SMELL: long method mixing calculation, formatting and business rules.
    public string Print(string customer, List<Item> items, bool member)
    {
        string r = "INVOICE for " + customer + "\n";
        decimal sum = 0;
        decimal taxes = 0;
        int n = 0;
        foreach (var it in items)
        {
            n++;
            decimal lt = it.Price * it.Qty;
            // SMELL: duplicated conditional logic; magic tax rates.
            decimal rate;
            if (it.Category == "food")
            {
                rate = 0.10m;
            }
            else
            {
                if (it.Category == "books")
                {
                    rate = 0.04m;
                }
                else
                {
                    rate = 0.21m;
                }
            }

            taxes = taxes + Math.Round(lt * rate, 2); // QUIRK: tax is rounded per line, not on the total.
            sum = sum + lt;
            r = r + n + ". " + it.Name + " x" + it.Qty + " = " + lt.ToString("0.00", CultureInfo.InvariantCulture) + "\n";
        }

        decimal d = 0;
        if (member)
        {
            if (sum >= 50)
            {
                d = Math.Round(sum * 0.1m, 2);
            }
        }

        // QUIRK: shipping is decided on the amount BEFORE the member discount.
        // Is it a bug or a business rule? A refactoring must not decide that: it preserves behaviour.
        decimal ship = sum >= 60 ? 0 : 5;

        r = r + "Subtotal: " + sum.ToString("0.00", CultureInfo.InvariantCulture) + "\n";
        if (d > 0)
        {
            r = r + "Member discount: -" + d.ToString("0.00", CultureInfo.InvariantCulture) + "\n";
        }

        r = r + "Tax: " + taxes.ToString("0.00", CultureInfo.InvariantCulture) + "\n";
        if (ship > 0)
        {
            r = r + "Shipping: " + ship.ToString("0.00", CultureInfo.InvariantCulture) + "\n";
        }
        else
        {
            r = r + "Shipping: FREE\n";
        }

        // SMELL: dead variable kept "for later".
        bool printed = true;
        r = r + "TOTAL: " + (sum - d + taxes + ship).ToString("0.00", CultureInfo.InvariantCulture) + "\n";
        return r;
    }
}
