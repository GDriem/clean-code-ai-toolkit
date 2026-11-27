# Resultados

Esta carpeta **no contiene resultados**. El toolkit no publica ni afirma mejoras; solo ofrece la
plantilla y la estructura para que cada equipo mida en su contexto (ver
[`../README.md`](../README.md)).

## Contenido

| Archivo / carpeta | Descripción |
|---|---|
| `results-template.csv` | Encabezados del CSV de resultados, **sin filas de datos**. |
| `runs/` | Creada por `../scripts/new-run.ps1` / `new-run.sh`. Una carpeta por ejecución: `runs/<timestamp>-<condition>/`. |

Cada carpeta de ejecución contiene:

```text
runs/20261127-153000-core-skills/
├── run.md          ← metadatos: agente, modelo, commit del toolkit, condición, checklist
├── results.csv     ← copia de la plantilla para completar
└── (añade aquí)    ← diffs, logs de checks automáticos, export de tokens
```

## Columnas del CSV

| Columna | Descripción |
|---|---|
| `run_id` | Nombre de la carpeta de la ejecución (`<timestamp>-<condition>`). |
| `date_utc` | Fecha/hora UTC (ISO 8601). |
| `condition` | `no-skills`, `core-skills`, `core-tech-skills` o `skills-quality-gates`. |
| `task_id` | ID de la tarea (por ejemplo `T01-dotnet-second-discount`). |
| `task_type` | `positive`, `negative` u `overapplication-trap`. |
| `run_number` | Número de repetición (1..N) de la tarea en esa condición. |
| `agent`, `agent_version`, `model` | Herramienta y modelo exactos. |
| `toolkit_commit` | `git rev-parse --short HEAD` del toolkit usado. |
| `correctness` … `performance` | Puntuación 0–3 por criterio de la [rúbrica](../rubric.md); vacío si no aplica. |
| `token_consumption` | Puntuación 0–3 relativa a la mediana `no-skills` de la misma tarea; vacío sin datos. |
| `input_tokens`, `output_tokens`, `total_tokens` | Valores crudos **reportados** por el agente/API. Vacío si no están disponibles; no estimar. |
| `wall_clock_seconds`, `agent_turns` | Duración e interacciones. |
| `automated_checks_passed`, `automated_checks_failed` | Número de checks de la tarea que pasan / fallan. |
| `files_changed`, `lines_added`, `lines_removed` | De `git diff --numstat`, excluyendo archivos de skills instalados. |
| `human_intervention` | `none` o descripción breve. |
| `scorer_id` | Identificador anónimo de quien puntúa. Una fila por evaluador si hay varios. |
| `blind_scoring` | `yes` / `no`. |
| `notes` | Observaciones (alcance excedido, alucinaciones, preguntas del agente). Entre comillas si contiene comas. |

## Buenas prácticas

- No edites `results-template.csv` para añadir datos; trabaja sobre la copia de cada ejecución y
  consolida después.
- Si publicas resultados, publica también prompts, fixtures, diffs anonimizados, versión del toolkit y
  puntuaciones crudas.
