# 03 — Sobreingeniería · Soluciones

> No proyectar este archivo durante la votación.

---

## OE-01 — El segundo descuento

**Respuesta recomendada:** **B**

**Explicación:** Con dos variantes simples, estables y sin datos propios, un `switch` con nombres claros
es la solución más legible y fácil de testear. Strategy + factory + DI (opción A) añade cinco tipos y un
registro para expresar dos multiplicaciones. Es exactamente el patrón que los agentes de IA tienden a
generar cuando “aplican SOLID” sin contexto.

```csharp
private const decimal VipDiscount = 0.10m;
private const decimal StudentDiscount = 0.05m;

public static decimal ApplyDiscount(decimal subtotal, Customer customer) => customer switch
{
    { IsVip: true } => subtotal * (1 - VipDiscount),
    { IsStudent: true } => subtotal * (1 - StudentDiscount),
    _ => subtotal,
};
```

Ojo con una decisión de negocio oculta: ¿qué pasa si un cliente es VIP **y** estudiante? El orden del
`switch` la hace explícita; pregúntala al dueño del producto en vez de inventarla.

**Principio relacionado:** KISS, YAGNI, OCP aplicado con contexto (“cerrado a modificación” cuando la
variación es real y frecuente).

**Trade-offs:** Si los descuentos crecen (10+ tipos), tienen datos y reglas propias, o los agregan equipos
distintos, el `switch` empieza a ser un punto de conflicto; ese es el momento de introducir
polimorfismo.

**Contextos donde otra respuesta puede ser válida:**
- **A** cuando hay muchas variantes, cambian con frecuencia, o vienen de plugins/módulos independientes.
- **C** cuando negocio necesita cambiar descuentos sin desplegar (y existe el presupuesto para testear y
  gobernar ese motor).

---

## OE-02 — Repositorio genérico sobre EF Core

**Respuesta recomendada:** **B**

**Explicación:** `DbContext` implementa Unit of Work y `DbSet<T>` implementa un repositorio. Un
`IRepository<T>` genérico encima suele **ocultar** capacidades (proyecciones, `Include`, `AsNoTracking`,
consultas compiladas) y además introduce fallos sutiles: `GetAllAsync` devuelve `IEnumerable<T>`
materializado, así que cualquier filtro posterior ocurre en memoria. Para tests de integración, EF Core
funciona con SQLite en memoria o contenedores (Testcontainers).

**Principio relacionado:** No añadir indirección sin beneficio; “abstracciones con fugas”.

**Trade-offs:** Usar `DbContext` directamente acopla la capa de aplicación a EF Core. En muchos sistemas
es una decisión aceptable y explícita.

**Contextos donde otra respuesta puede ser válida:**
- Repositorios **específicos del agregado** (`IOrderRepository.GetWithLinesAsync`) en un dominio rico
  (DDD) donde quieres aislar el modelo de la persistencia.
- Cuando conviven varios almacenes (SQL + documento) detrás de un mismo contrato.
- **A** es falsa como absoluto, aunque algunos equipos prefieren repositorios para tests unitarios
  rápidos.

---

## OE-03 — El reloj propio

**Respuesta recomendada:** **B**

**Explicación:** Desde .NET 8 existe `System.TimeProvider`, una abstracción del framework para el tiempo
(incluye `GetUtcNow()` y timers). En tests se usa `FakeTimeProvider` (paquete
`Microsoft.Extensions.TimeProvider.Testing`). Crear tu propio `IDateTimeProvider` es reinventar algo que
ya existe y que otras librerías del ecosistema ya entienden.

```csharp
public sealed class SubscriptionService(TimeProvider timeProvider)
{
    public bool IsExpired(Subscription subscription) =>
        subscription.ExpiresAt < timeProvider.GetUtcNow();
}
```

**Principio relacionado:** No reinventar lo que el framework ya ofrece; testabilidad mediante inyección
de dependencias.

**Trade-offs:** Un parámetro más en el constructor. Alternativa aún más simple: pasar `now` como
argumento al método (función pura).

**Contextos donde otra respuesta puede ser válida:**
- **A** en código que debe compilar contra versiones anteriores a .NET 8 sin el paquete de
  compatibilidad.
- Pasar la hora como parámetro (`IsExpired(subscription, now)`) es a menudo la opción más simple de
  todas.
- **D** introduce estado global mutable: tests que se interfieren al correr en paralelo.

---

## OE-04 — El endpoint de health

**Respuesta recomendada:** **B**

**Explicación:** Tres tipos y un pipeline para devolver `200 OK` no aportan nada que el lector pueda
usar; solo añaden indirección y navegación. Si se necesitan chequeos reales (base de datos, dependencias),
ASP.NET Core ya trae health checks (`AddHealthChecks()` + `MapHealthChecks("/health")`).

**Principio relacionado:** YAGNI, KISS; elegir la herramienta del framework antes que un patrón genérico.

**Trade-offs:** Si el resto del sistema ya usa un mediador de forma consistente, un endpoint distinto
puede romper la uniformidad; aun así, el health check es un caso especial razonable.

**Contextos donde otra respuesta puede ser válida:**
- **A/C** en un sistema grande donde un mediador ya es la convención del equipo y aporta *cross-cutting
  concerns* comunes (auditoría, transacciones). Incluso ahí, el health check suele quedar fuera.
- **D** si el proyecto ya usa exclusivamente controladores; por consistencia, no por calidad intrínseca.
