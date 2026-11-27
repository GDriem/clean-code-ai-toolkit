# Challenges — Quiz interactivo para Mentimeter

> **English note:** This folder contains a Spanish-language, Mentimeter-ready multiple-choice quiz used in the
> DevFest talk *"Clean Code y otros hacks en tiempos de AI with C#"*. Questions live in `questions/` and
> answers live in `solutions/` (same IDs) so you can project the questions without revealing the answers.
> Code identifiers are in English. Many questions intentionally have more than one defensible answer:
> the solutions explain the recommended answer *and* the contexts where another option is valid.

## Estructura

```text
challenges/
├── README.md                  ← este archivo
├── questions/                 ← SOLO preguntas, código y opciones (se pueden proyectar)
│   ├── 01-clean-code.md
│   ├── 02-solid.md
│   ├── 03-overengineering.md
│   ├── 04-modern-csharp.md
│   ├── 05-union-types.md
│   ├── 06-ai-generated-code.md
│   └── 07-ai-skills-and-quality-gates.md
└── solutions/                 ← respuesta recomendada, explicación, trade-offs (NO proyectar)
    └── (mismos nombres de archivo)
```

Cada reto tiene un ID estable (`CC-01`, `SO-02`, `OE-03`, …). El mismo ID aparece en `questions/` y en
`solutions/`. Los archivos de preguntas **no** contienen respuestas, pistas ni comentarios que delaten la
opción correcta. Por eso están separados: puedes compartir pantalla con `questions/` abierto sin riesgo.

| Prefijo | Categoría | Archivo |
|---|---|---|
| `CC` | Clean Code | `01-clean-code.md` |
| `SO` | SOLID | `02-solid.md` |
| `OE` | Sobreingeniería | `03-overengineering.md` |
| `MC` | C# moderno | `04-modern-csharp.md` |
| `UT` | Union types (C# 15) | `05-union-types.md` |
| `AI` | Código generado por IA | `06-ai-generated-code.md` |
| `QG` | Skills de IA y quality gates | `07-ai-skills-and-quality-gates.md` |

## Cómo montarlo en Mentimeter

1. **Crea una presentación nueva** y usa slides de tipo **Multiple Choice** (o **Quiz / Select answer** si
   quieres puntaje y leaderboard).
2. **Una slide por reto.** Copia en el título la pregunta (en una línea) y pon el ID (`CC-01`) en el
   subtítulo para poder encontrar luego la solución.
3. **El código:** Mentimeter no resalta sintaxis. Opciones:
   - Haz una captura del bloque de código desde tu editor (tema de alto contraste, fuente ≥ 20 pt) e
     insértala como imagen de la slide.
   - O alterna: una slide de contenido (imagen del código) seguida de la slide de votación.
4. **Opciones:** copia literalmente las opciones A–D. Mantén las letras en el texto (“A) …”) para que el
   público pueda comentarlas en voz alta.
5. **Modo Quiz (opcional):** si usas *Select answer* con respuesta correcta, marca la opción recomendada
   del archivo de soluciones. Ojo: en los retos con matices (ver “otras respuestas válidas”) es mejor usar
   *Multiple Choice* sin respuesta correcta y discutir el resultado.
6. **Oculta resultados** hasta que termine la votación (opción *Hide results* / *Show results on click*).
7. **Ten el archivo de soluciones abierto en otro monitor o en el teléfono**, nunca en la pantalla
   compartida.

## Tiempos sugeridos

| Formato | Retos | Tiempo por reto | Total |
|---|---|---|---|
| Charla de 45 min (rompehielos + cierre) | 3–5 | 60–90 s votación + 1–2 min discusión | ~10 min |
| Taller de 90 min | 10–14 | 90 s votación + 2–3 min discusión | ~45 min |
| Sesión completa / dojo | Los 7 bloques | 2 min votación + 3 min discusión | 2 h aprox. |

Recomendación para la charla de DevFest: `CC-01`, `OE-01`, `UT-01`, `AI-02` y `QG-01` (ver
[`docs/devfest/talk-outline.md`](../docs/devfest/talk-outline.md)).

## Tips de facilitación

- **Vota primero, explica después.** No leas las opciones con entonación que delate la respuesta.
- **Muestra la distribución y pregunta a la minoría** “¿por qué elegiste esa?”. Muchas veces tienen un
  contexto válido; las soluciones incluyen la sección *Contextos donde otra respuesta puede ser válida*
  precisamente para esto.
- **No hay “respuesta del libro”.** El mensaje central de la charla es que los principios se aplican con
  contexto. Si alguien defiende bien otra opción, reconócelo.
- **Conecta con la IA:** después de cada respuesta pregunta “¿qué habría generado un agente sin
  contexto?”. Sirve de puente hacia las demos con y sin skills.
- **Ritmo:** si una pregunta genera mucho debate, corta con “lo seguimos en el pasillo” y avanza.
- **Accesibilidad:** lee la pregunta en voz alta y describe el código brevemente para quien no alcance a
  ver la pantalla.
- **Código C# 15 / .NET 11:** los retos de `05-union-types.md` usan sintaxis estable de C# 15
  (`union`, `closed`). Si el público aún no la conoce, muestra antes la slide de introducción de la demo.

## Cómo contribuir un reto nuevo

1. Elige la categoría y el siguiente ID libre.
2. Agrega la pregunta en `questions/NN-categoria.md` (ID, pregunta, fragmento de código, 2–4 opciones) —
   **sin respuesta ni pistas**.
3. Agrega la solución con el mismo ID en `solutions/NN-categoria.md` con las secciones: respuesta
   recomendada, explicación, principio relacionado, trade-offs y contextos donde otra respuesta puede ser
   válida.
4. El código debe compilar (o ser un fragmento claramente parcial) y usar solo sintaxis documentada de
   C#. No inventes features del lenguaje.
