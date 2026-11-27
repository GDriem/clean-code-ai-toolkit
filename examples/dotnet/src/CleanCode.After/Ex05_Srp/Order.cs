namespace CleanCode.After.Ex05_Srp;

public sealed record OrderLine(decimal UnitPrice, int Quantity);

/// <summary>Owns the rules that make an order valid. Changes when ordering rules change.</summary>
public sealed class Order
{
    private Order(string customerEmail, IReadOnlyList<OrderLine> lines) =>
        (CustomerEmail, Lines) = (customerEmail, lines);

    public string CustomerEmail { get; }

    public IReadOnlyList<OrderLine> Lines { get; }

    public static Order Create(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        if (string.IsNullOrWhiteSpace(customerEmail) || !customerEmail.Contains('@', StringComparison.Ordinal))
        {
            throw new ArgumentException("Invalid email", nameof(customerEmail));
        }

        if (lines is null || lines.Count == 0)
        {
            throw new ArgumentException("Order has no lines", nameof(lines));
        }

        return new Order(customerEmail, lines);
    }
}

/// <summary>Owns pricing and tax. Changes when finance changes the rules.</summary>
public static class OrderPricing
{
    private const decimal VatRate = 0.21m;

    public static decimal TotalWithTax(Order order)
    {
        var subtotal = order.Lines.Sum(line => line.UnitPrice * line.Quantity);
        return subtotal + Math.Round(subtotal * VatRate, 2, MidpointRounding.ToEven);
    }
}
