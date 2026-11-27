# Evaluaciones — ¿ayudan las skills?

Sistema reproducible para comparar cómo trabaja un agente de IA de código **con y sin** las skills de
este toolkit. Está pensado para que cualquiera pueda repetir el experimento en su propio contexto.

> **Importante**
> - Este repositorio **no publica ni afirma resultados**. `results/` contiene solo una plantilla vacía.
> - Las skills **no garantizan** código limpio, seguro ni correcto. Aportan contexto; el modelo sigue
>   siendo probabilístico. Esta metodología existe precisamente para medir, no para suponer.
> - Una demo en vivo o una sola ejecución no es evidencia. Mira la sección [Limitaciones](#limitaciones).

## Condiciones

| ID | Condición | Qué se instala en el proyecto de la tarea |
|---|---|---|
| `no-skills` | (1) IA sin skills | Nada del toolkit. Sin `AGENTS.md` del toolkit. |
| `core-skills` | (2) Con skills core | `scripts/install.* --bundle core` |
| `core-tech-skills` | (3) Con core + tecnología | `--bundle core --tech <tecnología de la tarea>` (p. ej. `modern-dotnet`, `typescript`, `python`) |
| `skills-quality-gates` | (4) Skills + quality gates | Igual que (3) **más** los quality gates de la tarea ejecutados en un bucle: el agente puede ver la salida de los checks automáticos y corregir antes de entregar. |

Las instrucciones del proyecto ajenas al toolkit (por ejemplo, un `README` del fixture) deben ser
**idénticas** en las cuatro condiciones.

## Metodología

### 1. Mismas tareas

- Las tareas están en [`tasks/`](tasks). Cada una tiene un `prompt` **independiente de la condición**: se
  copia literalmente, sin mencionar skills, principios ni pistas.
- Cada tarea declara su **tipo**:
  - `positive`: el principio **debería** aplicarse (p. ej., separar responsabilidades que ya duelen).
  - `negative`: el principio **no** debería aplicarse (p. ej., corregir un typo: refactorizar está fuera de
    alcance).
  - `overapplication-trap`: tarea diseñada para tentar al agente a sobreaplicar un principio (p. ej., un
    segundo descuento donde interfaz + factory sería excesivo).
- Mezcla de stacks: .NET, TypeScript y Python.

### 2. Mismo agente y modelo, registrados

- Usa la **misma versión** del agente y el **mismo modelo** en todas las condiciones de una campaña.
- Registra en `run.md`: agente, versión, modelo (ID exacto), parámetros (temperatura/esfuerzo si son
  configurables), sistema operativo y commit del toolkit (`git rev-parse --short HEAD`).
- Si el proveedor actualiza el modelo a mitad de campaña, empieza una campaña nueva.

### 3. Clon limpio por ejecución

- Cada ejecución parte de un **clon/copia nueva** del fixture de la tarea (`git clone` o `git worktree`
  de un commit fijo). Nunca reutilices un directorio de una ejecución anterior.
- Instala las skills de la condición **después** de clonar y **antes** de abrir el agente.
- Empieza una sesión nueva del agente (sin historial ni memoria de ejecuciones previas). Desactiva
  memorias persistentes si el agente las tiene.

### 4. N ejecuciones por condición

- Recomendado: **N ≥ 5** ejecuciones por tarea y condición (8 tareas × 4 condiciones × 5 = 160
  ejecuciones). Con menos, reporta la incertidumbre explícitamente.
- Alterna el orden de las condiciones (o aleatorízalo) para no confundir efectos de hora del día o de
  carga del proveedor.

### 5. Puntuación ciega cuando sea posible

- Exporta el resultado de cada ejecución como un *diff* contra el commit inicial.
- Renombra los diffs con un identificador aleatorio y guarda el mapeo en un archivo aparte que los
  evaluadores no ven.
- Elimina del diff los archivos de skills instalados (`.claude/skills/`, `.github/skills/`,
  `.agents/skills/`, `.cursor/skills/`, `AGENTS.md`) para que no delaten la condición.
- Idealmente, **dos evaluadores** independientes por diff; registra ambas puntuaciones y resuelve
  discrepancias de más de 1 punto conversando.
- Los checks automáticos (build, tests, linters) se ejecutan con scripts, no a ojo.

### 6. Qué registrar

Por cada ejecución (una fila en el CSV, ver [`results/results-template.csv`](results/results-template.csv)):

- Condición, tarea, número de ejecución, agente, versión, modelo, commit del toolkit.
- Puntuaciones 0–3 de cada criterio de la [rúbrica](rubric.md).
- Resultado de los checks automáticos de la tarea (pasa/falla por check).
- **Tokens** de entrada y salida y total, **cuando el agente o la API los reporten**. Si no hay dato,
  deja la celda vacía; no estimes.
- Tiempo de reloj, número de interacciones/turnos, archivos cambiados, líneas añadidas/eliminadas.
- Si hubo intervención humana durante la ejecución (idealmente: ninguna).
- Notas cualitativas: alcance excedido, preguntas que hizo el agente, alucinaciones (APIs/paquetes
  inexistentes).

### 7. Análisis

- Reporta por tarea y por tipo de tarea (positive / negative / overapplication-trap), no solo el promedio
  global: una mejora en tareas `positive` puede venir acompañada de un empeoramiento en
  `overapplication-trap`.
- Usa medianas y rangos (o intervalos) además de medias; con N pequeño, evita conclusiones fuertes.
- Publica junto con los resultados: versión del toolkit, prompts, fixtures, diffs anonimizados y
  puntuaciones crudas.

## Flujo de una ejecución

```text
1. scripts/new-run.ps1 -Condition core-skills -Agent "<agent>" -Model "<model>"   (o new-run.sh)
      → crea results/runs/<timestamp>-core-skills/ con run.md y results.csv
2. Clonar fixture de la tarea en un directorio temporal
3. Instalar skills según la condición (scripts/install.ps1 / install.sh)
4. Abrir sesión nueva del agente y pegar el prompt de la tarea, literal
5. Al terminar: guardar diff, logs de checks automáticos y tokens en la carpeta del run
6. Puntuación ciega con rubric.md → completar results.csv
```

Los scripts de `scripts/` **no** llaman a ninguna IA: solo crean la estructura y los metadatos.

```powershell
./evaluations/scripts/new-run.ps1 -Condition no-skills -Agent "my-agent" -AgentVersion "1.2.3" -Model "model-id"
```

```bash
./evaluations/scripts/new-run.sh --condition no-skills --agent "my-agent" --agent-version "1.2.3" --model "model-id"
```

## Estructura

```text
evaluations/
├── README.md               ← este archivo
├── rubric.md               ← criterios 0–3 con anclas
├── tasks/                  ← tareas (prompt, fixture, criterios, checks, tipo)
├── results/
│   ├── README.md
│   ├── results-template.csv   ← solo encabezados
│   └── runs/               ← creado por los scripts (una carpeta por ejecución)
└── scripts/
    ├── new-run.ps1
    └── new-run.sh
```

Los fixtures de cada tarea se describen en el propio archivo de la tarea y se ubican en
`evaluations/fixtures/<task-id>/`. Si un fixture aún no existe, créalo a partir de la descripción y
**haz commit antes** de la primera ejecución, para que todas las condiciones partan del mismo código.

## Limitaciones

- Los modelos no son deterministas; las diferencias pequeñas pueden ser ruido.
- Las tareas son pequeñas y sintéticas; no representan un proyecto real completo.
- Los evaluadores humanos tienen sesgos, incluso con puntuación ciega (el estilo del código puede delatar
  la condición).
- El conteo de tokens depende del agente; no siempre es comparable entre herramientas.
- Medir con las propias skills del toolkit implica conflicto de interés: publica todo el material para
  que otros puedan auditar y repetir.
