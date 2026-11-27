namespace CleanCode.After.Ex11_BoyScoutRule;

/// <summary>A line of an invoice. Replaces the anonymous (string, decimal, int) tuple.</summary>
public sealed record InvoiceLine(string Sku, decimal UnitPrice, int Quantity)
{
    public decimal Subtotal => UnitPrice * Quantity;
}

/// <summary>
/// Same class, same responsibility, same observable behaviour: we only added the shipping rule
/// we were asked for and left the code a bit cleaner (names, constants, dead code removed,
/// rounding made explicit). No new layers, no new interfaces: that would be a rewrite, not a scout's cleanup.
/// </summary>
public static class InvoiceCalculator
{
    private const decimal VolumeDiscountThreshold = 100m;
    private const decimal VolumeDiscountRate = 0.05m;
    private const decimal FreeShippingThreshold = 150m;
    private const decimal StandardShippingFee = 4.99m;

    public static decimal CalculateTotal(IReadOnlyList<InvoiceLine> lines, string countryCode)
    {
        var subtotal = lines.Sum(line => line.Subtotal);
        var discounted = ApplyVolumeDiscount(subtotal);
        var withVat = discounted * (1 + VatRateFor(countryCode));
        var total = withVat + ShippingFeeFor(withVat);

        // Banker's rounding was the implicit behaviour of Math.Round; now it is a visible decision.
        return Math.Round(total, 2, MidpointRounding.ToEven);
    }

    private static decimal ApplyVolumeDiscount(decimal subtotal) =>
        subtotal > VolumeDiscountThreshold ? subtotal * (1 - VolumeDiscountRate) : subtotal;

    private static decimal VatRateFor(string countryCode) => countryCode switch
    {
        "ES" => 0.21m,
        "PT" => 0.23m,
        "FR" => 0.20m,
        _ => 0m,
    };

    private static decimal ShippingFeeFor(decimal orderTotal) =>
        orderTotal > FreeShippingThreshold ? 0m : StandardShippingFee;
}
