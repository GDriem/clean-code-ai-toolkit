using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Payments.Api.Tests;

public sealed class PaymentsEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly PaymentRequest ValidRequest = new("tok_visa_4242", 25.00m, "EUR");

    [Fact]
    public async Task Approved_charge_returns_200_with_authorization_code()
    {
        var response = await PostAsync(FakeCardProcessorHandler.Approves("AUTH-001"), ValidRequest);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        Assert.Equal("AUTH-001", body.RootElement.GetProperty("authorizationCode").GetString());
    }

    [Fact]
    public async Task Declined_charge_returns_422_problem_details()
    {
        var response = await PostAsync(FakeCardProcessorHandler.Declines("insufficient_funds"), ValidRequest);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var body = await ReadJsonAsync(response);
        Assert.Equal("https://errors.example.com/payment-declined", body.RootElement.GetProperty("type").GetString());
        Assert.Equal("Payment declined", body.RootElement.GetProperty("title").GetString());
        Assert.Equal(422, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("insufficient_funds", body.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Decline_reason_from_the_processor_is_returned_as_detail()
    {
        var response = await PostAsync(FakeCardProcessorHandler.Declines("expired_card"), ValidRequest);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        Assert.Equal("expired_card", body.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Unreachable_processor_returns_500()
    {
        var response = await PostAsync(FakeCardProcessorHandler.IsUnreachable(), ValidRequest);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Non_positive_amount_returns_400_without_calling_the_processor()
    {
        var response = await PostAsync(
            FakeCardProcessorHandler.IsUnreachable(),
            ValidRequest with { Amount = 0m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = await ReadJsonAsync(response);
        Assert.Equal(
            "Amount must be greater than zero.",
            body.RootElement.GetProperty("errors").GetProperty("amount")[0].GetString());
    }

    private async Task<HttpResponseMessage> PostAsync(FakeCardProcessorHandler processor, PaymentRequest request)
    {
        var client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.AddHttpClient<PaymentService>().ConfigurePrimaryHttpMessageHandler(() => processor)))
            .CreateClient();

        return await client.PostAsJsonAsync("/payments", request, TestContext.Current.CancellationToken);
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response) =>
        await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken),
            cancellationToken: TestContext.Current.CancellationToken);
}
