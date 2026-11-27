namespace CleanCode.After.Ex10_SmallFunctions;

public sealed record InvoiceLine(string ProductName, decimal UnitPrice, int Quantity)
{
    public decimal Total => UnitPrice * Quantity;

    public bool IsBillable => Quantity > 0;
}

/// <summary>Business level: what the customer owes. No formatting here.</summary>
public sealed record InvoiceTotals(decimal Subtotal, decimal Discount, decimal Tax)
{
    public const decimal VatRate = 0.21m;
    private const decimal GoldDiscountRate = 0.05m;
    private const decimal GoldDiscountMinimumSubtotal = 100m;

    public decimal Total => Subtotal - Discount + Tax;

    public static InvoiceTotals Calculate(IEnumerable<InvoiceLine> billableLines, bool isGoldCustomer)
    {
        var subtotal = billableLines.Sum(line => line.Total);
        var discount = GoldDiscount(subtotal, isGoldCustomer);
        var tax = RoundMoney((subtotal - discount) * VatRate);
        return new InvoiceTotals(subtotal, discount, tax);
    }

    private static decimal GoldDiscount(decimal subtotal, bool isGoldCustomer) =>
        isGoldCustomer && subtotal > GoldDiscountMinimumSubtotal ? RoundMoney(subtotal * GoldDiscountRate) : 0m;

    private static decimal RoundMoney(decimal amount) => Math.Round(amount, 2, MidpointRounding.ToEven);
}
