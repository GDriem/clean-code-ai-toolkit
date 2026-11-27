# 01 — Clean Code

---

## CC-01 — El primer paso

**Pregunta:** Te piden mejorar este método. ¿Cuál es el cambio con mejor relación impacto/riesgo como
primer paso?

```csharp
public decimal Calc(List<Order> l, int t)
{
    decimal r = 0;
    foreach (var o in l)
        if (o.Status == 3 && (DateTime.UtcNow - o.CreatedAt).TotalDays <= t)
            r += o.Total;
    return r;
}
```

- **A)** Extraer una interfaz `IOrderCalculator` y registrarla en el contenedor de DI.
- **B)** Renombrar método, parámetros y variables, y reemplazar el `3` por un valor con nombre.
- **C)** Reescribirlo con LINQ en una sola línea.
- **D)** Agregar un comentario XML que explique qué hace el método.

---

## CC-02 — ¿Qué comentario sobrevive?

**Pregunta:** ¿Qué comentario(s) aporta(n) valor real al lector?

```csharp
// Increment i by 1
i++;

// The payment provider returns 503 during its nightly batch window (see INC-4821),
// so we retry before failing the checkout.
const int MaxPaymentRetries = 3;
```

- **A)** Ambos.
- **B)** Solo el primero.
- **C)** Solo el segundo.
- **D)** Ninguno: el buen código no necesita comentarios.

---

## CC-03 — ¿Duplicación o coincidencia?

**Pregunta:** Un agente de IA propone unificar estos dos métodos en un único `IsValidName`. ¿Qué haces?

```csharp
public static class CustomerRules
{
    public static bool IsValidCustomerName(string value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 100;
}

public static class CatalogRules
{
    public static bool IsValidProductName(string value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 100;
}
```

- **A)** Aceptar: es duplicación y DRY dice que hay que eliminarla.
- **B)** Mantenerlos separados si representan reglas de negocio distintas que pueden evolucionar por
  separado.
- **C)** Crear un `IValidator<T>` genérico con estrategias configurables.
- **D)** Mover el `100` a `appsettings.json` y unificar.

---

## CC-04 — La regla del Boy Scout

**Pregunta:** Pediste corregir un bug de redondeo en `CalculateTax`. El PR del agente incluye el fix y,
además, los cambios listados abajo. ¿Qué haces?

```csharp
// Fix requested:
public decimal CalculateTax(decimal amount) =>
    Math.Round(amount * TaxRate, 2, MidpointRounding.AwayFromZero);

// Also included in the same PR:
// - Reformatted 43 unrelated files
// - Renamed public method GetCustomer -> FetchCustomerAsync (breaking change)
// - Replaced Newtonsoft.Json with System.Text.Json in 3 projects
```

- **A)** Aprobar todo: deja el código mejor de lo que lo encontró.
- **B)** Pedir que el PR se limite al fix (y mejoras pequeñas en el código tocado); el resto, en PRs
  separados y acordados.
- **C)** Rechazar cualquier mejora que no sea el fix, incluso renombrar una variable local confusa en
  `CalculateTax`.
- **D)** Aprobar todo y hacer *squash* para que quede un solo commit.
