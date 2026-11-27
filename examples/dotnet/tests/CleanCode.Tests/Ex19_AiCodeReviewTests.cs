using System.Globalization;

namespace CleanCode.Tests;

using After = CleanCode.After.Ex19_AiCodeReview;
using Before = CleanCode.Before.Ex19_AiCodeReview;

public sealed class Ex19_AiCodeReviewTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 27, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(new[] { "BOOK", "PEN" }, "SAVE10", "11.88")]
    [InlineData(new[] { "MUG" }, null, "8.35")]
    [InlineData(new[] { "PEN", "PEN", "PEN" }, "UNKNOWN", "3.30")]
    public async Task Totals_agree_for_the_happy_path(string[] skus, string? coupon, string expected)
    {
        // Task.Run: the legacy code blocks on .Result; running it off the test's SynchronizationContext
        // avoids exactly the deadlock that the review report flags.
        var before = await Task.Run(() => new Before.CheckoutService().CalculateTotal(skus, coupon!), TestContext.Current.CancellationToken);
        var after = await After.CheckoutService.CalculateTotalAsync(skus, coupon, TestContext.Current.CancellationToken);

        Assert.Equal(double.Parse(expected, CultureInfo.InvariantCulture), before);
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), after);
    }

    [Fact]
    public void Double_money_accumulates_binary_rounding_errors()
    {
        // 1.10 + 1.10 + 1.10 in double is 3.3000000000000003: rounding at the end hides it... sometimes.
        Assert.NotEqual(3.30, new Before.CheckoutService().Subtotal(["PEN", "PEN", "PEN"]));
        Assert.Equal(3.30m, After.CheckoutService.Subtotal(["PEN", "PEN", "PEN"]));
    }

    [Fact]
    public void String_concatenated_sql_is_injectable_parameterized_sql_is_not()
    {
        const string attack = "x' OR '1'='1";

        Assert.Contains("'x' OR '1'='1'", new Before.CheckoutService().BuildOrdersByCustomerQuery(attack), StringComparison.Ordinal);

        var query = After.CheckoutService.BuildOrdersByCustomerQuery(attack);
        Assert.Equal("SELECT Id, Total FROM Orders WHERE CustomerName = @customerName", query.Text);
        Assert.Equal(attack, query.Parameters["@customerName"]);
    }

    [Fact]
    public async Task Confirmation_is_awaitable_and_reaches_the_sender()
    {
        var sender = new RecordingEmailSender();
        var service = new After.CheckoutService(sender, new FixedTimeProvider(Now));

        await service.SendConfirmationAsync("ada@example.com", 11.88m, TestContext.Current.CancellationToken);

        Assert.Equal(("ada@example.com", "Order confirmed: 11.88 EUR"), Assert.Single(sender.Sent));
    }

    [Fact]
    public async Task Invalid_email_fails_loudly_instead_of_being_swallowed()
    {
        var service = new After.CheckoutService(new RecordingEmailSender(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SendConfirmationAsync("not-an-email", 1m, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Delivery_failures_propagate_to_the_caller()
    {
        var service = new After.CheckoutService(new FailingEmailSender(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SendConfirmationAsync("ada@example.com", 1m, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Cancellation_is_honoured()
    {
        var service = new After.CheckoutService(new RecordingEmailSender(), new FixedTimeProvider(Now));
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            service.GetDiscountWithTimeoutAsync("SAVE10", TimeSpan.FromSeconds(5), cancelled.Token));
    }

    [Fact]
    public void Time_comes_from_the_injected_time_provider() =>
        Assert.Equal(Now, new After.CheckoutService(new RecordingEmailSender(), new FixedTimeProvider(Now)).ConfirmedAtUtc());

    private sealed class RecordingEmailSender : After.IEmailSender
    {
        public List<(string Recipient, string Body)> Sent { get; } = [];

        public Task SendAsync(string recipient, string body, CancellationToken cancellationToken)
        {
            Sent.Add((recipient, body));
            return Task.CompletedTask;
        }
    }

    private sealed class FailingEmailSender : After.IEmailSender
    {
        public Task SendAsync(string recipient, string body, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("SMTP server unavailable");
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
