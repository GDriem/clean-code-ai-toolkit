# 08 · ISP (Interface Segregation Principle)

## Problem

`IOrderStore` mixes reading, writing, deleting, CSV export and sales reporting. A read-only archive of old
orders must implement all five methods, so four of them throw. `OrderSummaryService` needs one method but
depends on all five; any change to the reporting signature touches it.

## Before

[`src/CleanCode.Before/Ex08_Isp/OrderStore.cs`](../src/CleanCode.Before/Ex08_Isp/OrderStore.cs)

```csharp
public interface IOrderStore
{
    Order GetById(int id);
    void Save(Order order);
    void Delete(int id);
    string ExportToCsv();
    decimal GetMonthlySales(int year, int month);
}

public class ArchivedOrderStore : IOrderStore
{
    public void Save(Order order) => throw new NotSupportedException("Archive is read-only");
    public string ExportToCsv() => throw new NotImplementedException();
    ...
}
```

## After

[`src/CleanCode.After/Ex08_Isp/OrderStore.cs`](../src/CleanCode.After/Ex08_Isp/OrderStore.cs)

```csharp
public interface IOrderReader { Order? FindById(int id); }
public interface IOrderWriter { void Save(Order order); }

public sealed class ArchivedOrderStore(IEnumerable<Order> orders) : IOrderReader { ... }
public sealed class InMemoryOrderStore : IOrderReader, IOrderWriter { ... }

public sealed class OrderSummaryService(IOrderReader orders) { ... }
```

## Principle

Clients should not be forced to depend on methods they do not use. Design interfaces around the
client's role (reader, writer), not around the implementation's full capability.

## Why the change

- The archive implements only the role it can honor; "you cannot save to an archive" is now a compile-time fact.
- `OrderSummaryService` asks for `IOrderReader`, documenting that it never writes.
- Export and reporting were dropped from the example: nobody used them (YAGNI); when needed they get their own role interface.
- Nullable `Order?` makes "not found" explicit.

## Benefits

- No throwing stubs; easier fakes in tests (one method).
- Smaller blast radius for interface changes.

## Trade-offs

- More interfaces to name and register in DI.
- Splitting too finely ("one interface per method") fragments the model.

## When NOT to apply

- When every client really uses the whole interface.
- Do not create role interfaces for a class that has a single consumer and no test seam need; depend on the class.

## Tests

[`tests/CleanCode.Tests/Ex08_IspTests.cs`](../tests/CleanCode.Tests/Ex08_IspTests.cs) checks summaries in both
versions, that the Before archive throws on writes, and that the After archive is not a writer.
