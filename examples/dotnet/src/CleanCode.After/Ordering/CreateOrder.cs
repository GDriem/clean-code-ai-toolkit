namespace CleanCode.After.Ordering;

public sealed record CreateOrderLine(string Sku, int Quantity);

public sealed record CreateOrderRequest(string CustomerEmail, string CountryCode, IReadOnlyList<CreateOrderLine> Lines, string? CouponCode = null);

public sealed record OrderCreated(Order Order);

/// <summary>Field name → messages; the shape ASP.NET Core's ValidationProblem expects.</summary>
public sealed record OrderRejected(IReadOnlyDictionary<string, string[]> Errors);

/// <summary>Creating an order either succeeds or is rejected for expected, user-fixable reasons.</summary>
public union CreateOrderResult(OrderCreated, OrderRejected);

public sealed class OrderService(ProductCatalog catalog, OrderRepository repository, TimeProvider timeProvider)
{
    public CreateOrderResult Create(CreateOrderRequest request)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            return new OrderRejected(errors);
        }

        var lines = request.Lines
            .Select(line => catalog.Find(line.Sku) is { } product
                ? new OrderLine(product.Sku, product.Name, product.UnitPrice, line.Quantity)
                : throw new InvalidOperationException($"SKU '{line.Sku}' disappeared after validation."))
            .ToList();

        var subtotal = lines.Sum(line => line.LineTotal);
        var discount = Pricing.Discount(subtotal, request.CouponCode);
        var tax = Pricing.Tax(subtotal - discount, request.CountryCode);

        var order = new Order(
            Guid.CreateVersion7(timeProvider.GetUtcNow()),
            request.CustomerEmail,
            request.CountryCode.ToUpperInvariant(),
            lines,
            subtotal,
            discount,
            tax,
            subtotal - discount + tax,
            OrderStatus.AwaitingPayment,
            timeProvider.GetUtcNow());

        repository.Save(order);
        return new OrderCreated(order);
    }

    private Dictionary<string, string[]> Validate(CreateOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.CustomerEmail) || !request.CustomerEmail.Contains('@', StringComparison.Ordinal))
        {
            errors[nameof(request.CustomerEmail)] = ["A valid customer email is required."];
        }

        if (string.IsNullOrWhiteSpace(request.CountryCode) || !Pricing.IsSupportedCountry(request.CountryCode))
        {
            errors[nameof(request.CountryCode)] = [$"Country '{request.CountryCode}' is not supported."];
        }

        if (request.CouponCode is { } coupon && !Pricing.IsKnownCoupon(coupon))
        {
            errors[nameof(request.CouponCode)] = [$"Coupon '{coupon}' does not exist."];
        }

        if (request.Lines is null or [])
        {
            errors[nameof(request.Lines)] = ["An order needs at least one line."];
            return errors;
        }

        var lineErrors = request.Lines
            .SelectMany((line, index) => ValidateLine(line, index))
            .ToArray();
        if (lineErrors.Length > 0)
        {
            errors[nameof(request.Lines)] = lineErrors;
        }

        return errors;
    }

    private IEnumerable<string> ValidateLine(CreateOrderLine line, int index)
    {
        if (catalog.Find(line.Sku) is null)
        {
            yield return $"Line {index}: unknown product '{line.Sku}'.";
        }

        if (line.Quantity is <= 0 or > 100)
        {
            yield return $"Line {index}: quantity must be between 1 and 100.";
        }
    }
}
