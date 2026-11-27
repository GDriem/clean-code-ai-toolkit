namespace CleanCode.Before.Ex18_ModernPerformance;

public static class OrderMath
{
    // NOT A SMELL by itself: LINQ is the right default almost everywhere (clear, and well optimised in modern .NET).
    // It is only compared with a loop because, in this scenario, profiling flagged it as a hot path.
    public static decimal SumPaidLines(IReadOnlyList<OrderLine> lines) =>
        lines.Where(line => line.Quantity > 0).Sum(line => line.UnitPrice * line.Quantity);

    // SMELL (minor): list grows by doubling and copying because its final size, known up front, is not used.
    public static List<string> SkusOf(IReadOnlyList<OrderLine> lines)
    {
        var skus = new List<string>();
        foreach (var line in lines)
        {
            skus.Add(line.Sku);
        }

        return skus;
    }
}
