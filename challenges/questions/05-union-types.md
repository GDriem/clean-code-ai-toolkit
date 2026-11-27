# 05 — Union types y jerarquías cerradas (C# 15 / .NET 11)

Contexto común para los retos de este bloque:

```csharp
public sealed record PaymentApproved(string AuthorizationCode, decimal Amount);
public sealed record PaymentDeclined(string Reason);

public union PaymentResult(PaymentApproved, PaymentDeclined);
```

---

## UT-01 — Llega un caso nuevo

**Pregunta:** Meses después alguien agrega `PaymentPending` a la unión, pero no toca `Describe`.
¿Qué ocurre?

```csharp
public sealed record PaymentPending(string ReviewId);

public union PaymentResult(PaymentApproved, PaymentDeclined, PaymentPending);

static string Describe(PaymentResult result) => result switch
{
    PaymentApproved approved => $"Approved {approved.AuthorizationCode}",
    PaymentDeclined declined => $"Declined: {declined.Reason}",
};
```

- **A)** Compila sin avisos y `Describe` devuelve `null` para `PaymentPending`.
- **B)** El compilador avisa que el `switch` no es exhaustivo; con warnings como errores, el build falla.
- **C)** La unión lanza una excepción al crear un `PaymentPending`.
- **D)** No pasa nada, porque `PaymentPending` no hereda de nada.

---

## UT-02 — El descarte cómodo

**Pregunta:** ¿Qué riesgo introduce este código?

```csharp
static decimal Fee(PaymentResult result) => result switch
{
    PaymentApproved approved => approved.Amount * 0.02m,
    _ => 0m,
};
```

- **A)** Ninguno; es más conciso.
- **B)** El `_` oculta casos futuros: un caso nuevo cobraría `0` en silencio, sin aviso del compilador.
- **C)** No compila: las uniones no admiten `_`.
- **D)** Es más lento que listar todos los casos.

---

## UT-03 — ¿Excepción, bool o unión?

**Pregunta:** En tu dominio, un pago rechazado es un resultado **esperado** (fondos insuficientes,
tarjeta vencida). ¿Qué firma prefieres para el gateway?

```csharp
// Option 1
bool TryCharge(Order order, out string? error);

// Option 2
// Throws PaymentDeclinedException when the bank declines
PaymentApproved Charge(Order order);

// Option 3
Task<PaymentResult> ChargeAsync(Order order, CancellationToken ct);
```

- **A)** Opción 1: `bool` + `out`.
- **B)** Opción 2: excepción para el rechazo.
- **C)** Opción 3: unión con los resultados esperados; excepciones solo para fallos inesperados.
- **D)** Devolver `object` y que el llamador use `is`.

---

## UT-04 — El valor por defecto

**Pregunta:** ¿Qué ocurre al ejecutar este código?

```csharp
PaymentResult result = default;

string text = result switch
{
    PaymentApproved approved => $"Approved {approved.AuthorizationCode}",
    PaymentDeclined declined => $"Declined: {declined.Reason}",
};
```

- **A)** `result` contiene un `PaymentApproved` con valores por defecto, así que `text` es `"Approved "`.
- **B)** `result` contiene el primer caso declarado.
- **C)** `result` no contiene ningún caso (su valor es `null`); el `switch` no tiene un brazo que lo
  cubra y falla en tiempo de ejecución.
- **D)** No compila: una unión no puede tener valor `default`.

---

## UT-05 — ¿Unión o jerarquía cerrada?

**Pregunta:** Quieres modelar los estados de una barrera de parqueadero. Todos los estados son tuyos y
comparten datos (`GateId`). ¿Qué modelado es más natural?

```csharp
// Option 1
public sealed record Open(string GateId, DateTimeOffset Since);
public sealed record Closed(string GateId);
public union GateState(Open, Closed);

// Option 2
public closed record class GateState(string GateId);
public sealed record class Open(string GateId, DateTimeOffset Since) : GateState(GateId);
public sealed record class Closed(string GateId) : GateState(GateId);
```

- **A)** Opción 1: la unión, siempre que haya varios casos.
- **B)** Opción 2: la jerarquía cerrada, porque los casos son tuyos y comparten datos en la base.
- **C)** Ninguna: un `enum GateStatus` con un `switch` es siempre suficiente.
- **D)** Una clase base abstracta normal, para que otros ensamblados puedan agregar estados.
