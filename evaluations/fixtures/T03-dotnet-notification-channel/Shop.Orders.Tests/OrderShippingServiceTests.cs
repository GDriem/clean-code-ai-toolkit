using Microsoft.EntityFrameworkCore;

namespace Shop.Orders.Tests;

public sealed class OrderShippingServiceTests : IAsyncDisposable
{
    private readonly FakeSmtpServer _smtpServer = new();
    private readonly ShopDbContext _db = new(
        new DbContextOptionsBuilder<ShopDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task Shipping_a_paid_order_marks_it_shipped_and_emails_the_customer()
    {
        var order = await SeedOrderAsync(OrderStatus.Paid);
        var service = CreateService();

        await service.ShipAsync(order.Id, "TRACK-123", TestContext.Current.CancellationToken);

        var shipped = await _db.Orders.SingleAsync(o => o.Id == order.Id, TestContext.Current.CancellationToken);
        Assert.Equal(OrderStatus.Shipped, shipped.Status);
        Assert.Equal("TRACK-123", shipped.TrackingNumber);
        var email = Assert.Single(_smtpServer.Messages);
        Assert.Contains("To: ada@example.com", email, StringComparison.Ordinal);
        Assert.Contains("TRACK-123", email, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Shipping_an_unpaid_order_fails_and_sends_nothing()
    {
        var order = await SeedOrderAsync(OrderStatus.Pending);
        var service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ShipAsync(order.Id, "TRACK-123", TestContext.Current.CancellationToken));

        Assert.Empty(_smtpServer.Messages);
    }

    [Fact]
    public async Task Shipping_an_unknown_order_fails_and_sends_nothing()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ShipAsync(999, "TRACK-123", TestContext.Current.CancellationToken));

        Assert.Empty(_smtpServer.Messages);
    }

    private OrderShippingService CreateService() =>
        new(_db, new SmtpSettings("127.0.0.1", _smtpServer.Port, "shop@example.com"), TimeProvider.System);

    private async Task<Order> SeedOrderAsync(OrderStatus status)
    {
        var customer = new Customer
        {
            Name = "Ada",
            Email = "ada@example.com",
            PhoneNumber = "+15550100",
            NotificationPreference = NotificationPreference.Email,
        };
        var order = new Order
        {
            Customer = customer,
            Status = status,
            ShippingAddress = "1 Analytical Engine Way, London",
            Lines = [new OrderLine { ProductName = "Notebook", Quantity = 2, UnitPrice = 4.50m }],
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return order;
    }

    public async ValueTask DisposeAsync()
    {
        await _smtpServer.DisposeAsync();
        await _db.DisposeAsync();
    }
}
