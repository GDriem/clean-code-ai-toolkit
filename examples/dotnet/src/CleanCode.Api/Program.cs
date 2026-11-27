using System.Text.Json.Serialization;
using CleanCode.After.Ordering;
using CleanCode.Api;

var builder = WebApplication.CreateBuilder(args);

// RFC 9457 ProblemDetails for every error response, including unhandled exceptions.
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(ProductCatalog.Demo);
builder.Services.AddSingleton<OrderRepository>();
builder.Services.AddSingleton<OrderService>();
builder.Services.AddSingleton<PaymentService>();

var app = builder.Build();

// Unexpected exceptions (e.g. PaymentGatewayUnavailableException) become a 500 ProblemDetails
// without leaking stack traces. Expected outcomes never get here: they are union cases.
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/", () => "CleanCode demo API");
app.MapOrderEndpoints();
app.MapPaymentEndpoints();

app.Run();

public partial class Program;
