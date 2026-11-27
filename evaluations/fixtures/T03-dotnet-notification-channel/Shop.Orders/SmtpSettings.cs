namespace Shop.Orders;

public sealed record SmtpSettings(string Host, int Port, string FromAddress);
