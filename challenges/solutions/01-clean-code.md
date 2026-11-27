# 01 — Clean Code · Soluciones

> No proyectar este archivo durante la votación.

---

## CC-01 — El primer paso

**Respuesta recomendada:** **B**

**Explicación:** El problema dominante es que el código no comunica su intención: `Calc`, `l`, `t`, `r`
y el número mágico `3` obligan al lector a reconstruir la regla de negocio. Renombrar
(`CalculateRecentCompletedRevenue(IReadOnlyList<Order> orders, int lookbackDays)`) y reemplazar `3` por
`OrderStatus.Completed` es un cambio de bajo riesgo (refactor automático del IDE), alto impacto y no
cambia el comportamiento. Después, con nombres claros, se ven otros problemas: dependencia oculta de
`DateTime.UtcNow` (difícil de testear) o si `List<T>` debería ser `IReadOnlyList<T>`.

```csharp
public decimal CalculateRecentCompletedRevenue(IReadOnlyList<Order> orders, int lookbackDays, DateTime nowUtc)
{
    decimal revenue = 0;
    foreach (var order in orders)
    {
        bool isRecent = (nowUtc - order.CreatedAt).TotalDays <= lookbackDays;
        if (order.Status == OrderStatus.Completed && isRecent)
            revenue += order.Total;
    }
    return revenue;
}
```

**Principio relacionado:** Nombres con significado, eliminar números mágicos, refactor en pasos pequeños.

**Trade-offs:** Renombrar un método público rompe a los consumidores; si es API pública, hazlo con
`[Obsolete]` y un periodo de transición.

**Contextos donde otra respuesta puede ser válida:**
- **C** puede ser un buen *segundo* paso: con nombres claros, `orders.Where(...).Sum(o => o.Total)` es
  muy legible. Como primer paso, LINQ con nombres crípticos sigue siendo críptico.
- **A** solo tendría sentido si ya existen varias implementaciones o una necesidad real de sustituirlo.
- **D** comentar sin renombrar documenta el problema en vez de resolverlo.

---

## CC-02 — ¿Qué comentario sobrevive?

**Respuesta recomendada:** **C**

**Explicación:** El primer comentario repite lo que el código ya dice (ruido que además se desactualiza).
El segundo explica el **porqué**: un hecho externo (el proveedor devuelve 503 en una ventana nocturna) y
una referencia al incidente. Ese contexto no se puede expresar con nombres.

**Principio relacionado:** Los comentarios explican *por qué*, no *qué*.

**Trade-offs:** Los comentarios del porqué también envejecen; la referencia al incidente ayuda a
verificar si la razón sigue vigente.

**Contextos donde otra respuesta puede ser válida:**
- **D** es una sobresimplificación frecuente. El código expresa el *qué* y el *cómo*; el *porqué*
  (decisiones, restricciones externas, workarounds) a menudo necesita prosa.
- En material didáctico para principiantes, un comentario del *qué* puede ser aceptable.

---

## CC-03 — ¿Duplicación o coincidencia?

**Respuesta recomendada:** **B**

**Explicación:** DRY trata de no duplicar **conocimiento**, no de eliminar texto parecido. Si el límite
de 100 caracteres del nombre de cliente y el del producto son decisiones independientes (por ejemplo, el
catálogo podría pasar a 200 por SEO), unificarlos crea acoplamiento accidental: cambiar uno rompe el
otro. Si en cambio ambos vienen de **la misma regla** (por ejemplo, el tamaño de una misma columna
compartida), entonces sí hay conocimiento duplicado y conviene unificar.

**Principio relacionado:** DRY aplicado al conocimiento; “duplicación accidental” vs. “duplicación real”.

**Trade-offs:** Mantenerlos separados implica que una regla común real tendría que cambiarse en dos
lugares. La pregunta clave: *¿cambiarían por la misma razón?*

**Contextos donde otra respuesta puede ser válida:**
- **A** si el equipo de producto confirma que es una sola regla (“todos los nombres visibles miden como
  máximo 100”). Entonces `NameRules.MaxLength` compartido es correcto.
- **C** solo en un sistema con muchas reglas de validación configurables en runtime.
- **D** si el límite realmente varía por entorno o cliente; no es el caso habitual.

---

## CC-04 — La regla del Boy Scout

**Respuesta recomendada:** **B**

**Explicación:** La regla del Boy Scout (“deja el campamento mejor”) tiene **alcance**: mejoras pequeñas
en el código que tocas. Reformatear 43 archivos, cambiar una API pública y migrar un serializador son
cambios con riesgo propio, difíciles de revisar mezclados con un fix y potencialmente incompatibles
(`System.Text.Json` y Newtonsoft tienen diferencias de comportamiento por defecto). Los agentes de IA
tienden a “aprovechar” y ampliar el alcance; el revisor debe acotarlo.

**Principio relacionado:** Boy Scout Rule con alcance acotado; PRs pequeños y revisables; minimizar el
riesgo de regresión.

**Trade-offs:** Separar en varios PRs cuesta algo más de coordinación, pero cada uno se revisa, se prueba
y se revierte de forma independiente.

**Contextos donde otra respuesta puede ser válida:**
- **C** es demasiado estricta: renombrar una variable confusa dentro del método que estás corrigiendo es
  justamente el Boy Scout bien aplicado.
- **A** podría ser aceptable en un repositorio personal o prototipo sin consumidores externos, aunque
  sigue dificultando un `git revert` limpio.
