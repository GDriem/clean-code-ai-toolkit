using Legacy = CleanCode.Before.Ex05_Srp;
using Refactored = CleanCode.After.Ex05_Srp;

namespace CleanCode.Tests;

public sealed class Ex05_SrpTests
{
    private sealed class InMemoryOrders : Refactored.IOrderRepository
    {
        public List<(Refactored.Order Order, decimal Total)> Saved { get; } = [];

        public void Save(Refactored.Order order, decimal total) => Saved.Add((order, total));
    }

    private sealed class RecordingNotifier : Refactored.IOrderNotifier
    {
        public List<(string Email, decimal Total)> Sent { get; } = [];

        public void NotifyOrderPlaced(string customerEmail, decimal total) => Sent.Add((customerEmail, total));
    }

    [Fact]
    public void Placing_an_order_stores_it_notifies_and_returns_the_same_total_before_and_after()
    {
        var legacy = new Legacy.OrderProcessor();
        var legacyTotal = legacy.PlaceOrder("ana@shop.test", [(10m, 2), (5m, 1)]);

        var orders = new InMemoryOrders();
        var notifier = new RecordingNotifier();
        var refactoredTotal = new Refactored.PlaceOrderHandler(orders, notifier)
            .Handle("ana@shop.test", [new(10m, 2), new(5m, 1)]);

        Assert.Equal(30.25m, legacyTotal);
        Assert.Equal(legacyTotal, refactoredTotal);
        Assert.Single(legacy.Database);
        Assert.Single(legacy.Outbox);
        Assert.Equal(30.25m, Assert.Single(orders.Saved).Total);
        Assert.Equal(("ana@shop.test", 30.25m), Assert.Single(notifier.Sent));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Invalid_email_is_rejected_before_and_after(string email)
    {
        Assert.Throws<ArgumentException>(() => new Legacy.OrderProcessor().PlaceOrder(email, [(1m, 1)]));
        Assert.Throws<ArgumentException>(() => new Refactored.PlaceOrderHandler(new InMemoryOrders(), new RecordingNotifier())
            .Handle(email, [new(1m, 1)]));
    }

    [Fact]
    public void Empty_order_is_rejected_and_nothing_is_saved_or_sent()
    {
        var orders = new InMemoryOrders();
        var notifier = new RecordingNotifier();

        Assert.Throws<ArgumentException>(() => new Legacy.OrderProcessor().PlaceOrder("ana@shop.test", []));
        Assert.Throws<ArgumentException>(() => new Refactored.PlaceOrderHandler(orders, notifier).Handle("ana@shop.test", []));
        Assert.Empty(orders.Saved);
        Assert.Empty(notifier.Sent);
    }

    [Fact]
    public void Pricing_can_be_tested_without_any_storage_or_email()
    {
        var order = Refactored.Order.Create("ana@shop.test", [new(100m, 1)]);

        Assert.Equal(121m, Refactored.OrderPricing.TotalWithTax(order));
    }
}
