using System.Globalization;

namespace CleanCode.Before.Ex02_Dry;

public class OrderPricing
{
    // SMELL: duplicated KNOWLEDGE - the 21% VAT rule lives here...
    public decimal TotalWithTax(decimal subtotal) => Math.Round(subtotal * 1.21m, 2);
}

public class InvoicePrinter
{
    // SMELL: ...and here again, with a different formula. When VAT changes, someone will update only one.
    public string TaxLine(decimal subtotal) =>
        "VAT (21%): " + Math.Round(subtotal * 0.21m, 2).ToString("0.00", CultureInfo.InvariantCulture);
}

public static class CodeValidator
{
    // SMELL: WRONG DRY - SKUs and coupon codes only *look* alike today (8 uppercase alphanumerics).
    // They belong to different business concepts (catalog vs marketing) and will change for different reasons.
    // Merging them couples two unrelated rules: changing coupons would silently change what a valid SKU is.
    public static bool IsValidCode(string code) =>
        code != null
        && code.Length == 8
        && code.All(char.IsLetterOrDigit)
        && code == code.ToUpperInvariant();
}

public class Catalog
{
    public bool CanAddProduct(string sku) => CodeValidator.IsValidCode(sku);
}

public class Marketing
{
    public bool CanRedeemCoupon(string couponCode) => CodeValidator.IsValidCode(couponCode);
}
