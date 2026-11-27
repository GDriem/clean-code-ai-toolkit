namespace Shop.Orders;

/// <summary>Client for the SMS provider. Implemented by <see cref="HttpSmsGateway"/>.</summary>
public interface ISmsGateway
{
    Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}
