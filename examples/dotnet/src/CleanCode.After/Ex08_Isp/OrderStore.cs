using System.Globalization;

namespace CleanCode.After.Ex08_Isp;

public sealed record Order(int Id, string Customer, decimal Total);

// Small, role-based interfaces: clients depend only on what they use.
public interface IOrderReader
{
    Order? FindById(int id);
}

public interface IOrderWriter
{
    void Save(Order order);
}

/// <summary>A read-only archive implements only the role it can honor.</summary>
public sealed class ArchivedOrderStore(IEnumerable<Order> orders) : IOrderReader
{
    private readonly Dictionary<int, Order> _orders = orders.ToDictionary(order => order.Id);

    public Order? FindById(int id) => _orders.GetValueOrDefault(id);
}

/// <summary>A live store can play both roles.</summary>
public sealed class InMemoryOrderStore : IOrderReader, IOrderWriter
{
    private readonly Dictionary<int, Order> _orders = [];

    public Order? FindById(int id) => _orders.GetValueOrDefault(id);

    public void Save(Order order) => _orders[order.Id] = order;
}

public sealed class OrderSummaryService(IOrderReader orders)
{
    public string Describe(int orderId) => orders.FindById(orderId) is { } order
        ? string.Create(CultureInfo.InvariantCulture, $"Order {order.Id} for {order.Customer}: {order.Total:0.00}")
        : string.Create(CultureInfo.InvariantCulture, $"Order {orderId} not found");
}
