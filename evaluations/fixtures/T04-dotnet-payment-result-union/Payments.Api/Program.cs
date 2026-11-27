using Payments;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddHttpClient<PaymentService>(client =>
    client.BaseAddress = new Uri(builder.Configuration["CardProcessor:BaseUrl"] ?? "https://card-processor.invalid/"));

var app = builder.Build();

app.UseExceptionHandler();

app.MapPost("/payments", async (PaymentRequest request, PaymentService payments, CancellationToken cancellationToken) =>
{
    if (request.Amount <= 0)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["amount"] = ["Amount must be greater than zero."],
        });
    }

    try
    {
        var approved = await payments.ChargeAsync(request, cancellationToken);
        return Results.Ok(new { authorizationCode = approved.AuthorizationCode });
    }
    catch (PaymentDeclinedException ex)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status422UnprocessableEntity,
            title: "Payment declined",
            detail: ex.Reason,
            type: "https://errors.example.com/payment-declined");
    }
});

app.Run();

public partial class Program;
