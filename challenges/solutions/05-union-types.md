# 05 — Union types y jerarquías cerradas · Soluciones

> No proyectar este archivo durante la votación.
>
> Referencias: [What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15) y
> `skills/technologies/modern-dotnet/references/csharp15-unions.md` en este repositorio.

---

## UT-01 — Llega un caso nuevo

**Respuesta recomendada:** **B**

**Explicación:** El principal beneficio de las uniones de C# 15 es que el `switch` sobre los tipos de caso
es **exhaustivo**: al agregar `PaymentPending`, cada `switch` que no lo maneja produce un warning de
exhaustividad. Si el proyecto compila con `TreatWarningsAsErrors` (o `-warnaserror` en CI), el build
falla y el error aparece en el PR, no en producción. Así el compilador se vuelve un *quality gate*.

**Principio relacionado:** Hacer que los estados inválidos sean irrepresentables; *fail fast* en tiempo de
compilación; OCP “a la funcional” (agregar casos obliga a revisar a los consumidores).

**Trade-offs:** Agregar un caso a una unión pública es un cambio que afecta a todos los consumidores (eso
es justo lo que se busca, pero hay que versionarlo con cuidado en librerías).

**Contextos donde otra respuesta puede ser válida:** Si el equipo **no** trata los warnings como errores,
el código compila y el problema aparece en runtime para `PaymentPending`. Por eso B incluye la condición.

---

## UT-02 — El descarte cómodo

**Respuesta recomendada:** **B**

**Explicación:** El brazo `_` hace que el `switch` sea exhaustivo “por definición”, así que el compilador
ya no puede avisarte cuando aparece un caso nuevo. Un `PaymentPending` cobraría `0m` sin que nadie lo note.
Listar explícitamente los casos (`PaymentDeclined => 0m`) conserva la red de seguridad.

**Principio relacionado:** Explicitud sobre concisión; no desactivar las verificaciones del compilador.

**Trade-offs:** Listar todos los casos es más verboso cuando hay muchos con el mismo resultado.

**Contextos donde otra respuesta puede ser válida:** **A** puede ser aceptable cuando el `_` expresa
intencionalmente “cualquier otro caso, ahora y en el futuro, da 0”, y esa es la regla de negocio. Déjalo
escrito en un comentario del porqué.

---

## UT-03 — ¿Excepción, bool o unión?

**Respuesta recomendada:** **C**

**Explicación:** Si el rechazo es un resultado **esperado** del negocio, debe ser parte del tipo de
retorno: el llamador no puede ignorarlo y el compilador verifica que maneje todos los casos. Las
excepciones quedan para lo inesperado (red caída, bug). `bool` + `out string` pierde información
estructurada (motivo, código) y no escala a más de dos resultados.

**Principio relacionado:** Contratos explícitos; excepciones para lo excepcional; manejo de errores como
parte del diseño.

**Trade-offs:** Las uniones requieren C# 15 / `net11.0`. En versiones anteriores, un `Result<T>` pequeño o
un `abstract record` con constructor privado cumplen un rol similar (sin verificación de exhaustividad).

**Contextos donde otra respuesta puede ser válida:**
- **B** si en tu dominio el rechazo realmente es excepcional o si un middleware ya traduce esa excepción
  a una respuesta HTTP consistente y nadie necesita ramificar por el resultado.
- **A** para un “encontrado / no encontrado” trivial (patrón `TryX` del framework); ahí sigue siendo lo
  más claro.

---

## UT-04 — El valor por defecto

**Respuesta recomendada:** **C**

**Explicación:** El valor `default` de una unión no contiene ningún caso: contiene `null`. Con tipos de
caso no anulables, el compilador **no** avisa de que falta un brazo para `null`, y un valor por defecto que
llega a ese `switch` falla en tiempo de ejecución. Puede ocurrir con campos sin inicializar, arreglos,
`default` explícito o deserialización. Agrega un brazo `null` cuando un valor por defecto pueda llegar
hasta ahí:

```csharp
string text = result switch
{
    PaymentApproved approved => $"Approved {approved.AuthorizationCode}",
    PaymentDeclined declined => $"Declined: {declined.Reason}",
    null => "No result",
};
```

**Principio relacionado:** Validar en los bordes; conocer los valores por defecto de los tipos que usas.

**Trade-offs:** Un brazo `null` en todos los `switch` agrega ruido; es preferible garantizar en el borde
(construcción, deserialización) que nunca circule una unión vacía, y usar el brazo `null` donde eso no se
pueda garantizar.

**Contextos donde otra respuesta puede ser válida:** Ninguna de las otras describe el comportamiento real.
La discusión útil es *dónde* poner la defensa (borde vs. cada `switch`).

---

## UT-05 — ¿Unión o jerarquía cerrada?

**Respuesta recomendada:** **B**

**Explicación:** `closed` restringe los descendientes directos al **mismo ensamblado**, así que el
compilador conoce todos los casos y verifica la exhaustividad del `switch`. Es la opción natural cuando
los casos son tuyos y comparten datos o comportamiento en la base (`GateId`). Una unión brilla cuando los
casos son tipos **no relacionados** o que vienen de otro lugar (DTOs existentes, otras librerías) y no
quieres o no puedes darles una base común.

**Principio relacionado:** Elegir la herramienta del lenguaje según la relación entre los tipos; modelado
del dominio con tipos.

**Trade-offs:** Una jerarquía cerrada no se puede extender desde otros ensamblados (es su objetivo). La
unión duplica `GateId` en cada caso.

**Contextos donde otra respuesta puede ser válida:**
- **A** si `Open` y `Closed` ya existen como tipos independientes (por ejemplo, contratos de mensajes de
  otro servicio).
- **C** si los estados no tienen datos propios: un `enum` es más simple (aunque un `switch` sobre `enum` no
  es exhaustivo de la misma forma, porque un `enum` puede tener cualquier valor numérico).
- **D** si de verdad quieres un punto de extensión para plugins; entonces el `switch` exhaustivo no es
  posible por diseño.
