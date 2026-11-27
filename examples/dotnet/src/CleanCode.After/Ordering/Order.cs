namespace CleanCode.After.Ordering;

public enum OrderStatus
{
    AwaitingPayment,
    PaymentUnderReview,
    Paid,
}

public sealed record OrderLine(string Sku, string ProductName, decimal UnitPrice, int Quantity)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

public sealed record Order(
    Guid Id,
    string CustomerEmail,
    string CountryCode,
    IReadOnlyList<OrderLine> Lines,
    decimal Subtotal,
    decimal Discount,
    decimal Tax,
    decimal Total,
    OrderStatus Status,
    DateTimeOffset CreatedAt);
