namespace CleanCode.Tests;

using After = CleanCode.After.Ex13_Refactoring;
using Before = CleanCode.Before.Ex13_Refactoring;

/// <summary>
/// Characterization tests: written FIRST, against the legacy code, to pin what it does today
/// (including its quirks). The refactored code must produce byte-for-byte the same output.
/// </summary>
public sealed class Ex13_RefactoringTests
{
    private const string MixedCart =
        "INVOICE for Ada\n1. Book x2 = 25.00\n2. Apple x3 = 2.97\n3. Cable x1 = 9.95\n" +
        "Subtotal: 37.92\nTax: 3.39\nShipping: 5.00\nTOTAL: 46.31\n";

    // QUIRK pinned: shipping is free because the subtotal BEFORE the member discount is >= 60.
    private const string MemberWithFreeShippingQuirk =
        "INVOICE for Grace\n1. Keyboard x1 = 65.00\nSubtotal: 65.00\nMember discount: -6.50\n" +
        "Tax: 13.65\nShipping: FREE\nTOTAL: 72.15\n";

    private const string EmptyCart = "INVOICE for Linus\nSubtotal: 0.00\nTax: 0.00\nShipping: 5.00\nTOTAL: 5.00\n";

    public static TheoryData<string, (string Name, decimal Price, int Qty, string Category)[], bool, string> Scenarios => new()
    {
        { "Ada", [("Book", 12.50m, 2, "books"), ("Apple", 0.99m, 3, "food"), ("Cable", 9.95m, 1, "electronics")], true, MixedCart },
        { "Grace", [("Keyboard", 65.00m, 1, "electronics")], true, MemberWithFreeShippingQuirk },
        { "Linus", [], false, EmptyCart },
    };

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void Legacy_printer_output_is_pinned(string customer, (string Name, decimal Price, int Qty, string Category)[] items, bool member, string expected)
    {
        var legacyItems = items.Select(i => new Before.Item { Name = i.Name, Price = i.Price, Qty = i.Qty, Category = i.Category }).ToList();

        Assert.Equal(expected, new Before.InvoicePrinter().Print(customer, legacyItems, member));
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void Refactored_printer_produces_identical_output(string customer, (string Name, decimal Price, int Qty, string Category)[] items, bool member, string expected)
    {
        var newItems = items.Select(i => new After.InvoiceItem(i.Name, i.Price, i.Qty, ToCategory(i.Category))).ToList();

        Assert.Equal(expected, After.InvoicePrinter.Print(customer, newItems, member));
    }

    private static After.ProductCategory ToCategory(string legacy) => legacy switch
    {
        "food" => After.ProductCategory.Food,
        "books" => After.ProductCategory.Books,
        _ => After.ProductCategory.General,
    };
}
