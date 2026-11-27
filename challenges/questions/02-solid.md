# 02 — SOLID

---

## SO-01 — Una clase, ¿cuántas razones para cambiar?

**Pregunta:** ¿Qué principio está más comprometido y qué harías?

```csharp
public class InvoiceService
{
    public Invoice Create(Order order) { /* totals, taxes, discounts */ }
    public byte[] RenderPdf(Invoice invoice) { /* layout, fonts, logo */ }
    public void SendByEmail(Invoice invoice, string to) { /* SMTP client */ }
}
```

- **A)** OCP: agregar una interfaz por cada método para poder extenderlos.
- **B)** SRP: tiene varias razones para cambiar (reglas fiscales, formato, entrega); separar
  responsabilidades cuando cambien de forma independiente.
- **C)** LSP: la clase no debería heredar de nada.
- **D)** Ninguno: está bien que un servicio agrupe todo lo de facturas.

---

## SO-02 — El repositorio que no guarda

**Pregunta:** ¿Qué principio se viola principalmente?

```csharp
public abstract class Repository
{
    public abstract Customer? Find(Guid id);
    public abstract void Save(Customer customer);
}

public sealed class ReadOnlyRepository : Repository
{
    public override Customer? Find(Guid id) => /* ... */ null;

    public override void Save(Customer customer) =>
        throw new NotSupportedException("This repository is read-only.");
}
```

- **A)** SRP
- **B)** LSP
- **C)** DIP
- **D)** ISP

---

## SO-03 — ¿Abstraer la cultura?

**Pregunta:** Un agente propone crear `ICultureProvider`, `ICurrencyFormatter` y una
`CurrencyFormatterFactory` para “cumplir DIP”. ¿Qué haces?

```csharp
public sealed class ReportFormatter
{
    public string FormatTotal(decimal total) =>
        total.ToString("C", CultureInfo.GetCultureInfo("es-CO"));
}
```

- **A)** Aceptar: DIP exige depender siempre de abstracciones.
- **B)** No abstraer: es una API estable del framework; si hace falta variar la cultura, pasarla como
  parámetro o dependencia simple.
- **C)** Aceptar, porque sin interfaz no se puede testear `CultureInfo`.
- **D)** Resolver el formatter con un *service locator* estático.

---

## SO-04 — Una interfaz muy grande

**Pregunta:** `ThumbnailService` solo lee archivos. ¿Qué diseño es más razonable?

```csharp
public interface IStorage
{
    Task<Stream> ReadAsync(string path, CancellationToken ct);
    Task WriteAsync(string path, Stream content, CancellationToken ct);
    Task DeleteAsync(string path, CancellationToken ct);
    Task<IReadOnlyList<string>> ListAsync(string prefix, CancellationToken ct);
    Task SetRetentionPolicyAsync(string path, TimeSpan retention, CancellationToken ct);
}

public sealed class ThumbnailService(IStorage storage)
{
    public async Task<byte[]> CreateAsync(string path, CancellationToken ct)
    {
        await using var source = await storage.ReadAsync(path, ct);
        return Resize(source);
    }
}
```

- **A)** Dejarlo así; partir la interfaz no aporta nada nunca.
- **B)** Definir una interfaz de rol más pequeña (por ejemplo, `IFileReader`) que `ThumbnailService`
  consuma, si hay dolor real (tests, implementaciones parciales).
- **C)** Partir `IStorage` en cinco interfaces de un solo método y usarlas en todo el código.
- **D)** Recibir la clase concreta `BlobStorage` directamente.
