namespace CleanCode.After.Ex06_Ocp;

/// <summary>Extension point: marketing adds campaigns by adding policies, not by editing checkout.</summary>
public interface IDiscountPolicy
{
    decimal DiscountFor(decimal subtotal);
}

public sealed class NoDiscount : IDiscountPolicy
{
    public static readonly NoDiscount Instance = new();

    private NoDiscount()
    {
    }

    public decimal DiscountFor(decimal subtotal) => 0m;
}

public sealed class PercentageDiscount : IDiscountPolicy
{
    private readonly decimal _rate;

    public PercentageDiscount(decimal rate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rate);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rate, 1m);
        _rate = rate;
    }

    public decimal DiscountFor(decimal subtotal) => subtotal * _rate;
}

public sealed class AmountOffAboveThreshold(decimal minimumSubtotal, decimal amountOff) : IDiscountPolicy
{
    public decimal DiscountFor(decimal subtotal) => subtotal >= minimumSubtotal ? amountOff : 0m;
}

/// <summary>Closed for modification: it never changes when a new campaign appears.</summary>
public static class Checkout
{
    public static decimal ApplyDiscount(decimal subtotal, IDiscountPolicy policy) =>
        Math.Max(0m, subtotal - policy.DiscountFor(subtotal));
}
