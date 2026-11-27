namespace CleanCode.After.Ex03_Kiss;

public static class Shipping
{
    private const decimal FreeShippingThreshold = 50m;
    private const decimal StandardFee = 4.99m;

    public static decimal Fee(decimal subtotal, bool isPremiumMember) =>
        IsFree(subtotal, isPremiumMember) ? 0m : StandardFee;

    public static bool IsFree(decimal subtotal, bool isPremiumMember) =>
        isPremiumMember || subtotal >= FreeShippingThreshold;
}
