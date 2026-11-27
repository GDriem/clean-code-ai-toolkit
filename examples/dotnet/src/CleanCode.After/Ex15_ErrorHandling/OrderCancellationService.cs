namespace CleanCode.After.Ex15_ErrorHandling;

public enum OrderStatus
{
    Placed,
    Shipped,
    Cancelled,
}

public sealed record Order(int Id, OrderStatus Status);

/// <summary>Expected business outcomes are values, not exceptions.</summary>
public enum CancellationOutcome
{
    Cancelled,
    NotFound,
    AlreadyShipped,
}

/// <summary>
/// Persistence boundary. The interface is justified: it is real I/O, and tests need a store
/// that fails like a database that went down.
/// </summary>
public interface IOrderStore
{
    Order? Find(int orderId);

    void Save(Order order);
}

public sealed class InMemoryOrderStore : IOrderStore
{
    private readonly Dictionary<int, Order> _orders = [];

    public Order? Find(int orderId) => _orders.GetValueOrDefault(orderId);

    public void Save(Order order) => _orders[order.Id] = order;
}

public sealed class OrderCancellationService(IOrderStore store)
{
    /// <summary>
    /// Expected outcomes (not found, already shipped) are returned.
    /// Programming errors (invalid id) throw ArgumentOutOfRangeException.
    /// Infrastructure failures (e.g. IOException from the store) are NOT caught here: this layer cannot
    /// fix them, so they propagate to the boundary (ASP.NET Core exception handler → 500 ProblemDetails).
    /// </summary>
    public CancellationOutcome Cancel(int orderId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderId);

        var order = store.Find(orderId);
        if (order is null)
        {
            return CancellationOutcome.NotFound;
        }

        if (order.Status == OrderStatus.Shipped)
        {
            return CancellationOutcome.AlreadyShipped;
        }

        store.Save(order with { Status = OrderStatus.Cancelled });
        return CancellationOutcome.Cancelled;
    }

    /// <summary>Each outcome is reported; nothing is swallowed. An infrastructure failure stops the batch.</summary>
    public IReadOnlyDictionary<int, CancellationOutcome> CancelMany(IEnumerable<int> orderIds) =>
        orderIds.Distinct().ToDictionary(id => id, Cancel);
}
