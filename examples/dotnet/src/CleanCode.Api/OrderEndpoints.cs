using CleanCode.After.Ordering;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CleanCode.Api;

internal static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/orders", CreateOrder);
        routes.MapGet("/orders/{id:guid}", GetOrder).WithName("GetOrder");
        return routes;
    }

    private static Results<CreatedAtRoute<Order>, ValidationProblem> CreateOrder(CreateOrderRequest request, OrderService orders) =>
        orders.Create(request) switch
        {
            OrderCreated created => TypedResults.CreatedAtRoute(created.Order, "GetOrder", new { id = created.Order.Id }),
            OrderRejected rejected => TypedResults.ValidationProblem(rejected.Errors, title: "The order is not valid."),
        };

    private static Results<Ok<Order>, ProblemHttpResult> GetOrder(Guid id, OrderRepository repository) =>
        repository.Find(id) is { } order
            ? TypedResults.Ok(order)
            : TypedResults.Problem(statusCode: StatusCodes.Status404NotFound, title: "Order not found.");
}
