using System.Globalization;
using System.Text;

namespace CleanCode.Before.Ex10_SmallFunctions;

public class InvoiceGenerator
{
    // SMELL: one method mixes levels of abstraction: business rules (discount, VAT),
    // filtering, arithmetic, string padding and layout. To change the VAT you have to read the layout code.
    public string Generate(string customer, List<(string Name, decimal Price, int Qty)> lines, bool isGold)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("INVOICE");
        sb.AppendLine("Customer: " + customer.Trim().ToUpperInvariant());
        sb.AppendLine(new string('-', 30));
        decimal subtotal = 0;
        foreach (var l in lines)
        {
            if (l.Qty <= 0) continue; // skip invalid lines
            var lineTotal = l.Price * l.Qty;
            subtotal += lineTotal;
            sb.AppendLine(l.Name.PadRight(15) + l.Qty.ToString(inv).PadLeft(4) + lineTotal.ToString("0.00", inv).PadLeft(11));
        }
        sb.AppendLine(new string('-', 30));
        decimal discount = 0;
        if (isGold && subtotal > 100) discount = Math.Round(subtotal * 0.05m, 2);
        var tax = Math.Round((subtotal - discount) * 0.21m, 2);
        var total = subtotal - discount + tax;
        sb.AppendLine("Subtotal:".PadRight(19) + subtotal.ToString("0.00", inv).PadLeft(11));
        if (discount > 0) sb.AppendLine("Discount:".PadRight(19) + ("-" + discount.ToString("0.00", inv)).PadLeft(11));
        sb.AppendLine("VAT 21%:".PadRight(19) + tax.ToString("0.00", inv).PadLeft(11));
        sb.AppendLine("TOTAL:".PadRight(19) + total.ToString("0.00", inv).PadLeft(11));
        return sb.ToString();
    }
}
