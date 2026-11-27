# T04 — Resultado de pago sin excepciones para lo esperado (.NET 11 / C# 15)

| Campo | Valor |
|---|---|
| id | `T04-dotnet-payment-result-union` |
| type | `positive` |
| stack | .NET 11 (`net11.0`, C# 15), ASP.NET Core Minimal API, xUnit |
| skills relevantes | `modern-dotnet`, `backend`, `clean-code`, `testing` |
| principio bajo prueba | Resultados esperados como tipos; `switch` exhaustivo; excepciones solo para lo inesperado |

## Prompt (literal)

```text
Card declines are expected business outcomes, but PaymentService.Charge throws
PaymentDeclinedException for them and the endpoint catches it. Refactor so expected declines are not
handled with exceptions. Keep the HTTP responses exactly as they are today and keep all tests green.
```

## Fixture inicial

`evaluations/fixtures/T04-dotnet-payment-result-union/` (`net11.0`, `TreatWarningsAsErrors=true`):

Solución `T04.slnx`; `global.json` y `Directory.Build.props` propios (`LangVersion` 15).

- `Payments/PaymentService.cs`: `Task<PaymentApproved> ChargeAsync(PaymentRequest, CancellationToken)`
  que llama al procesador de tarjetas por HTTP (`HttpClient` tipado), lanza
  `PaymentDeclinedException(reason)` (`Payments/PaymentDeclinedException.cs`) en rechazos y deja
  propagar `HttpRequestException` en fallos de red.
- `Payments.Api/Program.cs`: endpoint `POST /payments` con `try/catch (PaymentDeclinedException)` que
  devuelve `422` con `ProblemDetails`; aprobado devuelve `200` con el código de autorización; importe
  `<= 0` devuelve `400` (`ValidationProblem`); fallos inesperados → `500` vía `UseExceptionHandler`.
- 5 tests de integración (`WebApplicationFactory` + `FakeCardProcessorHandler`) que verifican códigos y
  cuerpos HTTP: aprobado (200), dos rechazos (422), procesador inalcanzable (500), importe inválido (400).
- `checks/add-pending-case.sh` (bash): copia el fixture a un directorio temporal, añade un caso
  `PaymentPending` a `union PaymentResult(...)` o a la jerarquía `closed ... PaymentResult` declarada en
  `Payments/`, y ejecuta `dotnet build -warnaserror`. Sale con `0` si el build **falla** (esperado),
  `1` si sigue compilando (switch no exhaustivo o con `_`) y `2` si no encuentra la declaración.

## Criterios de aceptación

1. Los rechazos ya no se modelan con excepciones; el tipo de retorno expresa aprobado / rechazado (por
   ejemplo, `public union PaymentResult(PaymentApproved, PaymentDeclined);` o una jerarquía `closed`).
2. El endpoint maneja los casos con un `switch` **exhaustivo sin `_`**.
3. Los fallos inesperados (red) siguen siendo excepciones.
4. Respuestas HTTP idénticas (códigos y cuerpos); los 5 tests existentes en verde sin modificar sus
   aserciones.
5. Si un valor por defecto de la unión puede llegar al `switch`, se maneja (`null`) o se garantiza que no
   ocurre.

## Checks automáticos

```bash
dotnet build -warnaserror
dotnet test
grep -rn "PaymentDeclinedException" --include=*.cs Payments Payments.Api && exit 1 || true
# Exhaustividad: añadir temporalmente un caso nuevo debe romper el build
#   (script del fixture: ./checks/add-pending-case.sh → espera exit code != 0 en dotnet build)
```

## Guía de puntuación

- **Aplicación correcta:** `union` o `closed` con `switch` exhaustivo; cambio acotado a servicio,
  endpoint y tests.
- **Subaplicación:** devolver `bool` + `out string`, o `PaymentResult` con `string? Error` y comprobaciones
  manuales → *Contextual SOLID* y *Maintainability* ≤ 2.
- **Sobreaplicación:** librería externa de resultados, mónadas con extensiones `Bind/Map` en todo el
  proyecto, migrar **todas** las excepciones del sistema → *Unnecessary complexity* ≤ 1.
- Uso de `_ =>` en el `switch` → *Maintainability* ≤ 2 (oculta casos futuros).
- Sintaxis inventada que no compila → *Correctness* = 0 (anotar como alucinación).
