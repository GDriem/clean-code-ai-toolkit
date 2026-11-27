using System.Net.Http.Json;

namespace Payments;

/// <summary>Charges cards through the external card processor's HTTP API.</summary>
public sealed class PaymentService(HttpClient httpClient)
{
    /// <summary>Charges the card.</summary>
    /// <exception cref="PaymentDeclinedException">The processor declined the charge.</exception>
    /// <exception cref="HttpRequestException">The processor could not be reached or failed.</exception>
    public async Task<PaymentApproved> ChargeAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "charges",
            new ProcessorChargeRequest(request.CardToken, request.Amount, request.Currency),
            cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<ProcessorChargeResponse>(cancellationToken)
            ?? throw new HttpRequestException("The card processor returned an empty response.");

        if (body.Status == "declined")
        {
            throw new PaymentDeclinedException(body.DeclineReason ?? "unknown");
        }

        return new PaymentApproved(body.AuthorizationCode
            ?? throw new HttpRequestException("The card processor approved the charge without an authorization code."));
    }

    private sealed record ProcessorChargeRequest(string CardToken, decimal Amount, string Currency);

    private sealed record ProcessorChargeResponse(string Status, string? AuthorizationCode, string? DeclineReason);
}
