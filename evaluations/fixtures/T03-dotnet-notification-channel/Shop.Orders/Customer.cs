namespace Shop.Orders;

public enum NotificationPreference
{
    Email,
    Sms,
}

public sealed class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public string? PhoneNumber { get; set; }

    public NotificationPreference NotificationPreference { get; set; } = NotificationPreference.Email;
}
