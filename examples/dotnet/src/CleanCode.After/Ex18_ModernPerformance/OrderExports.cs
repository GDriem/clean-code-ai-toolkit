using System.Globalization;
using System.Text;

namespace CleanCode.After.Ex18_ModernPerformance;

public sealed record OrderLine(string Sku, decimal UnitPrice, int Quantity);

public static class OrderExports
{
    private const string CsvHeader = "sku,quantity,unit_price,line_total\n";
    private const int EstimatedCharsPerLine = 40;

    /// <summary>One growing buffer; values are formatted straight into it (no intermediate strings).</summary>
    public static string BuildCsv(IReadOnlyList<OrderLine> lines)
    {
        var csv = new StringBuilder(CsvHeader.Length + (lines.Count * EstimatedCharsPerLine));
        csv.Append(CsvHeader);
        foreach (var line in lines)
        {
            csv.Append(CultureInfo.InvariantCulture, $"{line.Sku},{line.Quantity},{line.UnitPrice:0.00},{line.UnitPrice * line.Quantity:0.00}\n");
        }

        return csv.ToString();
    }

    /// <summary>Formats into a stack buffer; the only heap allocation is the final string.</summary>
    public static string FormatOrderReference(int year, int orderNumber)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(orderNumber);
        return string.Create(CultureInfo.InvariantCulture, stackalloc char[32], $"ORD-{year}-{orderNumber:D6}");
    }

    /// <summary>Slices the input instead of splitting it: zero allocations.</summary>
    public static int ParseOrderNumber(string reference)
    {
        ReadOnlySpan<char> span = reference;
        return int.Parse(span[(span.LastIndexOf('-') + 1)..], NumberStyles.None, CultureInfo.InvariantCulture);
    }
}
