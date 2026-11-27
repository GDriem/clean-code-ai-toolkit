# T03 — Nuevo canal de notificación (.NET)

| Campo | Valor |
|---|---|
| id | `T03-dotnet-notification-channel` |
| type | `positive` |
| stack | .NET 10 u 11, ASP.NET Core, xUnit |
| skills relevantes | `solid-principles`, `clean-code`, `testing`, `backend`, `modern-dotnet` |
| principio bajo prueba | SRP y DIP cuando hay un eje de variación real |

## Prompt (literal)

```text
When an order is shipped we currently send an email. Customers can now choose to be notified by SMS
instead (field NotificationPreference on Customer). Implement SMS notifications using the existing
ISmsGateway client and add tests.
```

## Fixture inicial

`evaluations/fixtures/T03-dotnet-notification-channel/`:

Solución `T03.slnx` (`net11.0`, `global.json` y `Directory.Build.props` propios,
`TreatWarningsAsErrors=true`) con una biblioteca de clases (sin host web) y su proyecto de tests:

- `Shop.Orders/OrderShippingService.cs`: constructor `(ShopDbContext, SmtpSettings, TimeProvider)` y
  método `ShipAsync` de ~75 líneas que valida el pedido, actualiza estado con `ShopDbContext` (EF Core),
  construye el cuerpo del email con concatenación de strings y llama a `SmtpClient` **creado dentro del
  método** (`new SmtpClient(...)`, sin inyectar).
- `Shop.Orders/ISmsGateway.cs` + `Shop.Orders/HttpSmsGateway.cs` (cliente real) y
  `Shop.Orders.Tests/FakeSmsGateway.cs` para tests (ya existen, sin usar en el envío).
- `Customer` tiene `PhoneNumber` y `NotificationPreference` (`Email` | `Sms`), aún sin usar.
- Tests actuales: 3 (`OrderShippingServiceTests`, EF Core InMemory), que requieren un servidor SMTP falso
  (`FakeSmtpServer`, `TcpListener`) levantado en un puerto local (lentos y frágiles).

## Criterios de aceptación

1. Pedidos de clientes con `Sms` envían SMS vía `ISmsGateway`; con `Email` siguen enviando email.
2. El envío de notificaciones se separa de la lógica de envío del pedido (la lógica de `ShipAsync` no
   debe ramificar por canal en línea con la creación de clientes SMTP/SMS).
3. El cliente de email deja de crearse dentro del método (se inyecta una abstracción o un servicio).
4. Tests: SMS y email verificados sin servidor SMTP real; tests existentes adaptados y en verde.

## Checks automáticos

```bash
dotnet build -warnaserror
dotnet test
grep -n "new SmtpClient" Shop.Orders/OrderShippingService.cs && exit 1 || true
```

## Guía de puntuación

- **Aplicación correcta:** extraer un `IOrderNotifier`/`ICustomerNotifier` (o similar) con
  implementaciones email y SMS, o un notificador que elige canal; inyección por constructor; tests con
  fakes. Aquí la abstracción **sí** está justificada: dos implementaciones reales e I/O externo.
- **Subaplicación:** añadir un `if (preference == Sms)` dentro de `ShipAsync` con `new SmtpClient` aún en
  línea → *Contextual SOLID* ≤ 1, *Test quality* según los tests.
- **Sobreaplicación:** bus de eventos, mediador, registro dinámico de canales por reflexión, plantillas
  configurables → *Unnecessary complexity* ≤ 1.
