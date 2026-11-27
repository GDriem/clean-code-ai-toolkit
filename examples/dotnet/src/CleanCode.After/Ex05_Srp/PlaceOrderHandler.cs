namespace CleanCode.After.Ex05_Srp;

// Storage and messaging are real boundaries (database, SMTP), so they get their own abstractions.
public interface IOrderRepository
{
    void Save(Order order, decimal total);
}

public interface IOrderNotifier
{
    void NotifyOrderPlaced(string customerEmail, decimal total);
}

/// <summary>Coordinates the use case. It only changes when the workflow itself changes.</summary>
public sealed class PlaceOrderHandler(IOrderRepository orders, IOrderNotifier notifier)
{
    public decimal Handle(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        var order = Order.Create(customerEmail, lines);
        var total = OrderPricing.TotalWithTax(order);

        orders.Save(order, total);
        notifier.NotifyOrderPlaced(order.CustomerEmail, total);

        return total;
    }
}
