using CleanCode.After.Ordering;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CleanCode.Api;

internal static class PaymentEndpoints
{
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/payments", Pay);
        return routes;
    }

    // One exhaustive switch maps every business outcome to HTTP. Add a case to PaymentResult and this
    // line stops compiling (CS8509 + TreatWarningsAsErrors) until the new outcome has an HTTP answer.
    private static Results<Ok<PaymentApproved>, Accepted<PaymentPending>, ProblemHttpResult> Pay(PaymentRequest request, PaymentService payments) =>
        payments.Pay(request) switch
        {
            PaymentApproved approved => TypedResults.Ok(approved),
            PaymentPending pending => TypedResults.Accepted($"/orders/{pending.OrderId}", pending),
            PaymentDeclined declined => TypedResults.Problem(
                statusCode: StatusCodes.Status402PaymentRequired,
                title: "Payment declined.",
                detail: declined.Reason),
            InvalidAmount invalid => TypedResults.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid payment amount.",
                detail: $"Expected {invalid.ExpectedAmount} but received {invalid.Amount}.",
                extensions: new Dictionary<string, object?> { ["expectedAmount"] = invalid.ExpectedAmount }),
            OrderNotFound notFound => TypedResults.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Order not found.",
                detail: $"Order {notFound.OrderId} does not exist."),
        };
}
