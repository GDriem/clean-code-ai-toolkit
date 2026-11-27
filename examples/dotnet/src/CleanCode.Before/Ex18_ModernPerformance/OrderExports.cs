using System.Globalization;

namespace CleanCode.Before.Ex18_ModernPerformance;

public record OrderLine(string Sku, decimal UnitPrice, int Quantity);

public static class OrderExports
{
    // SMELL (performance): string concatenation in a loop creates a new, ever larger string per line: O(n^2) copying.
    public static string BuildCsv(IReadOnlyList<OrderLine> lines)
    {
        string csv = "sku,quantity,unit_price,line_total\n";
        foreach (var line in lines)
        {
            csv += line.Sku + "," + line.Quantity.ToString(CultureInfo.InvariantCulture) + ","
                + line.UnitPrice.ToString("0.00", CultureInfo.InvariantCulture) + ","
                + (line.UnitPrice * line.Quantity).ToString("0.00", CultureInfo.InvariantCulture) + "\n";
        }

        return csv;
    }

    // SMELL (performance): several temporary strings (ToString, PadLeft, concatenations) for a 15-char result.
    public static string FormatOrderReference(int year, int orderNumber) =>
        "ORD-" + year.ToString(CultureInfo.InvariantCulture) + "-" + orderNumber.ToString(CultureInfo.InvariantCulture).PadLeft(6, '0');

    // SMELL (performance): Split allocates an array plus one string per part just to read the last segment.
    public static int ParseOrderNumber(string reference)
    {
        var parts = reference.Split('-');
        return int.Parse(parts[2], CultureInfo.InvariantCulture);
    }
}
