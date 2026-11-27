namespace CleanCode.Before.Ex15_ErrorHandling;

public class StoredOrder
{
    public int Id;
    public bool Shipped;
    public bool Cancelled;
}

// Simulated persistence. When "Available" is false it behaves like a database that is down.
public class OrderDatabase
{
    public Dictionary<int, StoredOrder> Orders = new();
    public bool Available = true;

    public StoredOrder Load(int id)
    {
        if (!Available)
        {
            throw new IOException("Database connection lost");
        }

        return Orders.TryGetValue(id, out var order) ? order : null;
    }

    public void Save(StoredOrder order)
    {
        if (!Available)
        {
            throw new IOException("Database connection lost");
        }

        Orders[order.Id] = order;
    }
}

public class OrderCancellationService
{
    private readonly OrderDatabase _db;
    public string LastError; // SMELL: error state stored on the service; not thread-safe, easy to ignore.

    public OrderCancellationService(OrderDatabase db) => _db = db;

    public bool CancelOrder(int orderId)
    {
        try
        {
            var order = _db.Load(orderId);
            if (order == null)
            {
                // SMELL: generic Exception for an EXPECTED business outcome (control flow by exceptions).
                throw new Exception("Order not found");
            }

            if (order.Shipped)
            {
                throw new Exception("Order already shipped");
            }

            order.Cancelled = true;
            _db.Save(order);
            return true;
        }
        catch (Exception ex) // SMELL: catch-all - a lost DB connection looks exactly like "order not found".
        {
            LastError = ex.Message; // SMELL: the stack trace and exception type are thrown away.
            return false;
        }
    }

    public void CancelMany(IEnumerable<int> ids)
    {
        foreach (var id in ids)
        {
            try
            {
                CancelOrder(id);
            }
            catch
            {
                // SMELL: swallowed exception - "it never fails anyway".
            }
        }
    }

    public void Rethrow(int orderId)
    {
        try
        {
            _db.Load(orderId);
        }
        catch (IOException ex)
        {
            // SMELL: "throw ex" resets the stack trace; use "throw;" or don't catch at all.
            throw ex;
        }
    }
}
