# 04 — C# moderno

---

## MC-01 — Primary constructors

**Pregunta:** ¿Qué afirmación sobre los parámetros `repository` y `logger` es correcta?

```csharp
public sealed class OrderService(IOrderRepository repository, ILogger<OrderService> logger)
{
    public async Task PlaceAsync(Order order, CancellationToken ct)
    {
        logger.LogInformation("Placing order {OrderId}", order.Id);
        await repository.AddAsync(order, ct);
    }
}
```

- **A)** Se convierten automáticamente en campos `readonly`.
- **B)** Quedan capturados y pueden reasignarse dentro de la clase; si necesitas garantizar inmutabilidad,
  asígnalos a un campo `readonly`.
- **C)** Los primary constructors solo funcionan en `record`.
- **D)** No se pueden usar con inyección de dependencias.

---

## MC-02 — Collection expressions

**Pregunta:** ¿Qué contiene `all`?

```csharp
int[] first = [1, 2, 3];
List<string> names = [];
int[] all = [.. first, 4, 5];
```

- **A)** Un arreglo dentado (`int[][]`) con `first` como primer elemento.
- **B)** Un arreglo nuevo con `1, 2, 3, 4, 5`.
- **C)** Un rango de `first` desde el índice 4 hasta el 5.
- **D)** No compila.

---

## MC-03 — Igualdad en records

**Pregunta:** ¿Qué imprime este código?

```csharp
public record Money(decimal Amount, string Currency);

var a = new Money(10m, "USD");
var b = new Money(10m, "USD");

Console.WriteLine(a == b);
```

- **A)** `False`, porque son dos instancias distintas.
- **B)** `True`, porque los records tienen igualdad por valor.
- **C)** No compila: `==` no está definido para records.
- **D)** Depende de si se sobrescribe `GetHashCode`.

---

## MC-04 — Miembros `required`

**Pregunta:** ¿Qué ocurre con este código?

```csharp
public sealed class CreateUserRequest
{
    public required string Email { get; init; }
    public string? DisplayName { get; init; }
}

var request = new CreateUserRequest { DisplayName = "Ana" };
```

- **A)** Compila y `Email` queda en `null`.
- **B)** Error de compilación: el miembro requerido `Email` debe inicializarse.
- **C)** Compila, pero lanza una excepción en tiempo de ejecución.
- **D)** Solo genera un warning de nullability.
