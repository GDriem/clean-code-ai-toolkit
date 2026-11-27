# 03 — Sobreingeniería

---

## OE-01 — El segundo descuento

**Pregunta:** Llega un requisito nuevo: los estudiantes tienen 5% de descuento. Hoy el código es este.
¿Qué cambio propones?

```csharp
public static decimal ApplyDiscount(decimal subtotal, Customer customer) =>
    customer.IsVip ? subtotal * 0.90m : subtotal;
```

- **A)** Crear `IDiscountStrategy`, `VipDiscountStrategy`, `StudentDiscountStrategy`,
  `DiscountStrategyFactory` y registrarlos en DI.
- **B)** Extender la expresión (por ejemplo, con un `switch`) usando constantes con nombre, y agregar
  tests para ambos descuentos.
- **C)** Implementar un motor de reglas con la configuración de descuentos en JSON.
- **D)** Crear una clase base abstracta `Discount` con *template method*.

---

## OE-02 — Repositorio genérico sobre EF Core

**Pregunta:** Aplicación CRUD pequeña con EF Core. Un agente genera esto “para seguir buenas prácticas”.
¿Qué opinas?

```csharp
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}

public sealed class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    public async Task<IEnumerable<T>> GetAllAsync() => await db.Set<T>().ToListAsync();
    // ...
}
```

- **A)** Es necesario: sin repositorio no se puede testear.
- **B)** Suele ser redundante: `DbContext` ya es unidad de trabajo y `DbSet<T>` ya es un repositorio;
  usar el `DbContext` directamente o servicios de consulta específicos.
- **C)** Le falta agregar `ISpecification<T>` para que sea completo.
- **D)** Hay que reemplazar EF Core por Dapper.

---

## OE-03 — El reloj propio

**Pregunta:** Necesitas testear código que depende de la hora actual (.NET 8 o superior). ¿Qué haces?

```csharp
public sealed class SubscriptionService
{
    public bool IsExpired(Subscription subscription) =>
        subscription.ExpiresAt < DateTimeOffset.UtcNow;
}
```

- **A)** Crear `IDateTimeProvider`, `SystemDateTimeProvider` y un mock para los tests.
- **B)** Inyectar el `TimeProvider` del framework y usar un `TimeProvider` falso en los tests.
- **C)** Dejar `DateTimeOffset.UtcNow` y no testear ese método.
- **D)** Crear una propiedad estática global `Clock.Now` que los tests puedan sobrescribir.

---

## OE-04 — El endpoint de health

**Pregunta:** API con tres endpoints. Un agente propone migrar este endpoint a
`GetHealthQuery` + `GetHealthQueryHandler` + `IPipelineBehavior` de logging y validación con un mediador.
¿Qué haces?

```csharp
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
```

- **A)** Aceptar: CQRS y mediador desde el día uno evitan problemas futuros.
- **B)** Rechazar: mantener el endpoint mínimo (o usar los health checks del framework si se necesitan
  chequeos reales).
- **C)** Aceptar solo el `IPipelineBehavior` de logging.
- **D)** Mover el endpoint a un controlador MVC.
