# 07 — Skills de IA y quality gates

---

## QG-01 — ¿Qué garantiza una skill?

**Pregunta:** Instalaste las skills `clean-code` y `solid-principles` en tu agente. ¿Qué afirmación es
correcta?

```yaml
---
name: clean-code
description: >-
  Write and improve code that is easy to read, change and verify ...
  Use when writing new code, modifying existing code, reviewing readability ...
---
```

- **A)** A partir de ahora el código generado será limpio.
- **B)** Las skills aportan instrucciones y contexto que aumentan la probabilidad de seguir buenas
  prácticas, pero el resultado se sigue verificando con revisión, tests y quality gates.
- **C)** Las skills reemplazan el code review humano.
- **D)** Las skills solo funcionan con un lenguaje de programación concreto.

---

## QG-02 — ¿Qué gate lo detecta?

**Pregunta:** Alguien agrega un caso nuevo a una unión de C# 15 y olvida actualizar un `switch`. ¿Qué paso
de este pipeline lo detecta?

```yaml
steps:
  - run: dotnet format --verify-no-changes
  - run: dotnet build --configuration Release -warnaserror
  - run: dotnet test --configuration Release --no-build
  - run: ./scripts/check-coverage.sh --min 80
```

- **A)** `dotnet format`
- **B)** `dotnet build` con warnings como errores
- **C)** El umbral de cobertura
- **D)** Ninguno

---

## QG-03 — El umbral de cobertura

**Pregunta:** El equipo exige 90 % de cobertura en CI y le pide al agente “sube la cobertura para que pase
el gate”. ¿Cuál es el mayor riesgo?

```csharp
[Fact]
public void Process_DoesNotThrow()
{
    var processor = new OrderProcessor(new FakeRepository(), new FakeClock());

    var exception = Record.Exception(() => processor.Process(SampleOrders.Any()));

    Assert.Null(exception);
}
```

- **A)** Ninguno: más cobertura siempre es mejor.
- **B)** Tests que ejecutan código pero casi no verifican comportamiento; la métrica sube sin que suba la
  confianza.
- **C)** Que el umbral sea bajo; debería ser 100 %.
- **D)** Que los tests tarden demasiado.

---

## QG-04 — La skill que nunca se activa

**Pregunta:** Escribiste una skill para revisar migraciones de EF Core, pero el agente casi nunca la usa.
¿Qué cambio tiene más probabilidad de ayudar?

```yaml
---
name: ef-migrations
description: Helps with code.
---
```

- **A)** Hacer la `description` específica: qué hace y cuándo usarla, con los términos que usaría el
  usuario (EF Core, migración, `dotnet ef`, esquema).
- **B)** Cambiar el nombre de la carpeta a mayúsculas.
- **C)** Hacer el `SKILL.md` mucho más largo, con todo el manual de EF Core.
- **D)** Instalar más skills para que el agente tenga más opciones.
