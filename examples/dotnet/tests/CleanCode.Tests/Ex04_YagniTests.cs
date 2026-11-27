using Legacy = CleanCode.Before.Ex04_Yagni;
using Refactored = CleanCode.After.Ex04_Yagni;

namespace CleanCode.Tests;

public sealed class Ex04_YagniTests
{
    public static TheoryData<string, decimal, string> Confirmations => new()
    {
        { "A-1001", 59.90m, "Order A-1001 confirmed. Total: 59.90" },
        { "A-1002", 1234.5m, "Order A-1002 confirmed. Total: 1234.50" },
    };

    [Theory]
    [MemberData(nameof(Confirmations))]
    public void Confirmation_body_is_the_same_before_and_after(string orderId, decimal total, string expectedBody)
    {
        Assert.Equal(expectedBody, new Legacy.NotificationComposer().ComposeOrderConfirmation(orderId, total));
        Assert.Equal(expectedBody, Refactored.OrderConfirmation.ComposeEmail(orderId, total).Body);
    }

    [Fact]
    public void Confirmation_email_has_a_subject_naming_the_order()
    {
        var email = Refactored.OrderConfirmation.ComposeEmail("A-1001", 10m);

        Assert.Equal("Order A-1001 confirmed", email.Subject);
    }

    [Fact]
    public void Before_exposes_options_that_only_throw()
    {
        var options = new Legacy.NotificationOptions { Channel = Legacy.Channel.Sms };

        Assert.Throws<NotImplementedException>(
            () => new Legacy.NotificationComposer().ComposeOrderConfirmation("A-1", 1m, options));
    }
}
