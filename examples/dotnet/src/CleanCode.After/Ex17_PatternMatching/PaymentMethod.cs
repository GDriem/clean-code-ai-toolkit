namespace CleanCode.After.Ex17_PatternMatching;

/// <summary>
/// C# 15 closed hierarchy: only the direct descendants declared in this assembly exist,
/// so a switch over PaymentMethod is exhaustive without a default arm.
/// </summary>
public closed record class PaymentMethod;

public sealed record class Card(string Brand, string Last4) : PaymentMethod;

public sealed record class BankTransfer(string Iban) : PaymentMethod;

public sealed record class Wallet(string Provider) : PaymentMethod;

public sealed record class GiftCard(decimal Balance) : PaymentMethod;
