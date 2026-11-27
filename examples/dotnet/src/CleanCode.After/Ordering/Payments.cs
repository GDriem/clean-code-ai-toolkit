using System.Globalization;

namespace CleanCode.After.Ordering;

public sealed record PaymentRequest(Guid OrderId, decimal Amount, string CardToken);

public sealed record PaymentApproved(Guid OrderId, string AuthorizationCode, decimal Amount);

public sealed record PaymentDeclined(Guid OrderId, string Reason);

public sealed record InvalidAmount(Guid OrderId, decimal Amount, decimal ExpectedAmount);

public sealed record PaymentPending(Guid OrderId, string ReviewReference);

public sealed record OrderNotFound(Guid OrderId);

/// <summary>
/// The EXPECTED outcomes of paying an order (the four payment outcomes of example 16 plus "order not found",
/// which only exists at this level). Infrastructure failures are exceptions, not cases.
/// </summary>
public union PaymentResult(PaymentApproved, PaymentDeclined, InvalidAmount, PaymentPending, OrderNotFound);

/// <summary>Thrown when the payment gateway cannot be reached: exceptional, not a business outcome.</summary>
public sealed class PaymentGatewayUnavailableException : Exception
{
    public PaymentGatewayUnavailableException()
    {
    }

    public PaymentGatewayUnavailableException(string message)
        : base(message)
    {
    }

    public PaymentGatewayUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Deterministic stand-in for a card gateway, driven by test card tokens:
/// "tok_declined" → declined, "tok_review" → pending review, "tok_gateway_down" → infrastructure failure,
/// anything else → approved. A real gateway would be an injected class wrapping an HttpClient.
/// </summary>
public static class SimulatedCardGateway
{
    public static PaymentResult Charge(Order order, string cardToken) => cardToken switch
    {
        "tok_declined" => new PaymentDeclined(order.Id, "Insufficient funds"),
        "tok_review" => new PaymentPending(order.Id, $"REV-{order.Id:N}"),
        "tok_gateway_down" => throw new PaymentGatewayUnavailableException("Card gateway timed out."),
        _ => new PaymentApproved(order.Id, $"AUTH-{Cents(order.Total)}", order.Total),
    };

    private static string Cents(decimal amount) => ((long)(amount * 100)).ToString(CultureInfo.InvariantCulture);
}

public sealed class PaymentService(OrderRepository repository)
{
    public PaymentResult Pay(PaymentRequest request)
    {
        if (repository.Find(request.OrderId) is not { } order)
        {
            return new OrderNotFound(request.OrderId);
        }

        if (request.Amount <= 0 || request.Amount != order.Total)
        {
            return new InvalidAmount(order.Id, request.Amount, order.Total);
        }

        var result = SimulatedCardGateway.Charge(order, request.CardToken);

        var newStatus = result switch
        {
            PaymentApproved => OrderStatus.Paid,
            PaymentPending => OrderStatus.PaymentUnderReview,
            PaymentDeclined or InvalidAmount or OrderNotFound => order.Status,
        };
        repository.Save(order with { Status = newStatus });
        return result;
    }
}
