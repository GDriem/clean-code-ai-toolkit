# EF Core

Open this file for data access with Entity Framework Core. Check the EF Core package version in
use (it normally matches the .NET major version) before using version-specific APIs. Combine with
the `backend` skill's data and transaction guidance.

## 1. Reads

- `AsNoTracking()` for read-only queries (or `QueryTrackingBehavior.NoTracking` as context
  default for read-heavy services). Track only what you will modify.
- **Project** to DTOs/read models with `Select` — loads only needed columns, avoids tracking,
  and avoids N+1 because navigation access inside the projection is translated to SQL.
- Paginate with keyset (`Where(x => x.Id > lastId).OrderBy(x => x.Id).Take(n)`) for large tables;
  `Skip/Take` for small ones. Always `OrderBy` before paging.
- Use async methods (`ToListAsync`, `FirstOrDefaultAsync`) with a `CancellationToken`.
- Stream large results with `AsAsyncEnumerable()` instead of materializing everything.

```csharp
var summaries = await db.Customers
    .AsNoTracking()
    .Where(c => c.Name.StartsWith(prefix))
    .Select(c => new CustomerSummary(c.Id, c.Name, c.Orders.Count, c.Orders.Sum(o => o.Total)))
    .ToListAsync(ct);
```

## 2. N+1 and loading strategies

- N+1 symptom: one query for parents, then one per parent (often via lazy loading in a loop).
  Detect with EF Core logging (`LogTo`, `EnableSensitiveDataLogging` **only** in development) or
  traces showing repeated DB spans.
- Fixes in order: projection; `Include`/`ThenInclude` when you need entities; batch load by IDs.
- Avoid lazy-loading proxies in web apps unless the team deliberately uses them; they hide N+1.
- Multiple collection `Include`s create a cartesian explosion; use `AsSplitQuery()` for them
  (trade-off: several round trips and no single-snapshot consistency without a transaction).
  Measure; single query is better for small collections.

## 3. Compiled queries

`EF.CompileAsyncQuery` removes query-compilation overhead for very hot, identical queries. EF
already caches query plans, so use compiled queries only when profiling shows translation cost
matters.

```csharp
public static class ShopQueries
{
    public static readonly Func<ShopContext, int, Task<Customer?>> CustomerById =
        EF.CompileAsyncQuery((ShopContext db, int id) =>
            db.Customers.AsNoTracking().FirstOrDefault(c => c.Id == id));
}
```

## 4. Writes

- Load → modify → `SaveChangesAsync` once per business operation; `SaveChanges` is already
  transactional for that call.
- Explicit transactions (`Database.BeginTransactionAsync`) only when several `SaveChanges` or raw
  SQL must be atomic. With retrying execution strategies, wrap the transaction in
  `Database.CreateExecutionStrategy().ExecuteAsync(...)`.
- Bulk changes: `ExecuteUpdateAsync`/`ExecuteDeleteAsync` (EF Core 7+) instead of loading rows.
  They bypass change tracking and interceptors — know the trade-off.
- Concurrency: configure a concurrency token (e.g. `rowversion`/`[Timestamp]`) on contended
  entities; handle `DbUpdateConcurrencyException` and surface 409/412.
- Enforce uniqueness with unique indexes; handle the resulting `DbUpdateException`.

## 5. Raw SQL

- `FromSql`/`SqlQuery`/`ExecuteSql` with interpolated strings are parameterized.
- `FromSqlRaw`/`ExecuteSqlRaw` with concatenated input is SQL injection. Use only with
  constant SQL and explicit `DbParameter`s.

## 6. DbContext lifetime

- Scoped per request (`AddDbContext`) in web apps. Never singleton; not thread-safe — no parallel
  queries on one context.
- In background services and parallel work, create a scope per unit of work or use
  `IDbContextFactory<T>`.
- `AddDbContextPool` reduces allocation in high-throughput apps; keep contexts free of per-request
  state when pooling.

## 7. Modeling

- Configure with `IEntityTypeConfiguration<T>` classes per entity once `OnModelCreating` grows.
- Value objects: owned types or complex types (EF Core 8+) instead of primitive obsession; value
  converters for strongly typed IDs.
- Keep entities persistence-friendly but protect invariants: private setters, methods for state
  changes, constructors for required data. Do not add domain-driven ceremony to plain CRUD tables.
- Global query filters for soft delete/multi-tenancy; remember `IgnoreQueryFilters()` exists and
  audit its use.

## 8. Migrations

- Review generated migrations and the SQL (`dotnet ef migrations script --idempotent`).
- Apply in deployment via scripts or migration bundles (`dotnet ef migrations bundle`), not by
  calling `Database.Migrate()` from many app instances at startup.
- Follow expand → migrate → contract for zero-downtime changes.
- Never edit applied migrations.

## 9. Testing

- Test against the real provider (e.g. SQL Server/PostgreSQL in containers). The in-memory
  provider does not behave like a relational database (no transactions, constraints or SQL
  translation); SQLite in-memory is closer but still differs.
- Assert generated SQL for critical queries with `ToQueryString()` in tests if regressions matter.

## 10. Native AOT and trimming

EF Core is not fully compatible with Native AOT/trimming and reports IL2026/IL3050 warnings;
check the current EF Core docs for precompiled-query support before choosing AOT for a data-heavy
service.
