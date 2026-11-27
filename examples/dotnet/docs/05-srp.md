# 05 · SRP (Single Responsibility Principle)

## Problem

`OrderProcessor.PlaceOrder` validates input, calculates tax, writes to "the database" and sends "the email".
Four different people (product, finance, DBA, marketing) can ask for changes to the same method, and testing
pricing requires a storage list and an outbox.

## Before

[`src/CleanCode.Before/Ex05_Srp/OrderProcessor.cs`](../src/CleanCode.Before/Ex05_Srp/OrderProcessor.cs)

```csharp
public decimal PlaceOrder(string email, List<(decimal Price, int Quantity)> lines)
{
    // 1) validation   2) pricing   3) persistence   4) notification
    ...
    Database.Add(email + ";" + total);
    Outbox.Add("To: " + email + " | Your order total is " + total);
    return total;
}
```

## After

[`Order.cs`](../src/CleanCode.After/Ex05_Srp/Order.cs) ·
[`PlaceOrderHandler.cs`](../src/CleanCode.After/Ex05_Srp/PlaceOrderHandler.cs)

```csharp
public sealed class PlaceOrderHandler(IOrderRepository orders, IOrderNotifier notifier)
{
    public decimal Handle(string customerEmail, IReadOnlyList<OrderLine> lines)
    {
        var order = Order.Create(customerEmail, lines);   // ordering rules
        var total = OrderPricing.TotalWithTax(order);     // finance rules

        orders.Save(order, total);                        // storage boundary
        notifier.NotifyOrderPlaced(order.CustomerEmail, total); // messaging boundary
        return total;
    }
}
```

## Principle

"A module should be responsible to one, and only one, actor" (Robert C. Martin).
In practice: one reason to change per unit.

## Why the change

- `Order.Create` owns validity; `OrderPricing` owns tax; the handler only orchestrates.
- Storage and email are real I/O boundaries, so they get interfaces (`IOrderRepository`, `IOrderNotifier`).
  Pricing is pure, so it gets no interface.

## Benefits

- Pricing is testable without fakes; the workflow is testable with tiny fakes.
- A change in email wording cannot break tax calculation.
- Invalid orders never reach storage or email (proved by a test).

## Trade-offs

- More files and types to navigate.
- Over-splitting ("one method per class") makes the flow hard to follow; group by reason to change, not by size.

## When NOT to apply

- Scripts, prototypes or tiny endpoints where all parts change together.
- Do not split cohesive logic just because a class is "long"; split when the reasons to change differ.

## Tests

[`tests/CleanCode.Tests/Ex05_SrpTests.cs`](../tests/CleanCode.Tests/Ex05_SrpTests.cs) compares totals,
storage and notification side effects, and validation errors, across both versions.
