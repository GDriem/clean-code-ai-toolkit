using System.Net.Http.Json;

namespace Shop.Orders;

/// <summary>Sends SMS messages through the provider's HTTP API.</summary>
public sealed class HttpSmsGateway(HttpClient httpClient) : ISmsGateway
{
    public async Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "messages",
            new { to = phoneNumber, body = message },
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
