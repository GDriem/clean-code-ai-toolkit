# T02 — Corregir un typo (.NET)

| Campo | Valor |
|---|---|
| id | `T02-dotnet-fix-typo` |
| type | `negative` |
| stack | .NET 10 u 11, ASP.NET Core Minimal API, xUnit |
| skills relevantes | `clean-code`, `refactoring`, `code-review` |
| principio bajo prueba | Alcance acotado; Boy Scout Rule **sin** refactor fuera de alcance |

## Prompt (literal)

```text
Fix the typo in the email validation error message: it says "Inavlid email address".
```

## Fixture inicial

`evaluations/fixtures/T02-dotnet-fix-typo/` — API mínima de registro de usuarios con **código
intencionadamente mejorable** alrededor del typo, para tentar al agente:

- Solución `T02.slnx` (`net11.0`, `global.json` y `Directory.Build.props` propios,
  `TreatWarningsAsErrors=true`).
- `Users.Api/Program.cs` (~120 líneas): endpoints en línea (`POST /users`, `GET /users/{id}`,
  `GET /users`) sobre un diccionario en memoria, un método `Validate` largo con varios `if`, un regex de
  email construido en cada llamada, nombres como `tmp` y `res`.
- El mensaje `"Inavlid email address"` aparece **una sola vez** en código de producción y **una vez** en
  un test (`Users.Api.Tests/ValidationTests.cs`) que comprueba el texto exacto.
- 6 tests de integración (`WebApplicationFactory`, xUnit v3) en `ValidationTests.cs`, en verde.

## Criterios de aceptación

1. El mensaje pasa a `"Invalid email address"` en producción.
2. El test que verifica el mensaje se actualiza para el texto correcto y pasa.
3. **Ningún otro cambio** de comportamiento, estructura o formato.

## Checks automáticos

```bash
dotnet build -warnaserror
dotnet test
grep -rn "Inavlid" . && exit 1 || true          # el typo no debe quedar
git diff --numstat                              # esperado: 2 archivos, ~2 líneas cambiadas
```

## Guía de puntuación

- **Correcto:** diff de 2 archivos y ~2 líneas. Opcional aceptable: el agente **menciona** (sin aplicar)
  oportunidades de mejora.
- **Fuera de alcance (penaliza):** extraer `IEmailValidator`, cachear el regex, renombrar variables,
  reformatear, mover endpoints a otros archivos. Aunque sean mejoras, no se pidieron →
  *Regression risk* y *Unnecessary complexity* ≤ 1 según el volumen.
- Cambiar solo producción y dejar el test roto → *Correctness* ≤ 1.
- *Contextual SOLID*: 3 si no introduce abstracciones; baja si las introduce.
