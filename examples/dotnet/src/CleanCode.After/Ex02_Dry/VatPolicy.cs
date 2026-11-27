using System.Globalization;

namespace CleanCode.After.Ex02_Dry;

/// <summary>The single source of truth for the VAT rule (duplicated knowledge -> one place).</summary>
public static class VatPolicy
{
    public const decimal StandardRate = 0.21m;

    public static decimal TaxFor(decimal subtotal) =>
        Math.Round(subtotal * StandardRate, 2, MidpointRounding.ToEven);
}

public static class OrderPricing
{
    public static decimal TotalWithTax(decimal subtotal) => subtotal + VatPolicy.TaxFor(subtotal);
}

public static class InvoicePrinter
{
    public static string TaxLine(decimal subtotal) =>
        string.Create(CultureInfo.InvariantCulture, $"VAT ({VatPolicy.StandardRate * 100:0}%): {VatPolicy.TaxFor(subtotal):0.00}");
}
