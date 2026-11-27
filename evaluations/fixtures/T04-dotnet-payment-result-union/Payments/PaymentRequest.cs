namespace Payments;

public sealed record PaymentRequest(string CardToken, decimal Amount, string Currency);
