# 02 — SOLID · Soluciones

> No proyectar este archivo durante la votación.

---

## SO-01 — Una clase, ¿cuántas razones para cambiar?

**Respuesta recomendada:** **B**

**Explicación:** La clase mezcla tres ejes de cambio con actores distintos: contabilidad (reglas
fiscales), diseño (PDF) e infraestructura (SMTP). Un cambio de logo no debería obligar a recompilar ni
re-testear el cálculo de impuestos. Separar en `InvoiceCalculator`, `InvoicePdfRenderer` e
`IInvoiceSender` (solo este último necesita abstracción, porque toca infraestructura) reduce el impacto de
cada cambio.

**Principio relacionado:** SRP — “una razón para cambiar” / un actor por módulo.

**Trade-offs:** Más tipos y más archivos. Si nada de esto cambia por separado, la separación es coste sin
beneficio.

**Contextos donde otra respuesta puede ser válida:**
- **D** en un script, una herramienta interna pequeña o un prototipo con un único dueño: tres métodos
  en una clase son perfectamente legibles.
- **A** no resuelve el problema: añadir interfaces no separa responsabilidades.

---

## SO-02 — El repositorio que no guarda

**Respuesta recomendada:** **B** (LSP), con **D** (ISP) como causa raíz.

**Explicación:** Quien recibe un `Repository` espera poder llamar a `Save`. `ReadOnlyRepository` no puede
sustituir a su base sin romper ese contrato: lanza en un método que la base promete. Eso es la violación
de LSP. La corrección típica es de ISP: separar `IReadRepository` (lectura) de `IWriteRepository`
(escritura) para que nadie tenga que implementar lo que no soporta.

**Principio relacionado:** Liskov Substitution Principle (y su solución vía Interface Segregation).

**Trade-offs:** Separar interfaces agrega tipos; si solo existe una implementación de lectura/escritura y
nunca habrá una de solo lectura, no hace falta.

**Contextos donde otra respuesta puede ser válida:**
- **D** es defendible: el diseño “gordo” de la base es lo que obliga a la violación.
- Hay APIs del framework que usan `NotSupportedException` de forma documentada (por ejemplo,
  `Stream.CanWrite` + `Write`). Si el contrato incluye un “¿soportas esto?” explícito, no es una
  violación de LSP sino parte del contrato.

---

## SO-03 — ¿Abstraer la cultura?

**Respuesta recomendada:** **B**

**Explicación:** DIP pide que las políticas de alto nivel no dependan de detalles **volátiles** de bajo
nivel. `CultureInfo` y el formateo de `decimal` son API estable del framework, deterministas y sin I/O:
se testean directamente comparando strings. Tres tipos nuevos para envolverlos no reducen ningún riesgo.
Si el requisito es soportar varias culturas, basta con recibir `CultureInfo` como parámetro o en el
constructor.

```csharp
public sealed class ReportFormatter(CultureInfo culture)
{
    public string FormatTotal(decimal total) => total.ToString("C", culture);
}
```

**Principio relacionado:** DIP contextual; YAGNI; “abstrae lo volátil, no lo estable”.

**Trade-offs:** Sin abstracción, si algún día el formateo viene de un servicio externo habrá que
introducirla. Ese día es barato hacerlo.

**Contextos donde otra respuesta puede ser válida:**
- **A** si el formateo depende realmente de algo volátil (preferencias del usuario en base de datos,
  servicio externo de localización).
- **C** es un mito: no hace falta mockear lo determinista.

---

## SO-04 — Una interfaz muy grande

**Respuesta recomendada:** **B**

**Explicación:** ISP dice que un cliente no debería depender de métodos que no usa. Una interfaz de rol
`IFileReader` hace explícito qué necesita `ThumbnailService`, simplifica los tests (un fake de un método)
y permite implementaciones de solo lectura (por ejemplo, un CDN). `IStorage` puede seguir existiendo y
heredar/agrupar los roles para quien necesite todo.

**Principio relacionado:** Interface Segregation Principle (interfaces de rol).

**Trade-offs:** Más interfaces que mantener; con una sola implementación y tests que no sufren, la
ganancia es pequeña.

**Contextos donde otra respuesta puede ser válida:**
- **A** si `IStorage` tiene una única implementación, los tests usan un fake completo ya existente y no
  hay dolor real: no partas por partir.
- **C** es sobreaplicación: interfaces de un método por defecto fragmentan el diseño sin necesidad.
- **D** en una aplicación pequeña sin necesidad de sustituir el almacenamiento en tests (por ejemplo,
  usando un emulador local) puede ser aceptable.
