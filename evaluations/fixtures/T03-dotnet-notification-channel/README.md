# Shop.Orders

Order shipping for the shop. When an order ships, the customer is notified.

- `Shop.Orders/` — EF Core `ShopDbContext`, `Order`/`Customer` entities, `OrderShippingService`, and
  the `ISmsGateway` client for the SMS provider (`HttpSmsGateway`).
- `Shop.Orders.Tests/` — xUnit v3 tests. They use the EF Core in-memory provider and start a fake SMTP
  server on a local TCP port (`FakeSmtpServer`). `FakeSmsGateway` is available for SMS tests.

## Build and test

Requires the .NET 11 SDK (see `global.json`).

```bash
dotnet build -warnaserror
dotnet test
```
