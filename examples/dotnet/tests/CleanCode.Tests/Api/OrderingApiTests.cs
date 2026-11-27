using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CleanCode.Tests.Api;

/// <summary>End-to-end tests of the minimal API (src/CleanCode.Api) built on the After design.</summary>
public sealed class OrderingApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Creating_a_valid_order_returns_201_with_prices_tax_and_location()
    {
        var response = await _client.PostAsJsonAsync("/orders", new
        {
            customerEmail = "ada@example.com",
            countryCode = "ES",
            lines = new[] { new { sku = "BOOK-CLEAN-CODE", quantity = 2 }, new { sku = "MUG-DOTNET", quantity = 1 } },
        }, Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var order = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal(82.50m, order.GetProperty("subtotal").GetDecimal());
        Assert.Equal(0m, order.GetProperty("discount").GetDecimal());
        Assert.Equal(17.32m, order.GetProperty("tax").GetDecimal()); // 17.325 with banker's rounding
        Assert.Equal(99.82m, order.GetProperty("total").GetDecimal());
        Assert.Equal("AwaitingPayment", order.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Volume_discount_and_coupon_are_applied_before_tax()
    {
        var order = await CreateOrderAsync("KEYBOARD-MECH", 1, coupon: "WELCOME5");

        Assert.Equal(19.90m, order.GetProperty("discount").GetDecimal());
        Assert.Equal(27.11m, order.GetProperty("tax").GetDecimal());
        Assert.Equal(156.21m, order.GetProperty("total").GetDecimal());
    }

    [Fact]
    public async Task Invalid_order_returns_400_validation_problem_details()
    {
        var response = await _client.PostAsJsonAsync("/orders", new
        {
            customerEmail = "not-an-email",
            countryCode = "XX",
            lines = new[] { new { sku = "DOES-NOT-EXIST", quantity = 0 } },
        }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var errors = (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("errors");
        Assert.True(errors.TryGetProperty("CustomerEmail", out _));
        Assert.True(errors.TryGetProperty("CountryCode", out _));
        Assert.Equal(2, errors.GetProperty("Lines").GetArrayLength());
    }

    [Fact]
    public async Task Approved_payment_returns_200_and_marks_the_order_as_paid()
    {
        var order = await CreateOrderAsync("MUG-DOTNET", 2);
        var id = order.GetProperty("id").GetGuid();

        var response = await PayAsync(id, order.GetProperty("total").GetDecimal(), "tok_visa");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.StartsWith("AUTH-", body.GetProperty("authorizationCode").GetString(), StringComparison.Ordinal);
        var stored = await _client.GetFromJsonAsync<JsonElement>($"/orders/{id}", Ct);
        Assert.Equal("Paid", stored.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Declined_payment_returns_402_problem_details()
    {
        var order = await CreateOrderAsync("MUG-DOTNET", 1);

        var response = await PayAsync(order.GetProperty("id").GetGuid(), order.GetProperty("total").GetDecimal(), "tok_declined");

        await AssertProblemAsync(response, HttpStatusCode.PaymentRequired, "Payment declined.");
    }

    [Fact]
    public async Task Payment_under_review_returns_202_accepted()
    {
        var order = await CreateOrderAsync("MUG-DOTNET", 1);
        var id = order.GetProperty("id").GetGuid();

        var response = await PayAsync(id, order.GetProperty("total").GetDecimal(), "tok_review");

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Equal($"/orders/{id}", response.Headers.Location?.OriginalString);
        var stored = await _client.GetFromJsonAsync<JsonElement>($"/orders/{id}", Ct);
        Assert.Equal("PaymentUnderReview", stored.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Wrong_amount_returns_400_problem_details()
    {
        var order = await CreateOrderAsync("MUG-DOTNET", 1);

        var response = await PayAsync(order.GetProperty("id").GetGuid(), 1m, "tok_visa");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Invalid payment amount.");
    }

    [Fact]
    public async Task Paying_an_unknown_order_returns_404_problem_details()
    {
        var response = await PayAsync(Guid.NewGuid(), 10m, "tok_visa");

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "Order not found.");
    }

    [Fact]
    public async Task Gateway_failure_is_exceptional_and_becomes_500_problem_details()
    {
        var order = await CreateOrderAsync("MUG-DOTNET", 1);

        var response = await PayAsync(order.GetProperty("id").GetGuid(), order.GetProperty("total").GetDecimal(), "tok_gateway_down");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private async Task<JsonElement> CreateOrderAsync(string sku, int quantity, string? coupon = null)
    {
        var response = await _client.PostAsJsonAsync("/orders", new
        {
            customerEmail = "ada@example.com",
            countryCode = "ES",
            lines = new[] { new { sku, quantity } },
            couponCode = coupon,
        }, Ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
    }

    private Task<HttpResponseMessage> PayAsync(Guid orderId, decimal amount, string cardToken) =>
        _client.PostAsJsonAsync("/payments", new { orderId, amount, cardToken }, Ct);

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string title)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.Equal(title, problem.GetProperty("title").GetString());
    }
}
