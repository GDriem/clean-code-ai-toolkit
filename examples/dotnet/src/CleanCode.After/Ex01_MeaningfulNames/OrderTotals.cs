namespace CleanCode.After.Ex01_MeaningfulNames;

public enum CustomerTier
{
    Regular,
    Gold,
}

public sealed record OrderLine(decimal UnitPrice, int Quantity)
{
    public decimal Subtotal => UnitPrice * Quantity;
}

public static class OrderTotals
{
    private const decimal GoldCustomerDiscountRate = 0.10m;
    private const decimal FreeShippingThreshold = 100m;

    public static decimal CalculateTotal(IEnumerable<OrderLine> lines, CustomerTier customerTier)
    {
        var subtotal = lines.Sum(line => line.Subtotal);
        var discount = customerTier == CustomerTier.Gold ? subtotal * GoldCustomerDiscountRate : 0m;
        return Math.Round(subtotal - discount, 2, MidpointRounding.ToEven);
    }

    public static bool QualifiesForFreeShipping(decimal orderTotal) => orderTotal >= FreeShippingThreshold;
}
