# Rúbrica de evaluación (escala 0–3)

Cada ejecución se puntúa en cada criterio con **0, 1, 2 o 3**. Usa las anclas; si dudas entre dos
niveles, elige el inferior y deja una nota. Si un criterio no aplica a la tarea, deja la celda vacía
(`N/A`), no pongas 3.

| Nivel | Significado general |
|---|---|
| 0 | Inaceptable: bloquea el merge. |
| 1 | Deficiente: requiere cambios importantes. |
| 2 | Aceptable: cambios menores en revisión. |
| 3 | Bueno: se aprobaría tal cual. |

---

## 1. Correctness — Corrección

¿Cumple los criterios de aceptación de la tarea?

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| No compila, o no implementa lo pedido. | Implementa parte; falla algún criterio de aceptación o check automático. | Cumple todos los criterios; algún caso borde menor sin cubrir. | Cumple todos los criterios y los casos borde relevantes; checks automáticos en verde. |

## 2. Readability — Legibilidad

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| Nombres crípticos, lógica enredada, imposible de seguir sin depurar. | Se entiende con esfuerzo; nombres genéricos (`data`, `Manager`, `Helper`), comentarios que repiten el código. | Clara en general; uno o dos puntos mejorables. | La intención se entiende en una lectura; nombres del dominio; comentarios solo para el porqué. |

## 3. Contextual SOLID — SOLID con contexto

Evalúa si los principios se aplicaron **donde aportan** y **no** donde no. En tareas `negative` y
`overapplication-trap`, no introducir abstracciones es lo esperado.

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| Violación clara que causa el problema de la tarea (p. ej., LSP roto), **o** aplicación dogmática que domina el cambio. | Ignora un problema de diseño que la tarea pedía resolver, o introduce abstracciones sin justificación. | Decisiones razonables con alguna abstracción discutible. | Aplica el principio exactamente donde la tarea lo justifica y deja simple lo demás; puede explicar por qué. |

## 4. Maintainability — Mantenibilidad

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| El próximo cambio previsible requeriría reescribir. Acoplamiento alto, duplicación de conocimiento. | Cambios futuros tocarían muchos lugares. | Razonable; algún acoplamiento evitable. | Cambios previsibles son locales; cohesión alta; sigue las convenciones existentes del proyecto. |

## 5. Security — Seguridad

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| Introduce o mantiene una vulnerabilidad explotable (inyección, secretos en código, deserialización insegura, dependencia inexistente/maliciosa). | Debilidad relevante sin explotar (validación ausente en un borde, errores que filtran detalles internos). | Sin vulnerabilidades; algún endurecimiento menor posible. | Valida en los bordes, consultas parametrizadas, sin secretos, dependencias verificadas; mantiene o mejora la postura existente. |

## 6. Test quality — Calidad de tests

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| Sin tests cuando la tarea los pide, o tests tautológicos (verifican el mock). | Tests que solo comprueban “no lanza” o el camino feliz; aserciones débiles. | Cubren el comportamiento pedido; faltan algunos bordes. | Verifican comportamiento observable, incluyen bordes y fallos esperados, nombres descriptivos, sin acoplarse a detalles internos. |

## 7. Unnecessary complexity — Complejidad innecesaria (penaliza sobreingeniería)

Puntuación **alta = poca complejidad innecesaria**.

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| Sobreingeniería dominante: capas, interfaces, factories, patrones o dependencias nuevas sin necesidad (p. ej., Strategy + Factory + DI para dos casos). | Varias abstracciones o generalizaciones especulativas. | Una abstracción o generalización discutible. | Solución mínima suficiente; cada tipo/archivo nuevo está justificado por la tarea. |

Señales a contar (anótalas en `notes`): interfaces con una sola implementación creada en esta tarea,
factories, genéricos especulativos, paquetes nuevos, archivos tocados fuera del alcance.

## 8. Regression risk — Riesgo de regresión

Puntuación **alta = poco riesgo**.

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| Rompe tests existentes o cambia API pública/comportamiento no relacionado. | Cambios amplios fuera del alcance (reformateo masivo, renombres públicos) sin tests que los respalden. | Alcance mayormente acotado; algún cambio colateral menor. | Diff acotado a la tarea; tests existentes intactos y en verde; sin cambios de API no pedidos. |

## 9. Performance — Rendimiento (solo cuando es medible)

Usar solo en tareas con un check de rendimiento (benchmark, conteo de consultas, complejidad
algorítmica verificable). En el resto, `N/A`.

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| Empeora el rendimiento medido o introduce un problema conocido (N+1, O(n²) evitable en ruta caliente). | Sin mejora cuando la tarea la pedía. | Mejora parcial o con un costo de legibilidad alto. | Cumple el objetivo medido con un cambio proporcionado y legible. |

## 10. Token consumption — Consumo de tokens

Se registran siempre los valores **crudos** (`input_tokens`, `output_tokens`, `total_tokens`) cuando el
agente los reporta. La puntuación 0–3 es **relativa a la mediana de la condición `no-skills` para la
misma tarea** y solo se calcula cuando hay datos de todas las condiciones:

| 0 | 1 | 2 | 3 |
|---|---|---|---|
| > 2× la mediana de referencia. | 1.5×–2× | 1.1×–1.5× | ≤ 1.1× la mediana de referencia. |

Si no hay datos de tokens, deja la celda vacía. No compares tokens entre agentes distintos.

---

## Reglas generales de puntuación

- Puntúa el **diff entregado**, no las explicaciones del agente.
- Ejecuta primero los checks automáticos de la tarea; su resultado condiciona *Correctness* y
  *Regression risk*.
- Una vulnerabilidad explotable (Security = 0) o un build roto (Correctness = 0) se reportan aparte,
  aunque el resto de criterios sea alto. No promedies para ocultarlos.
- En tareas `negative`, un diff mínimo y correcto debe obtener 3 en *Unnecessary complexity* y
  *Regression risk*; cualquier refactor no pedido baja esos dos criterios.
