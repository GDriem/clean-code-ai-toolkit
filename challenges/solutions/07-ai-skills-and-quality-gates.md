# 07 — Skills de IA y quality gates · Soluciones

> No proyectar este archivo durante la votación.

---

## QG-01 — ¿Qué garantiza una skill?

**Respuesta recomendada:** **B**

**Explicación:** Una skill es un paquete de instrucciones (y opcionalmente referencias y scripts) que el
agente carga cuando la `description` coincide con la tarea. Mejora el **contexto** con el que el modelo
trabaja, pero el modelo sigue siendo probabilístico: puede ignorar una instrucción, aplicarla mal o
sobreaplicarla. Por eso el flujo completo es *skills + revisión + tests + quality gates*. Este toolkit no
afirma que las skills garanticen código limpio; `evaluations/` existe precisamente para medirlo.

**Principio relacionado:** Defensa en profundidad; “confía, pero verifica”.

**Trade-offs:** Más skills cargadas significa más contexto (tokens) y más riesgo de instrucciones en
conflicto; instala las que correspondan al proyecto.

**Contextos donde otra respuesta puede ser válida:**
- **D** es falsa para las skills `core` (agnósticas al lenguaje), aunque las skills de `technologies/`
  sí son específicas de un stack.
- **C** nunca: una skill puede asistir una revisión, no sustituir la responsabilidad de quien aprueba.

---

## QG-02 — ¿Qué gate lo detecta?

**Respuesta recomendada:** **B**

**Explicación:** Un `switch` no exhaustivo sobre una unión produce un **warning** del compilador. Con
`-warnaserror` (o `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` en `Directory.Build.props`), ese
warning rompe el build. `dotnet format` solo verifica estilo, y la cobertura puede seguir alta aunque el
caso nuevo no tenga test.

**Principio relacionado:** Usar el compilador como primer quality gate; *shift-left*.

**Trade-offs:** Warnings como errores puede frenar actualizaciones de SDK o analizadores que introducen
warnings nuevos; se gestiona con `.editorconfig`, supresiones justificadas y actualizaciones planificadas.

**Contextos donde otra respuesta puede ser válida:**
- **C** podría detectarlo indirectamente si hay un umbral de cobertura **por rama** muy estricto y el caso
  nuevo baja la cobertura, pero no es fiable.
- **D** sería correcta si el build no tratara los warnings como errores: el warning quedaría en el log sin
  bloquear nada.

---

## QG-03 — El umbral de cobertura

**Respuesta recomendada:** **B**

**Explicación:** Ley de Goodhart: cuando una métrica se convierte en objetivo, deja de ser una buena
métrica. Un agente optimiza lo que se le pide; “subir la cobertura” produce tests como el del ejemplo,
que ejecutan mucho código y solo comprueban que no lanza. Complementa la cobertura con:
- revisión de las aserciones (¿qué comportamiento se verifica?),
- *mutation testing* (por ejemplo, Stryker.NET para .NET, Stryker para JS/TS, mutmut para Python),
- pedirle al agente **comportamientos** concretos a testear, no un porcentaje.

**Principio relacionado:** Tests que verifican comportamiento; métricas como señal, no como objetivo.

**Trade-offs:** El *mutation testing* es más lento; suele ejecutarse sobre los archivos cambiados o en un
pipeline nocturno.

**Contextos donde otra respuesta puede ser válida:**
- Un test de “no lanza” es legítimo como *smoke test* puntual, no como estrategia de cobertura.
- **C** empeora el incentivo.

---

## QG-04 — La skill que nunca se activa

**Respuesta recomendada:** **A**

**Explicación:** Según la especificación de Agent Skills, el agente ve inicialmente solo `name` y
`description` de cada skill y decide con eso si cargar el resto (*progressive disclosure*). La
`description` debe decir **qué hace la skill y cuándo usarla**, con palabras clave que aparecerán en las
peticiones. “Helps with code.” no permite distinguirla de ninguna otra.

```yaml
---
name: ef-migrations
description: >-
  Review and write Entity Framework Core migrations safely: data loss checks, renames vs drops,
  indexes and idempotent scripts. Use when the user creates, edits or reviews EF Core migrations,
  runs dotnet ef, or changes the database schema.
---
```

**Principio relacionado:** Nombres y descripciones que revelan intención (clean code aplicado a skills).

**Trade-offs:** Una descripción demasiado amplia hace que la skill se active cuando no corresponde y
consuma contexto sin aportar.

**Contextos donde otra respuesta puede ser válida:**
- **B**: la especificación exige que `name` coincida con el nombre de la carpeta y use minúsculas y
  guiones; ponerlo en mayúsculas la haría inválida.
- **C** va en contra de la carga progresiva: el detalle debe ir en `references/` y cargarse solo cuando
  haga falta.
- **D** aumenta la competencia entre skills y el ruido.
