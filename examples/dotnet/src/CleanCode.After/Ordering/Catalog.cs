using System.Collections.Frozen;

namespace CleanCode.After.Ordering;

public sealed record Product(string Sku, string Name, decimal UnitPrice);

/// <summary>Read-only product catalog seeded in memory (a real app would load it from a database).</summary>
public sealed class ProductCatalog
{
    private readonly FrozenDictionary<string, Product> _products;

    public ProductCatalog(IEnumerable<Product> products) =>
        _products = products.ToFrozenDictionary(product => product.Sku, StringComparer.OrdinalIgnoreCase);

    public static ProductCatalog Demo { get; } = new(
    [
        new Product("BOOK-CLEAN-CODE", "Clean Code (book)", 35.00m),
        new Product("MUG-DOTNET", ".NET mug", 12.50m),
        new Product("STICKER-CSHARP", "C# sticker pack", 3.99m),
        new Product("KEYBOARD-MECH", "Mechanical keyboard", 149.00m),
    ]);

    public Product? Find(string sku) => _products.GetValueOrDefault(sku);
}
