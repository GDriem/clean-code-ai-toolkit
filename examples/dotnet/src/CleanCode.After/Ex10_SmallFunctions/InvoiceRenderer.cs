using System.Globalization;
using System.Text;

namespace CleanCode.After.Ex10_SmallFunctions;

public static class InvoiceRenderer
{
    private const int LabelWidth = 19;
    private const int AmountWidth = 11;
    private static readonly string Separator = new('-', 30);

    // Top level reads like a table of contents: each step is one level of abstraction below.
    public static string Render(string customerName, IReadOnlyList<InvoiceLine> lines, bool isGoldCustomer)
    {
        var billableLines = lines.Where(line => line.IsBillable).ToList();
        var totals = InvoiceTotals.Calculate(billableLines, isGoldCustomer);

        var invoice = new StringBuilder();
        AppendHeader(invoice, customerName);
        AppendLines(invoice, billableLines);
        AppendTotals(invoice, totals);
        return invoice.ToString();
    }

    private static void AppendHeader(StringBuilder invoice, string customerName) => invoice
        .AppendLine("INVOICE")
        .AppendLine("Customer: " + customerName.Trim().ToUpperInvariant())
        .AppendLine(Separator);

    private static void AppendLines(StringBuilder invoice, IEnumerable<InvoiceLine> lines)
    {
        foreach (var line in lines)
        {
            invoice.AppendLine(CultureInfo.InvariantCulture, $"{line.ProductName,-15}{line.Quantity,4}{Money(line.Total),AmountWidth}");
        }

        invoice.AppendLine(Separator);
    }

    private static void AppendTotals(StringBuilder invoice, InvoiceTotals totals)
    {
        AppendAmount(invoice, "Subtotal:", Money(totals.Subtotal));
        if (totals.Discount > 0)
        {
            AppendAmount(invoice, "Discount:", "-" + Money(totals.Discount));
        }

        AppendAmount(invoice, $"VAT {InvoiceTotals.VatRate * 100:0}%:", Money(totals.Tax));
        AppendAmount(invoice, "TOTAL:", Money(totals.Total));
    }

    private static void AppendAmount(StringBuilder invoice, string label, string amount) =>
        invoice.AppendLine(CultureInfo.InvariantCulture, $"{label,-LabelWidth}{amount,AmountWidth}");

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);
}
