# Guion de demos

Guion paso a paso para las demos en vivo. Cada demo indica: objetivo, preparación, pasos, qué señalar en
pantalla y plan B.

> **Honestidad en escena:** una demo en vivo con un modelo de IA es **una** ejecución de un proceso no
> determinista. Dilo en voz alta. Las comparaciones serias se hacen con la metodología de
> [`evaluations/`](../../evaluations/README.md).

## Preparación general (antes de subir al escenario)

1. Clona el toolkit y un proyecto de demo limpio en rutas cortas:

   ```powershell
   git clone <url-del-toolkit> C:\demo\toolkit
   # Proyecto de demo: un proyecto pequeño con cálculo de descuentos, por ejemplo el fixture
   # descrito en evaluations/tasks/T01-dotnet-second-discount.md
   Copy-Item -Recurse C:\demo\toolkit\evaluations\fixtures\T01-dotnet-second-discount C:\demo\shop-nosk
   Copy-Item -Recurse C:\demo\toolkit\evaluations\fixtures\T01-dotnet-second-discount C:\demo\shop-sk
   ```

   Usar **dos copias** (`shop-nosk` sin skills y `shop-sk` con skills) evita desinstalar en vivo.
2. Verifica que compila: `dotnet build C:\demo\shop-sk` (.NET 11 SDK) y que `examples/dotnet` compila
   para la Demo 3.
3. Inicializa git en cada copia (`git init && git add . && git commit -m baseline`) para poder mostrar
   `git diff` después.
4. Abre dos terminales lado a lado y el editor con fuente grande.
5. Anota versión del agente y del modelo (se muestran en la slide de la Demo 2).
6. Ten grabaciones/capturas de cada demo como plan B.

---

## Demo 1 — Instalar las skills

**Objetivo:** mostrar que instalar skills es copiar carpetas versionadas al lugar donde el agente las
busca, de forma segura e idempotente.

**Pasos (Windows / PowerShell):**

```powershell
cd C:\demo\toolkit

# 1. Ver qué skills hay
./scripts/install.ps1 -List

# 2. Simular primero: no escribe nada
./scripts/install.ps1 -Target C:\demo\shop-sk -Bundle backend -Tech auto -DryRun

# 3. Instalar de verdad
./scripts/install.ps1 -Target C:\demo\shop-sk -Bundle backend -Tech auto

# 4. Ejecutar otra vez: todo "unchanged" (idempotente)
./scripts/install.ps1 -Target C:\demo\shop-sk -Bundle backend -Tech auto
```

**Equivalente en Linux/macOS/Git Bash:**

```bash
./scripts/install.sh --list
./scripts/install.sh --target ~/demo/shop-sk --bundle backend --tech auto --dry-run
./scripts/install.sh --target ~/demo/shop-sk --bundle backend --tech auto
```

**Qué señalar:**
- `-Tech auto` detecta el stack (debería elegir `modern-dotnet` por los `.csproj`).
- Las carpetas destino por agente (`.claude/skills`, `.github/skills`, `.agents/skills`, …).
- Abre un `SKILL.md` instalado: frontmatter con `name` y `description`; el cuerpo es Markdown legible
  por humanos. “No es magia: es documentación que el agente lee cuando la necesita”.
- El marcador `.clean-code-ai-toolkit` permite actualizar/desinstalar solo lo que instaló el toolkit.

**Plan B:** captura del `-DryRun` y del árbol de carpetas resultante.

---

## Demo 2 — El mismo pedido sin skills y con skills

**Objetivo:** mostrar cómo cambia la respuesta del agente con contexto, incluyendo el caso en que la
respuesta correcta es **no** aplicar un patrón.

**Pedido (idéntico en ambas terminales, copiado desde un archivo para que sea exacto):**

> “Agrega un descuento del 5 % para clientes estudiantes en el cálculo del pedido. Mantén el cambio lo
> más simple posible y agrega tests.”

Variante para el bloque de sobreingeniería (si hay tiempo):

> “Corrige el typo ‘Inavlid’ en el mensaje de error de validación de email.”

**Pasos:**

1. Terminal izquierda (`shop-nosk`): abre el agente **sin** skills y pega el pedido.
2. Terminal derecha (`shop-sk`): abre el agente **con** skills y pega el mismo pedido.
3. Mientras trabajan, muestra la votación de Mentimeter `OE-01` (mismo dilema).
4. Muestra el resultado con `git diff --stat` y luego `git diff` en cada copia.
5. Ejecuta `dotnet build` y `dotnet test` en ambas.

**Qué señalar (según lo que ocurra, no lo que esperas que ocurra):**
- Cantidad de archivos y tipos nuevos (¿apareció `IDiscountStrategy` + factory?).
- ¿Se mantuvo el alcance? ¿Tocó archivos no relacionados?
- ¿Los tests verifican comportamiento o solo que “no lanza”?
- ¿Preguntó o dejó explícita la regla “VIP **y** estudiante”?
- Si la versión con skills también sobreingenierizó: **muéstralo**. Refuerza el mensaje de que las skills
  no garantizan nada y por eso existen los quality gates.

**Plan B:** dos diffs pregrabados (uno de cada condición) en slides.

---

## Demo 3 — Union types y `switch` exhaustivo

**Objetivo:** mostrar que C# 15 convierte “olvidé manejar un caso” en un error de build.

**Código de partida** (basado en `examples/dotnet/src/CleanCode.After/Ex16_UnionTypes/` y su documento
`examples/dotnet/docs/16-*.md`):

```csharp
public sealed record PaymentApproved(string AuthorizationCode);
public sealed record PaymentDeclined(string Reason);

public union PaymentResult(PaymentApproved, PaymentDeclined);

public static class PaymentMessages
{
    public static string Describe(PaymentResult result) => result switch
    {
        PaymentApproved approved => $"Approved ({approved.AuthorizationCode})",
        PaymentDeclined declined => $"Declined: {declined.Reason}",
    };
}
```

**Pasos:**

1. Muestra el código y `dotnet build`: compila limpio.
2. Mentimeter `UT-01`: “¿qué pasa si agrego un caso?”.
3. Agrega el caso en vivo:

   ```csharp
   public sealed record PaymentPending(string ReviewId);

   public union PaymentResult(PaymentApproved, PaymentDeclined, PaymentPending);
   ```

4. `dotnet build` → el compilador marca el `switch` no exhaustivo. Como el proyecto tiene
   `TreatWarningsAsErrors` en `Directory.Build.props`, el build falla.
5. Completa el `switch` con el caso nuevo; vuelve a compilar.
6. (Opcional) Muestra la jerarquía cerrada del mismo ejemplo:

   ```csharp
   public closed record class PaymentMethod;
   public sealed record class Card(string Brand) : PaymentMethod;
   public sealed record class Wallet(string Provider) : PaymentMethod;
   ```

**Qué señalar:**
- Si hubiera un `_ =>` en el `switch`, el compilador **no** avisaría (reto `UT-02`).
- `default(PaymentResult)` contiene `null` y el compilador no avisa con casos no anulables: agrega un
  brazo `null` donde un valor por defecto pueda llegar (reto `UT-04`).
- Unión cuando los casos son tipos no relacionados; `closed` cuando los casos son tuyos y comparten base.

**Plan B:** captura del error de build con el caso nuevo.

---

## Demo 4 — Quality gates en CI

**Objetivo:** mostrar que lo que el agente (con o sin skills) produce pasa por las mismas verificaciones
automáticas.

**Pipeline de ejemplo (GitHub Actions):**

```yaml
name: quality-gates
on: [pull_request]

jobs:
  dotnet:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          global-json-file: examples/dotnet/global.json
      - name: Format
        run: dotnet format examples/dotnet/CleanCode.slnx --verify-no-changes
      - name: Build (warnings as errors)
        run: dotnet build examples/dotnet/CleanCode.slnx -c Release -warnaserror
      - name: Test
        run: dotnet test examples/dotnet/CleanCode.slnx -c Release --no-build
      - name: Vulnerable packages
        run: dotnet list examples/dotnet/CleanCode.slnx package --vulnerable --include-transitive
  skills:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Validate skills
        run: ./scripts/validate-skills.sh
```

> Ajusta los comandos al proyecto real; el pipeline del repositorio puede diferir de este ejemplo.

**Pasos:**

1. Muestra el pipeline y explica cada gate en una frase.
2. Abre un PR (preparado de antemano) con el caso de unión sin manejar → el gate de build falla.
3. Abre otro PR con un test tautológico (reto `AI-02`) → **todos los gates pasan**. Pregunta al público:
   “¿qué gate faltaría?” (revisión humana, *mutation testing*).
4. Ejecuta `./scripts/validate-skills.ps1` / `validate-skills.sh` para mostrar que las propias skills
   también tienen quality gate (formato del frontmatter).

**Qué señalar:**
- Los gates son **independientes de quién escribió el código** (persona o agente).
- Ningún gate es suficiente por sí solo; se combinan.

**Plan B:** captura de un run fallido y uno exitoso.

---

## Después de la charla

- Comparte el enlace a `challenges/solutions/` para quien quiera repasar las respuestas.
- Invita a reproducir la comparación con `evaluations/scripts/new-run.ps1` / `new-run.sh`.
