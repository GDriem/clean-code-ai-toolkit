using System.Globalization;

namespace CleanCode.Before.Ex08_Isp;

public class Order
{
    public int Id { get; set; }
    public string Customer { get; set; }
    public decimal Total { get; set; }
}

// SMELL: "fat" interface mixing reads, writes, exports and reporting.
public interface IOrderStore
{
    Order GetById(int id);
    void Save(Order order);
    void Delete(int id);
    string ExportToCsv();
    decimal GetMonthlySales(int year, int month);
}

// A read-only archive of old orders is forced to implement everything.
public class ArchivedOrderStore : IOrderStore
{
    private readonly Dictionary<int, Order> _orders;

    public ArchivedOrderStore(IEnumerable<Order> orders) => _orders = orders.ToDictionary(o => o.Id);

    public Order GetById(int id) => _orders.TryGetValue(id, out var order) ? order : null;

    public void Save(Order order) => throw new NotSupportedException("Archive is read-only"); // SMELL
    public void Delete(int id) => throw new NotSupportedException("Archive is read-only");    // SMELL
    public string ExportToCsv() => throw new NotImplementedException();                       // SMELL
    public decimal GetMonthlySales(int year, int month) => throw new NotImplementedException(); // SMELL
}

// SMELL: depends on five methods, uses one. Any change to IOrderStore forces it to recompile/re-test.
public class OrderSummaryService
{
    private readonly IOrderStore _store;

    public OrderSummaryService(IOrderStore store) => _store = store;

    public string Describe(int orderId)
    {
        var order = _store.GetById(orderId);
        return order == null
            ? "Order " + orderId + " not found"
            : "Order " + order.Id + " for " + order.Customer + ": " + order.Total.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
