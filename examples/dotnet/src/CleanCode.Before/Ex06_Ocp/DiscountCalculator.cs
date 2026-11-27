namespace CleanCode.Before.Ex06_Ocp;

public class DiscountCalculator
{
    // SMELL: every new marketing campaign means editing, re-testing and redeploying this method.
    // SMELL: campaigns are identified by magic strings; a typo is a runtime error.
    public decimal ApplyDiscount(decimal subtotal, string discountType)
    {
        decimal discount;
        switch (discountType)
        {
            case "none":
                discount = 0;
                break;
            case "gold":
                discount = subtotal * 0.10m;
                break;
            case "employee":
                discount = subtotal * 0.30m;
                break;
            case "blackfriday":
                discount = subtotal >= 100 ? 20m : 0m;
                break;
            // SMELL: next sprint: "summer", "first-order", "bundle"... all land here.
            default:
                throw new ArgumentException("Unknown discount " + discountType);
        }

        return Math.Max(0, subtotal - discount);
    }
}
