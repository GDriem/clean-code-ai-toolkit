namespace Shop.Orders.Tests;

/// <summary>In-memory <see cref="ISmsGateway"/> that records every message it is asked to send.</summary>
public sealed class FakeSmsGateway : ISmsGateway
{
    private readonly List<(string PhoneNumber, string Message)> _sent = [];

    public IReadOnlyList<(string PhoneNumber, string Message)> Sent => _sent;

    public Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        _sent.Add((phoneNumber, message));
        return Task.CompletedTask;
    }
}
