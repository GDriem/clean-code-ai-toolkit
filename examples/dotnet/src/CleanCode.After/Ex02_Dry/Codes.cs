namespace CleanCode.After.Ex02_Dry;

// These two rules look identical today, but they are different knowledge owned by different teams.
// Keeping them separate is intentional: it is coincidental duplication, not a DRY violation.

/// <summary>Catalog rule: a stock keeping unit is 8 uppercase letters or digits.</summary>
public static class Sku
{
    private const int Length = 8;

    public static bool IsValid(string? sku) =>
        sku is { Length: Length } && sku.All(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c));
}

/// <summary>Marketing rule: a coupon code is currently 8 uppercase letters or digits.</summary>
public static class CouponCode
{
    private const int Length = 8;

    public static bool IsValid(string? couponCode) =>
        couponCode is { Length: Length } && couponCode.All(c => char.IsAsciiLetterUpper(c) || char.IsAsciiDigit(c));
}
