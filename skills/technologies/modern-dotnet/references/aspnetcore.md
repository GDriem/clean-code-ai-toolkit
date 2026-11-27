# ASP.NET Core APIs

Open this file when building or reviewing HTTP APIs, middleware, DI registration, observability
or caching in ASP.NET Core. Combine with the `backend` skill for language-agnostic API design.
Check the project's ASP.NET Core version before using any API listed here.

## 1. Minimal APIs or controllers

- Minimal APIs: less ceremony, better Native AOT support, `TypedResults` give compile-time response
  metadata for OpenAPI. Default for new small/medium services.
- Controllers: fine for existing MVC codebases or when the team relies on MVC features (model
  binding conventions, filters, `ApiController` behaviours). Do not migrate working controllers
  just for style.

## 2. Minimal API structure

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IOrderStore, SqlOrderStore>();

var app = builder.Build();
app.UseExceptionHandler();   // unhandled exceptions -> ProblemDetails 500
app.UseStatusCodePages();    // empty 4xx/5xx -> ProblemDetails

var orders = app.MapGroup("/orders").WithTags("Orders").RequireAuthorization();
orders.MapGet("/{id:guid}", GetOrder);

app.Run();

static async Task<Results<Ok<OrderDto>, NotFound>> GetOrder(
    Guid id, IOrderStore store, CancellationToken ct)
{
    OrderDto? order = await store.FindAsync(id, ct);
    return order is null ? TypedResults.NotFound() : TypedResults.Ok(order);
}
```

- Use `TypedResults` and `Results<T1, T2, …>` return types so OpenAPI metadata and tests see the
  real outcomes.
- Group endpoints with `MapGroup` and apply shared metadata (auth, tags, filters, rate limiting)
  once. Organize groups in static extension methods per feature (`MapOrderEndpoints`) instead
  of one giant `Program.cs` — but do not add a framework for it.
- Keep handlers thin: bind → call the use case → map outcome to HTTP. Map domain outcome types
  (results, C# 15 unions) to `TypedResults` in one place.
- Bind a `CancellationToken` parameter and pass it down.

## 3. Errors: ProblemDetails

- `AddProblemDetails()` + `UseExceptionHandler()` + `UseStatusCodePages()` produce RFC 9457
  responses for unhandled exceptions and empty error status codes.
- Customize via `AddProblemDetails(o => o.CustomizeProblemDetails = ctx => …)` to add `traceId`
  or other extensions consistently.
- Use `IExceptionHandler` (.NET 8+) to translate specific exception types centrally; do not
  translate expected business outcomes via exceptions — return them as results.
- Return `TypedResults.Problem(...)`/`TypedResults.ValidationProblem(...)` for explicit errors.
- Never include exception messages or stack traces in production responses.

## 4. Validation

- .NET 10+: `builder.Services.AddValidation()` enables DataAnnotations validation for Minimal API
  parameters (query, header, body) via a source generator, returning 400 ProblemDetails. It must
  be called in the assembly that declares the endpoints/types. .NET 11 adds async validation
  (`AsyncValidationAttribute`, `IAsyncValidatableObject`).
- Before .NET 10, validate explicitly in the handler or an endpoint filter, or keep the project's
  existing library (e.g. FluentValidation) — do not add a second validation approach.
- To reject unknown JSON properties, set
  `JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow`.
- Business rules belong in the domain, not in attributes.

## 5. Dependency injection

| Lifetime | Use for | Pitfall |
|---|---|---|
| Singleton | Stateless services, caches, `HttpClient` factories, options | Capturing scoped/transient dependencies (captive dependency); thread safety |
| Scoped | Per-request units of work (`DbContext`, current user) | Resolving from a singleton or background thread outside a scope |
| Transient | Lightweight stateless helpers | Disposable transients resolved from the root container leak until shutdown |

- Turn on `ValidateScopes` and `ValidateOnBuild` (default in Development with
  `WebApplication`) to catch captive dependencies at startup.
- No service locator: do not inject `IServiceProvider` into business code. Exceptions: factories,
  hosted services creating scopes via `IServiceScopeFactory`, framework integration code.
- Use `IHttpClientFactory`/typed clients for outbound HTTP; never `new HttpClient()` per call.
- Keyed services (.NET 8+) for multiple implementations of one interface chosen by key — only when
  you really have several.
- Options pattern (`IOptions<T>`, `ValidateDataAnnotations()`, `ValidateOnStart()`) for config;
  secrets from user-secrets/Key Vault/environment, never `appsettings.json` in source control.

## 6. Observability

- OpenTelemetry: `AddOpenTelemetry().WithTracing(...).WithMetrics(...)` plus logging export,
  with ASP.NET Core, HttpClient and data-access instrumentation; export via OTLP. ASP.NET Core 11
  adds OpenTelemetry semantic-convention attributes on the request activity natively — check
  before adding duplicate enrichment.
- Logging: `ILogger<T>` with message templates; `[LoggerMessage]` source-generated methods for hot
  paths. Never log tokens, passwords, connection strings or unneeded PII.
- Health checks: `AddHealthChecks()`; separate liveness from readiness endpoints.

## 7. Resilience for outbound calls

- `Microsoft.Extensions.Http.Resilience` (.NET 8+): `AddStandardResilienceHandler()` on an
  `HttpClient` gives timeouts, retries with jittered backoff, circuit breaker and rate limiting
  with sensible defaults. Tune per dependency; do not stack another retry layer on top.
- Only add resilience to calls that cross the network.

## 8. Caching

- `HybridCache` (`Microsoft.Extensions.Caching.Hybrid`, introduced with .NET 9; check the
  package's supported TFMs): `GetOrCreateAsync` with stampede protection, in-memory L1 and
  optional distributed L2, tag-based invalidation. Prefer it over hand-rolled
  `IDistributedCache` get/set code.
- `IMemoryCache` for simple single-instance caching. .NET 11 emits OpenTelemetry metrics for
  `MemoryCache`.
- Output caching / response caching for whole responses; never cache per-user data in shared
  caches without varying by user.
- Cache only after measuring; define TTL and invalidation.

## 9. Security

- `AddAuthentication().AddJwtBearer(...)` or OIDC; `RequireAuthorization()` on groups; policies
  for authorization rules; resource-based authorization for object-level checks.
- HTTPS redirection and HSTS in production; CORS with explicit origins (no `AllowAnyOrigin` with
  credentials).
- Rate limiting middleware (.NET 7+) for public endpoints.
- Antiforgery for cookie-authenticated form posts.

## 10. Performance features (opt-in, measure)

- Response compression: Brotli/gzip; ASP.NET Core 11 adds zstd. Avoid compressing secrets over
  TLS with attacker-controlled input (BREACH) and already-compressed content.
- Native AOT: `WebApplication.CreateSlimBuilder`, source-generated JSON
  (`ConfigureHttpJsonOptions` + `JsonSerializerContext`), no reflection-heavy libraries. Treat
  IL2xxx/IL3xxx warnings as blockers.

## 11. Testing

- Integration tests with `WebApplicationFactory<TProgram>` against real dependencies in containers
  where feasible.
- Unit-test handlers/use cases directly; `TypedResults` make asserting outcomes easy.
- Assert ProblemDetails shape for error cases.
