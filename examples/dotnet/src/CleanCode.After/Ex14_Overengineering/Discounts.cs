namespace CleanCode.After.Ex14_Overengineering;

/// <summary>
/// The whole requirement: 10% off orders of 100 or more; coupon WELCOME5 takes 5 off; never below zero.
/// A pure function is the simplest thing that works, is trivial to test and easy to change.
/// Introduce a strategy/registry only when real variation appears (e.g. campaigns configured at runtime).
/// </summary>
public static class Discounts
{
    private const decimal VolumeThreshold = 100m;
    private const decimal VolumeRate = 0.10m;
    private const string WelcomeCoupon = "WELCOME5";
    private const decimal WelcomeCouponAmount = 5m;

    public static decimal ApplyTo(decimal subtotal, string? couponCode)
    {
        var volumeDiscount = subtotal >= VolumeThreshold ? subtotal * VolumeRate : 0m;
        var couponDiscount = couponCode == WelcomeCoupon ? WelcomeCouponAmount : 0m;
        return Math.Max(subtotal - volumeDiscount - couponDiscount, 0m);
    }
}
