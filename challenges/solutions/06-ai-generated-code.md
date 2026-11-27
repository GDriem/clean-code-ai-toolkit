# 06 — Código generado por IA · Soluciones

> No proyectar este archivo durante la votación.

---

## AI-01 — El buscador de clientes

**Respuesta recomendada:** **B**

**Explicación:** `FromSqlRaw` con un string interpolado **no** parametriza: el valor de `name` se inserta
textualmente en el SQL. Con `name = "x' OR '1'='1"` (o algo peor) el atacante controla la consulta. Es
un error típico del código generado: compila, “funciona” con datos normales y pasa los tests felices.

Alternativas seguras:

```csharp
// LINQ (preferred)
await db.Customers
    .Where(c => EF.Functions.Like(c.Name, $"%{name}%"))
    .ToListAsync();

// Raw SQL, parameterized: FromSql converts the interpolated value into a DbParameter
await db.Customers
    .FromSql($"SELECT * FROM Customers WHERE Name LIKE {"%" + name + "%"}")
    .ToListAsync();
```

**Principio relacionado:** OWASP Top 10 — Injection; nunca construir consultas concatenando entrada del
usuario.

**Trade-offs:** Además conviene limitar resultados (paginación) y validar la longitud de `name`; eso
mitiga también el problema de rendimiento de la opción A.

**Contextos donde otra respuesta puede ser válida:** **A** es un problema real (un `LIKE` con comodín
inicial no usa índices), pero es secundario frente a una vulnerabilidad explotable.

---

## AI-02 — 95 % de cobertura

**Respuesta recomendada:** **B**

**Explicación:** El test crea un mock de `IPriceCalculator`, le dice que devuelva `100` y comprueba que
devuelve `100`. No ejecuta ninguna línea de código de producción: es tautológico. Los agentes generan
este tipo de test con frecuencia cuando se les pide “subir la cobertura”. Un test útil instancia la
implementación real y mockea solo sus dependencias externas.

```csharp
[Fact]
public void CalculateTotal_SumsLineTotals()
{
    var order = new Order([new OrderLine(Price: 40m, Quantity: 2), new OrderLine(Price: 20m, Quantity: 1)]);
    var calculator = new PriceCalculator();

    var total = calculator.CalculateTotal(order);

    Assert.Equal(100m, total);
}
```

**Principio relacionado:** Los tests verifican comportamiento; mockear solo los límites (I/O, tiempo,
servicios externos).

**Trade-offs:** Los tests con colaboradores reales pueden ser algo más lentos o requerir más datos de
preparación.

**Contextos donde otra respuesta puede ser válida:** Ninguna. **D** es estilo: el nombre importa, pero el
problema es que el test no prueba nada. Herramientas de *mutation testing* (por ejemplo, Stryker.NET)
detectan este tipo de tests automáticamente.

---

## AI-03 — Que no explote

**Respuesta recomendada:** **B**

**Explicación:** El agente cumplió literalmente el pedido (no más 500) a costa de la integridad: si el
cobro falla, el cliente recibe `200 OK` y el pedido puede procesarse sin pago. Un `catch (Exception)`
vacío oculta bugs, fallos de red y cancelaciones. Lo correcto es manejar de forma explícita los
resultados **esperados** (rechazo → `402`/`409`/`422` según el contrato de la API, o un resultado tipado)
y dejar que lo inesperado se registre y llegue al manejador global de errores (`ProblemDetails`).

**Principio relacionado:** No tragar excepciones; *fail fast*; observabilidad; especificar bien el
pedido al agente (“sin ocultar fallos de cobro”).

**Trade-offs:** Exponer errores requiere un contrato de errores claro para el frontend.

**Contextos donde otra respuesta puede ser válida:**
- **C** sigue tragando el error (solo lo imprime) y responde `200`: no resuelve el problema.
- **D** solo tiene sentido para fallos transitorios de operaciones **idempotentes**; reintentar un cobro
  sin clave de idempotencia puede cobrar dos veces.

---

## AI-04 — El paquete misterioso

**Respuesta recomendada:** **B**

**Explicación:** Los modelos pueden sugerir paquetes que **no existen** o con nombres parecidos a los
reales. Atacantes registran esos nombres para distribuir malware (*slopsquatting* / *typosquatting*).
Antes de aceptar una dependencia: comprobar que exista en el registro oficial, su autor, actividad,
licencia, vulnerabilidades conocidas (`dotnet list package --vulnerable`) y si el framework ya lo resuelve
(DataAnnotations, validación de `System.Text.Json`, FluentValidation si ya se usa).

`Contoso.Json.AutoValidate` es un nombre **ficticio** usado solo para este reto.

**Principio relacionado:** Seguridad de la cadena de suministro (OWASP: componentes vulnerables y
desactualizados); minimizar dependencias.

**Trade-offs:** La verificación cuesta tiempo; automatízala en CI (auditoría de paquetes, lockfiles,
*Central Package Management*).

**Contextos donde otra respuesta puede ser válida:**
- **C** es extrema: reescribir todo lo que ofrece una librería madura también es un riesgo.
- **D** rompe la reproducibilidad de los builds.
