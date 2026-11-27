# DevFest — “Clean Code y otros hacks en tiempos de AI with C#”

Material de apoyo de la charla. Todo el contenido está en español; los identificadores de código, en
inglés.

## Índice

| Documento | Para qué sirve |
|---|---|
| [talk-outline.md](talk-outline.md) | Agenda de la charla (~45 min) con tiempos, mensajes clave y momentos de demo. |
| [demo-script.md](demo-script.md) | Guion paso a paso de las demos: instalación de skills, agente sin/con skills, union types, quality gates. |
| [glossary.md](glossary.md) | Glosario español/inglés de los términos de la charla. |
| [resources.md](resources.md) | Enlaces oficiales y lecturas recomendadas. |

## Material relacionado en el repositorio

| Carpeta | Contenido |
|---|---|
| [`skills/`](../../skills) | Las Agent Skills del toolkit (core, domains, technologies). |
| [`scripts/install.ps1`](../../scripts/install.ps1) / [`install.sh`](../../scripts/install.sh) | Instalador de skills por proyecto o por usuario. |
| [`examples/dotnet/`](../../examples/dotnet) | Demo .NET 11 / C# 15: ejemplos *Before* / *After* y su documentación en `examples/dotnet/docs/`. |
| [`challenges/`](../../challenges) | Quiz para Mentimeter (preguntas y soluciones separadas). |
| [`evaluations/`](../../evaluations) | Metodología para comparar un agente sin skills, con skills y con quality gates. |

## Mensaje central

1. La IA acelera la escritura de código; **no** reemplaza el criterio sobre qué código vale la pena
   escribir.
2. Los principios (Clean Code, SOLID, KISS, YAGNI) se aplican **con contexto**. Aplicarlos de más también
   es un defecto.
3. Las Agent Skills le dan a un agente ese contexto de forma reutilizable y versionable, pero **no
   garantizan** código limpio.
4. El compilador, los tests y los quality gates en CI son la red de seguridad. C# 15 (union types,
   jerarquías cerradas, `switch` exhaustivo) convierte parte del diseño en verificaciones del compilador.

## Checklist antes de la charla

- [ ] .NET 11 SDK instalado (`dotnet --version`) y `examples/dotnet` compila (`dotnet build`).
- [ ] Repositorio de demo limpio, clonado en una carpeta corta (evita rutas largas en pantalla).
- [ ] Agente de IA autenticado y probado; versión del agente y del modelo anotadas.
- [ ] Presentación de Mentimeter preparada con los retos elegidos (ver [`challenges/README.md`](../../challenges/README.md)).
- [ ] Plan B: capturas o grabación de cada demo por si falla la red.
- [ ] Fuente del editor y de la terminal ≥ 20 pt, tema de alto contraste.
