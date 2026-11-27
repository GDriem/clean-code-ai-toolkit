using System.Globalization;
using System.Text;

namespace CleanCode.After.Ex13_Refactoring;

public enum ProductCategory
{
    General,
    Food,
    Books,
}

public sealed record InvoiceItem(string Name, decimal Price, int Quantity, ProductCategory Category)
{
    public decimal LineTotal => Price * Quantity;

    // Step 4: replace nested conditional with a switch expression.
    public decimal TaxRate => Category switch
    {
        ProductCategory.Food => 0.10m,
        ProductCategory.Books => 0.04m,
        _ => 0.21m,
    };

    // Per-line rounding is a QUIRK pinned by the characterization tests; preserved on purpose.
    public decimal Tax => Math.Round(LineTotal * TaxRate, 2);
}

/// <summary>
/// Result of the step-by-step refactoring documented in docs/13-refactoring.md.
/// The output is byte-for-byte identical to the legacy printer (same characterization tests).
/// </summary>
public static class InvoicePrinter
{
    // Step 3: name the magic numbers.
    private const decimal MemberDiscountThreshold = 50m;
    private const decimal MemberDiscountRate = 0.10m;
    private const decimal FreeShippingThreshold = 60m;
    private const decimal ShippingFee = 5m;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public static string Print(string customer, IReadOnlyList<InvoiceItem> items, bool isMember)
    {
        // Step 5: introduce explaining variables; calculation separated from formatting.
        var subtotal = items.Sum(item => item.LineTotal);
        var tax = items.Sum(item => item.Tax);
        var discount = MemberDiscount(subtotal, isMember);
        var shipping = Shipping(subtotal);
        var total = subtotal - discount + tax + shipping;

        // Step 6: build the text with StringBuilder instead of repeated concatenation.
        var invoice = new StringBuilder();
        invoice.Append(Invariant, $"INVOICE for {customer}\n");
        for (var i = 0; i < items.Count; i++)
        {
            invoice.Append(Invariant, $"{i + 1}. {items[i].Name} x{items[i].Quantity} = {items[i].LineTotal:0.00}\n");
        }

        invoice.Append(Invariant, $"Subtotal: {subtotal:0.00}\n");
        if (discount > 0)
        {
            invoice.Append(Invariant, $"Member discount: -{discount:0.00}\n");
        }

        invoice.Append(Invariant, $"Tax: {tax:0.00}\n");
        invoice.Append(shipping > 0 ? string.Create(Invariant, $"Shipping: {shipping:0.00}\n") : "Shipping: FREE\n");
        invoice.Append(Invariant, $"TOTAL: {total:0.00}\n");
        return invoice.ToString();
    }

    // Step 2: extract method.
    private static decimal MemberDiscount(decimal subtotal, bool isMember) =>
        isMember && subtotal >= MemberDiscountThreshold ? Math.Round(subtotal * MemberDiscountRate, 2) : 0m;

    // QUIRK preserved: shipping uses the subtotal BEFORE the member discount (see doc: fix it as a separate change).
    private static decimal Shipping(decimal subtotal) => subtotal >= FreeShippingThreshold ? 0m : ShippingFee;
}
