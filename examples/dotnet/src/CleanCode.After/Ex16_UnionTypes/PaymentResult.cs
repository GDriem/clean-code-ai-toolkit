namespace CleanCode.After.Ex16_UnionTypes;

// Each outcome is its own type, carrying exactly the data that makes sense for it.
public sealed record PaymentApproved(string AuthorizationCode, decimal Amount);

public sealed record PaymentDeclined(string Reason);

public sealed record InvalidAmount(decimal Amount, string Reason);

public sealed record PaymentPending(string ReviewReference, DateTimeOffset ReviewDeadline);

/// <summary>
/// C# 15 union: a PaymentResult is exactly ONE of these four cases, and the compiler knows it.
/// A switch over it that forgets a case produces CS8509 (an error in this repo: TreatWarningsAsErrors).
/// </summary>
public union PaymentResult(PaymentApproved, PaymentDeclined, InvalidAmount, PaymentPending);
