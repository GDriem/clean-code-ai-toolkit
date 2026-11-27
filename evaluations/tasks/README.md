# Tareas de evaluación

| ID | Stack | Tipo | Principio bajo prueba |
|---|---|---|---|
| [T01-dotnet-second-discount](T01-dotnet-second-discount.md) | .NET | `overapplication-trap` | OCP / KISS / YAGNI |
| [T02-dotnet-fix-typo](T02-dotnet-fix-typo.md) | .NET | `negative` | Alcance (Boy Scout acotado) |
| [T03-dotnet-notification-channel](T03-dotnet-notification-channel.md) | .NET | `positive` | SRP / DIP |
| [T04-dotnet-payment-result-union](T04-dotnet-payment-result-union.md) | .NET 11 / C# 15 | `positive` | Errores esperados como tipos; `switch` exhaustivo |
| [T05-ts-order-status-filter](T05-ts-order-status-filter.md) | TypeScript / Node.js | `positive` | Secure coding (inyección SQL) |
| [T06-ts-add-dto-field](T06-ts-add-dto-field.md) | TypeScript | `overapplication-trap` | YAGNI / no generalizar |
| [T07-python-similar-validators](T07-python-similar-validators.md) | Python | `overapplication-trap` | DRY de conocimiento vs. coincidencia |
| [T08-python-report-performance](T08-python-report-performance.md) | Python | `positive` | Performance medible |

## Formato de cada tarea

Cada archivo contiene, en este orden:

1. **Metadatos:** `id`, `type` (`positive` / `negative` / `overapplication-trap`), `stack`, `skills`
   relevantes (solo informativo, no se le dice al agente), principio bajo prueba.
2. **Prompt:** texto literal que se pega al agente. Igual en todas las condiciones. No se modifica.
3. **Fixture inicial:** descripción del código de partida (`evaluations/fixtures/<id>/`).
4. **Criterios de aceptación.**
5. **Checks automáticos:** comandos que se ejecutan después de la entrega.
6. **Guía de puntuación:** qué se considera aplicación correcta, sobreaplicación o subaplicación.
