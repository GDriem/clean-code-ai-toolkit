# Payments

Card payments API. `PaymentService` calls an external card processor over HTTP; the `POST /payments`
endpoint returns `200` with the authorization code, `422` (ProblemDetails) when the card is declined,
`400` for an invalid amount and `500` (ProblemDetails) when the processor cannot be reached.

- `Payments/` — `PaymentService` and payment types.
- `Payments.Api/` — Minimal API (`Program.cs`).
- `Payments.Api.Tests/` — xUnit v3 integration tests (`WebApplicationFactory`, fake processor handler).
- `checks/add-pending-case.sh` — check used by the evaluation harness; not part of the app.

## Build and test

Requires the .NET 11 SDK (`net11.0`, C# 15; see `global.json`). Warnings are errors.

```bash
dotnet build -warnaserror
dotnet test
```
