# 06 — Código generado por IA

---

## AI-01 — El buscador de clientes

**Pregunta:** Un agente generó este endpoint y “funciona en las pruebas”. ¿Cuál es el problema más grave?

```csharp
app.MapGet("/customers", async (string name, AppDbContext db) =>
    await db.Customers
        .FromSqlRaw($"SELECT * FROM Customers WHERE Name LIKE '%{name}%'")
        .ToListAsync());
```

- **A)** El rendimiento de `LIKE '%...%'`.
- **B)** Inyección SQL: el valor del usuario se concatena en el SQL.
- **C)** Falta el sufijo `Async` en el nombre del endpoint.
- **D)** Debería usar Dapper en vez de EF Core.

---

## AI-02 — 95 % de cobertura

**Pregunta:** El agente reporta “todos los tests pasan, cobertura 95 %”. Uno de los tests es este.
¿Qué opinas?

```csharp
[Fact]
public void CalculateTotal_ReturnsTotal()
{
    var calculator = Substitute.For<IPriceCalculator>();
    calculator.CalculateTotal(Arg.Any<Order>()).Returns(100m);

    var total = calculator.CalculateTotal(new Order());

    Assert.Equal(100m, total);
}
```

- **A)** Está bien: es un test unitario aislado.
- **B)** El test verifica el mock, no el código de producción; no protege contra ninguna regresión.
- **C)** Está bien, pero debería usar otra librería de mocks.
- **D)** Solo le falta seguir la convención `Given_When_Then` en el nombre.

---

## AI-03 — Que no explote

**Pregunta:** Pediste “evitar que el checkout devuelva 500”. El agente hizo este cambio. ¿Qué haces?

```csharp
app.MapPost("/checkout", async (Order order, IPaymentGateway gateway) =>
{
    try
    {
        await gateway.ChargeAsync(order);
    }
    catch (Exception)
    {
        // TODO: handle
    }

    return Results.Ok();
});
```

- **A)** Aceptar: ya no hay errores 500.
- **B)** Rechazar: se traga cualquier error y responde `200` aunque el cobro falle; manejar fallos
  esperados de forma explícita y dejar que lo inesperado se registre y se propague.
- **C)** Aceptar si se cambia por `catch (Exception ex) { Console.WriteLine(ex); }`.
- **D)** Agregar reintentos automáticos a todas las llamadas del sistema.

---

## AI-04 — El paquete misterioso

**Pregunta:** Para validar JSON, el agente agregó esta dependencia que nadie del equipo conoce.
¿Qué haces?

```xml
<ItemGroup>
  <PackageReference Include="Contoso.Json.AutoValidate" Version="3.1.0" />
</ItemGroup>
```

- **A)** Aceptar si el proyecto compila.
- **B)** Verificar que el paquete exista y sea legítimo (autor, descargas, licencia, vulnerabilidades) y si
  el framework ya resuelve el problema, antes de aceptarlo.
- **C)** Eliminar todas las dependencias de terceros del proyecto.
- **D)** Cambiar la versión por `*` para tener siempre la última.
