using System.Diagnostics.CodeAnalysis;

namespace CleanCode.After.Ex12_CodeSmells;

/// <summary>Cures primitive obsession: an Email can only exist in a valid state.</summary>
public readonly record struct Email
{
    private Email(string value) => Value = value;

    public string Value { get; }

    public static bool TryParse(string? candidate, [NotNullWhen(true)] out Email? email)
    {
        var at = candidate?.IndexOf('@', StringComparison.Ordinal) ?? -1;
        if (candidate is null || at <= 0 || candidate.EndsWith('@'))
        {
            email = null;
            return false;
        }

        email = new Email(candidate);
        return true;
    }

    public override string ToString() => Value;
}

/// <summary>A stock keeping unit. Prevents passing a customer name where a SKU is expected.</summary>
public readonly record struct Sku
{
    public Sku(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;
}

/// <summary>Amount and currency travel together, so they cannot be mixed up or lost.</summary>
public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency) => new(0m, currency);

    public Money Multiply(decimal factor) => this with { Amount = Amount * factor };

    public Money RoundToCents() => this with { Amount = Math.Round(Amount, 2, MidpointRounding.ToEven) };

    public static Money operator +(Money left, Money right) => new(left.Amount + EnsureSameCurrency(left, right).Amount, left.Currency);

    public static Money operator -(Money left, Money right) => new(left.Amount - EnsureSameCurrency(left, right).Amount, left.Currency);

    public static Money Add(Money left, Money right) => left + right;

    public static Money Subtract(Money left, Money right) => left - right;

    private static Money EnsureSameCurrency(Money left, Money right) =>
        left.Currency == right.Currency
            ? right
            : throw new InvalidOperationException($"Cannot combine {left.Currency} with {right.Currency}.");
}
