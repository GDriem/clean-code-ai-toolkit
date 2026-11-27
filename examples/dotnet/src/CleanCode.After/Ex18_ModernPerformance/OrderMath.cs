namespace CleanCode.After.Ex18_ModernPerformance;

public static class OrderMath
{
    /// <summary>
    /// Hand-written loop. Justified ONLY because this was measured as a hot path
    /// (see Ex18SumBenchmarks). Elsewhere, prefer the LINQ version for readability.
    /// </summary>
    public static decimal SumPaidLines(IReadOnlyList<OrderLine> lines)
    {
        var total = 0m;
        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            if (line.Quantity > 0)
            {
                total += line.UnitPrice * line.Quantity;
            }
        }

        return total;
    }

    /// <summary>
    /// C# 15 collection expression arguments: "with(capacity: ...)" pre-sizes the list.
    /// The syntax is about EXPRESSIVENESS (intent in one place); the pre-sizing is the performance part,
    /// and it was already possible with new List&lt;string&gt;(capacity). Measure before claiming a win.
    /// </summary>
    public static List<string> SkusOf(IReadOnlyList<OrderLine> lines)
    {
        List<string> skus = [with(capacity: lines.Count)];
        foreach (var line in lines)
        {
            skus.Add(line.Sku);
        }

        return skus;
    }
}
