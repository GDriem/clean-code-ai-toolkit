using System.Net;
using System.Text;

namespace Payments.Api.Tests;

/// <summary>Stands in for the external card processor: returns a canned response or throws.</summary>
public sealed class FakeCardProcessorHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
{
    public static FakeCardProcessorHandler Approves(string authorizationCode) =>
        new(() => Json($$"""{"status":"approved","authorizationCode":"{{authorizationCode}}"}"""));

    public static FakeCardProcessorHandler Declines(string reason) =>
        new(() => Json($$"""{"status":"declined","declineReason":"{{reason}}"}"""));

    public static FakeCardProcessorHandler IsUnreachable() =>
        new(() => throw new HttpRequestException("Connection refused"));

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromResult(respond());

    private static HttpResponseMessage Json(string json) =>
        new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
}
