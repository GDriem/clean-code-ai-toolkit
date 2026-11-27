using System.Collections.Concurrent;

namespace CleanCode.After.Ordering;

/// <summary>
/// In-memory persistence. Deliberately a concrete class: there is a single implementation and the
/// API tests run against it. Extract an interface the day a second implementation (e.g. EF Core) exists.
/// </summary>
public sealed class OrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public void Save(Order order) => _orders[order.Id] = order;

    public Order? Find(Guid id) => _orders.GetValueOrDefault(id);
}
