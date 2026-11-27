# Glosario español / inglés

Términos usados en la charla, los retos y el toolkit. Cuando el término en inglés es el habitual en la
industria, se indica como tal.

| Español | English | Definición breve |
|---|---|---|
| Agente (de código) | Coding agent | Herramienta de IA que lee, modifica y ejecuta código en un repositorio a partir de instrucciones. |
| Skill de agente | Agent Skill | Carpeta con un `SKILL.md` (frontmatter `name` + `description` e instrucciones) y recursos opcionales que un agente carga cuando son relevantes. |
| Carga progresiva | Progressive disclosure | El agente ve primero solo nombre y descripción de cada skill y carga el resto bajo demanda. |
| Puerta de calidad | Quality gate | Verificación automática que bloquea un cambio si no cumple un criterio (build, tests, formato, seguridad). |
| Integración continua | Continuous Integration (CI) | Ejecución automática de build y verificaciones en cada cambio. |
| Código limpio | Clean code | Código fácil de leer, cambiar y verificar por la siguiente persona. |
| Nombre con significado | Meaningful name | Identificador que revela intención sin necesidad de comentario. |
| Número mágico | Magic number | Literal sin nombre cuyo significado hay que adivinar. |
| No te repitas | DRY (Don't Repeat Yourself) | No duplicar **conocimiento**; no confundir con texto parecido. |
| Mantenlo simple | KISS (Keep It Simple, Stupid) | Preferir la solución más simple que resuelva el problema. |
| No lo vas a necesitar | YAGNI (You Aren't Gonna Need It) | No construir para requisitos hipotéticos. |
| Regla del Boy Scout | Boy Scout Rule | Dejar el código que tocas un poco mejor, con alcance acotado. |
| Olor de código | Code smell | Síntoma superficial que suele indicar un problema de diseño. |
| Refactorización | Refactoring | Cambiar la estructura del código sin cambiar su comportamiento observable. |
| Sobreingeniería | Overengineering | Complejidad (capas, patrones, abstracciones) que no resuelve un problema actual. |
| Sobreaplicación (de un principio) | Overapplication | Aplicar un principio donde su costo supera su beneficio. |
| Principio de responsabilidad única | Single Responsibility Principle (SRP) | Un módulo debería tener una sola razón (un actor) para cambiar. |
| Principio abierto/cerrado | Open/Closed Principle (OCP) | Extender comportamiento sin modificar código estable, cuando la variación es real. |
| Principio de sustitución de Liskov | Liskov Substitution Principle (LSP) | Un subtipo debe poder usarse donde se espera su base sin romper el contrato. |
| Segregación de interfaces | Interface Segregation Principle (ISP) | Los clientes no deberían depender de métodos que no usan. |
| Inversión de dependencias | Dependency Inversion Principle (DIP) | Las políticas de alto nivel no dependen de detalles volátiles; ambos dependen de abstracciones. |
| Inyección de dependencias | Dependency Injection (DI) | Proveer las dependencias de un objeto desde fuera, normalmente por constructor. |
| Tipo unión | Union type | Tipo cuyo valor es exactamente uno de un conjunto cerrado de tipos de caso (`union` en C# 15). |
| Tipo de caso | Case type | Cada uno de los tipos que componen una unión. |
| Jerarquía cerrada | Closed hierarchy | Jerarquía cuyos descendientes directos están restringidos al mismo ensamblado (`closed` en C# 15). |
| `switch` exhaustivo | Exhaustive switch | `switch` que cubre todos los casos posibles; el compilador avisa si falta alguno. |
| Descarte | Discard (`_`) | Patrón que coincide con cualquier valor; en un `switch` desactiva el aviso de casos faltantes. |
| Coincidencia de patrones | Pattern matching | Comprobar la forma o el tipo de un valor (`is`, `switch`). |
| Constructor primario | Primary constructor | Parámetros declarados junto al nombre del tipo (C# 12 para clases). |
| Expresión de colección | Collection expression | Sintaxis `[a, b, .. other]` para crear colecciones (C# 12). |
| Registro | Record | Tipo con igualdad por valor generada por el compilador. |
| Objeto de valor | Value object | Objeto definido por sus valores, no por su identidad (p. ej., `Money`). |
| Fallar rápido | Fail fast | Detectar errores lo antes posible (idealmente en compilación). |
| Inyección SQL | SQL injection | Vulnerabilidad al construir consultas concatenando entrada no confiable. |
| Cadena de suministro | Supply chain | Dependencias de terceros y su proceso de publicación; riesgo de paquetes maliciosos. |
| Paquete alucinado | Hallucinated package / slopsquatting | Paquete inexistente sugerido por un modelo y que un atacante puede registrar. |
| Test tautológico | Tautological test | Test que verifica el propio mock o la propia configuración, no el código de producción. |
| Pruebas de mutación | Mutation testing | Técnica que introduce cambios en el código para comprobar si los tests los detectan. |
| Cobertura de código | Code coverage | Porcentaje de código ejecutado por los tests; no mide la calidad de las aserciones. |
| Riesgo de regresión | Regression risk | Probabilidad de romper comportamiento existente con un cambio. |
| Condición (de evaluación) | Condition | Configuración comparada en una evaluación (sin skills, con skills, etc.). |
| Rúbrica | Rubric | Criterios de puntuación con anclas para cada nivel. |
| Evaluación ciega | Blind scoring | Puntuar sin saber de qué condición proviene el resultado. |
| Tokens | Tokens | Unidades de texto que procesa el modelo; aproximan costo y uso de contexto. |
| Ventana de contexto | Context window | Cantidad máxima de tokens que el modelo considera a la vez. |
