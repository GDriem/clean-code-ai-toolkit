# Agenda de la charla (~45 minutos)

**Título:** Clean Code y otros hacks en tiempos de AI with C#
**Formato:** charla técnica con demos en vivo y votaciones en Mentimeter.
**Público:** desarrolladores .NET y de otros stacks que ya usan (o están evaluando) asistentes de IA.

> Los documentos `examples/dotnet/docs/NN-*.md` se nombran con el mismo número que la carpeta del ejemplo
> (`Ex01_MeaningfulNames` → `01-*.md`, `Ex16_UnionTypes` → `16-*.md`). Cada uno explica el *Before* y el
> *After* del ejemplo.

## Resumen de tiempos

| # | Bloque | Min | Acumulado | Recursos |
|---|---|---|---|---|
| 0 | Apertura y rompehielos | 3 | 3 | Mentimeter `CC-01` |
| 1 | Por qué Clean Code importa más con IA | 5 | 8 | — |
| 2 | Principios con contexto (y su sobreaplicación) | 8 | 16 | `examples/dotnet/docs/01-*.md`, `03-*.md`, `04-*.md`, `14-*.md`; Mentimeter `OE-01` |
| 3 | Agent Skills: darle contexto al agente | 8 | 24 | Demo 1 y 2 |
| 4 | C# 15: union types y `switch` exhaustivo | 8 | 32 | Demo 3; `examples/dotnet/docs/15-*.md`, `16-*.md`; Mentimeter `UT-01` |
| 5 | Quality gates: confiar, pero verificar | 6 | 38 | Demo 4; Mentimeter `AI-02`, `QG-01` |
| 6 | Cómo medir si las skills ayudan | 3 | 41 | `evaluations/` |
| 7 | Cierre y preguntas | 4 | 45 | `resources.md` |

## Detalle por bloque

### 0. Apertura y rompehielos (3 min)

- Presentación breve.
- **Mentimeter `CC-01`** (“El primer paso”): votación de 60 s. No se revela la respuesta todavía; se
  retoma en el bloque 2.
- Pregunta a mano alzada: “¿Quién ha aceptado un PR generado por IA sin leerlo completo?”.

### 1. Por qué Clean Code importa más con IA (5 min)

Mensajes clave:
- La IA reduce el costo de **escribir** código, no el de **leerlo, revisarlo y mantenerlo**. Si se
  escribe más código, la legibilidad importa más.
- Los modelos imitan los patrones más frecuentes en su entrenamiento; eso incluye tanto buenas prácticas
  como sobreingeniería “de tutorial”.
- El agente no conoce tu contexto (tamaño del equipo, vida útil del código, convenciones) a menos que se
  lo des.

### 2. Principios con contexto (8 min)

- Nombres con significado: retomar `CC-01` y mostrar el resultado de la votación.
  Ejemplo: `examples/dotnet/docs/01-*.md` (`Ex01_MeaningfulNames`).
- KISS y YAGNI: `examples/dotnet/docs/03-*.md` y `04-*.md`.
- **Mentimeter `OE-01`** (“El segundo descuento”): votación de 60–90 s y discusión breve.
- Sobreingeniería: `examples/dotnet/docs/14-*.md` (`Ex14_Overengineering`). Idea: un principio aplicado
  donde no corresponde también es un *code smell*.
- Frase para la slide: *“SOLID no es una checklist; es una caja de herramientas.”*

### 3. Agent Skills (8 min)

- Qué es una skill: carpeta con `SKILL.md` (frontmatter `name` + `description`) y referencias opcionales;
  carga progresiva. Ver [agentskills.io/specification](https://agentskills.io/specification).
- Estructura del toolkit: `skills/core`, `skills/domains`, `skills/technologies`.
- **Demo 1** (ver [`demo-script.md`](demo-script.md#demo-1--instalar-las-skills)): instalar con
  `scripts/install.ps1` / `install.sh`, con `-DryRun` primero.
- **Demo 2** (ver [`demo-script.md`](demo-script.md#demo-2--el-mismo-pedido-sin-skills-y-con-skills)):
  mismo pedido al agente sin skills y con skills. Mostrar el *diff* lado a lado.
- Aclaración explícita: lo que se ve en vivo es **un ejemplo**, no una medición.

### 4. C# 15: union types y `switch` exhaustivo (8 min)

- Manejo de errores: `examples/dotnet/docs/15-*.md` (`Ex15_ErrorHandling`) — excepciones para lo
  inesperado, resultados tipados para lo esperado.
- Union types y jerarquías cerradas: `examples/dotnet/docs/16-*.md` (`Ex16_UnionTypes`).
- **Mentimeter `UT-01`** (“Llega un caso nuevo”) antes de la demo.
- **Demo 3** (ver [`demo-script.md`](demo-script.md#demo-3--union-types-y-switch-exhaustivo)): agregar
  un caso a la unión y ver cómo el compilador señala cada `switch` incompleto.
- Advertencia: el valor `default` de una unión contiene `null` (reto `UT-04` si hay tiempo).

### 5. Quality gates (6 min)

- **Mentimeter `AI-02`** (“95 % de cobertura”): tests tautológicos generados por IA.
- **Demo 4** (ver [`demo-script.md`](demo-script.md#demo-4--quality-gates-en-ci)): pipeline con build
  `-warnaserror`, tests, formato y auditoría de paquetes.
- **Mentimeter `QG-01`** (“¿Qué garantiza una skill?”) como cierre del bloque.

### 6. Cómo medir si las skills ayudan (3 min)

- Presentar [`evaluations/README.md`](../../evaluations/README.md): 4 condiciones (sin skills, core, core +
  tecnología, skills + quality gates), mismas tareas, varias ejecuciones, rúbrica 0–3.
- Mostrar una tarea **negativa** (por ejemplo, “corregir un typo”): un buen agente **no** refactoriza.
- Mensaje: “No traigo resultados para venderles; traigo un método para que midan en su contexto”.

### 7. Cierre (4 min)

Tres ideas para llevarse:
1. Pide a la IA **contexto + verificación**, no solo código.
2. Aplica principios **cuando resuelven un problema real**.
3. Haz que el compilador y el CI trabajen por ti (C# 15 ayuda).

Enlace al repositorio y a [`resources.md`](resources.md). Preguntas.

## Plan de recorte (si vas tarde)

| Si te faltan… | Recorta |
|---|---|
| 3 min | La votación `QG-01` (menciónala de palabra). |
| 6 min | El bloque 6 se reduce a una slide con el enlace a `evaluations/`. |
| 10 min | La Demo 2 se muestra con capturas preparadas en vez de en vivo. |
