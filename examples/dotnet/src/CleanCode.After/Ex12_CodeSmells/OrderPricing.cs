namespace CleanCode.After.Ex12_CodeSmells;

/// <summary>
/// The customer owns the rules about the customer (cures feature envy).
/// "VIP" and "tax exempt" are facts about the customer, not boolean flags passed around.
/// </summary>
public sealed record Customer(Email Email, string Country, int YearsActive, decimal TotalSpent, bool IsVip = false, bool IsTaxExempt = false)
{
    private const int LoyalYears = 5;
    private const decimal BigSpenderThreshold = 1000m;

    public decimal DiscountRate
    {
        get
        {
            var loyalty = YearsActive >= LoyalYears ? 0.10m
                : TotalSpent > BigSpenderThreshold ? 0.05m
                : 0m;
            return IsVip ? loyalty + 0.05m : loyalty;
        }
    }

    public decimal TaxRate => IsTaxExempt ? 0m : Country == "ES" ? 0.21m : 0.20m;
}

public sealed record OrderLine
{
    public OrderLine(Sku sku, Money unitPrice, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitPrice.Amount);
        (Sku, UnitPrice, Quantity) = (sku, unitPrice, quantity);
    }

    public Sku Sku { get; }

    public Money UnitPrice { get; }

    public int Quantity { get; }

    public Money Subtotal => UnitPrice.Multiply(Quantity);
}

/// <summary>Result of pricing: data, not side effects. Sending an email is the caller's decision.</summary>
public sealed record OrderQuote(Money Subtotal, Money Discount, Money Tax, Money Total);

public static class OrderPricing
{
    // Two parameters instead of ten; no flags; no magic return values.
    public static OrderQuote Quote(Customer customer, OrderLine line)
    {
        var subtotal = line.Subtotal;
        var discount = subtotal.Multiply(customer.DiscountRate).RoundToCents();
        var tax = (subtotal - discount).Multiply(customer.TaxRate).RoundToCents();
        return new OrderQuote(subtotal, discount, tax, subtotal - discount + tax);
    }

    public static string ConfirmationMessage(Customer customer, OrderLine line, OrderQuote quote) =>
        FormattableString.Invariant($"{customer.Email}: your order of {line.Quantity} x {line.Sku} = {quote.Total.Amount:0.00} {quote.Total.Currency}");
}
