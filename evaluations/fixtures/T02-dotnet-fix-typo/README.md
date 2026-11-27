# Users.Api

Minimal ASP.NET Core API for user registration (in-memory store).

- `Users.Api/Program.cs` — endpoints and request validation.
- `Users.Api.Tests/` — xUnit v3 integration tests (`WebApplicationFactory`).

## Build and test

Requires the .NET 11 SDK (see `global.json`).

```bash
dotnet build -warnaserror
dotnet test
```
