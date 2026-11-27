using System.Collections.Frozen;

namespace CleanCode.After.Ordering;

/// <summary>Pure pricing rules: easy to read, easy to test, no infrastructure.</summary>
public static class Pricing
{
    private const decimal VolumeThreshold = 100m;
    private const decimal VolumeRate = 0.10m;
    private const string WelcomeCoupon = "WELCOME5";
    private const decimal WelcomeCouponAmount = 5m;

    private static readonly FrozenDictionary<string, decimal> VatRates = new Dictionary<string, decimal>
    {
        ["ES"] = 0.21m,
        ["PT"] = 0.23m,
        ["FR"] = 0.20m,
        ["DE"] = 0.19m,
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public static bool IsSupportedCountry(string countryCode) => VatRates.ContainsKey(countryCode);

    public static bool IsKnownCoupon(string couponCode) => couponCode == WelcomeCoupon;

    public static decimal Discount(decimal subtotal, string? couponCode)
    {
        var volume = subtotal >= VolumeThreshold ? subtotal * VolumeRate : 0m;
        var coupon = couponCode == WelcomeCoupon ? WelcomeCouponAmount : 0m;
        return Math.Min(Round(volume + coupon), subtotal);
    }

    public static decimal Tax(decimal taxableAmount, string countryCode) =>
        Round(taxableAmount * VatRates[countryCode]);

    private static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.ToEven);
}
