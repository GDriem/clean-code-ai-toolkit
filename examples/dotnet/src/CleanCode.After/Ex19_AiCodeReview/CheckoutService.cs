using System.Collections.Frozen;
using System.Net.Mail;

namespace CleanCode.After.Ex19_AiCodeReview;

/// <summary>
/// The email sender is a real I/O boundary (SMTP, a queue, a SaaS API), so an interface is justified:
/// production wires a real implementation, tests use an in-memory fake.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(string recipient, string body, CancellationToken cancellationToken);
}

/// <summary>A parameterized query: the SQL text is constant and user input travels as data.</summary>
public sealed record SqlQuery(string Text, IReadOnlyDictionary<string, object> Parameters);

public sealed class CheckoutService(IEmailSender emailSender, TimeProvider timeProvider)
{
    private static readonly FrozenDictionary<string, decimal> Prices = new Dictionary<string, decimal>
    {
        ["BOOK"] = 12.10m,
        ["PEN"] = 1.10m,
        ["MUG"] = 8.35m,
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<string, decimal> Coupons = new Dictionary<string, decimal>
    {
        ["SAVE10"] = 0.10m,
    }.ToFrozenDictionary();

    public static decimal Subtotal(IEnumerable<string> skus) => skus.Sum(sku => Prices[sku]);

    // Async all the way: no .Result, cancellation flows through.
    public static async Task<decimal> CalculateTotalAsync(IReadOnlyCollection<string> skus, string? couponCode, CancellationToken cancellationToken)
    {
        var subtotal = Subtotal(skus);
        var discountRate = await GetDiscountRateAsync(couponCode, cancellationToken);
        return Math.Round(subtotal - (subtotal * discountRate), 2, MidpointRounding.ToEven);
    }

    public static async Task<decimal> GetDiscountRateAsync(string? couponCode, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await Task.Yield(); // stands in for a real lookup (database, pricing service...)
        return couponCode is not null ? Coupons.GetValueOrDefault(couponCode) : 0m;
    }

    /// <summary>
    /// Returns a Task: the caller can await it, observe failures and cancel it.
    /// Invalid input is rejected up front; delivery failures propagate instead of being swallowed.
    /// </summary>
    public async Task SendConfirmationAsync(string email, decimal total, CancellationToken cancellationToken)
    {
        // MailAddress is a real parser; still not full RFC 5322, but it does not pretend otherwise.
        if (!MailAddress.TryCreate(email, out var address))
        {
            throw new ArgumentException($"'{email}' is not a valid email address.", nameof(email));
        }

        await emailSender.SendAsync(address.Address, FormattableString.Invariant($"Order confirmed: {total:0.00} EUR"), cancellationToken);
    }

    public static SqlQuery BuildOrdersByCustomerQuery(string customerName) =>
        new("SELECT Id, Total FROM Orders WHERE CustomerName = @customerName",
            new Dictionary<string, object> { ["@customerName"] = customerName });

    // Real timeouts are explicit and testable through TimeProvider.
    public async Task<decimal> GetDiscountWithTimeoutAsync(string? couponCode, TimeSpan timeout, CancellationToken cancellationToken)
    {
        using var timeoutSource = new CancellationTokenSource(timeout, timeProvider);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutSource.Token);
        return await GetDiscountRateAsync(couponCode, linked.Token);
    }

    public DateTimeOffset ConfirmedAtUtc() => timeProvider.GetUtcNow();
}
