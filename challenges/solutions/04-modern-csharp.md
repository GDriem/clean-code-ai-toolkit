# 04 — C# moderno · Soluciones

> No proyectar este archivo durante la votación.

---

## MC-01 — Primary constructors

**Respuesta recomendada:** **B**

**Explicación:** En clases y structs (C# 12), los parámetros de un primary constructor **no** son campos
`readonly`: el compilador los captura y es legal reasignarlos (`repository = null!;`). Para servicios
inyectados esto rara vez es un problema real, pero si quieres que el compilador garantice que no se
reasignan, declara un campo explícito:

```csharp
public sealed class OrderService(IOrderRepository repository)
{
    private readonly IOrderRepository _repository = repository;
}
```

En `record`, en cambio, los parámetros posicionales generan propiedades públicas.

**Principio relacionado:** Conocer la semántica real de las features del lenguaje; inmutabilidad por
defecto cuando sea barata.

**Trade-offs:** El campo explícito agrega una línea por dependencia y el riesgo de usar por error el
parámetro en lugar del campo (hay analizadores que lo detectan).

**Contextos donde otra respuesta puede ser válida:** Ninguna de las otras opciones es correcta
técnicamente. La discusión válida es *si vale la pena* el campo `readonly`: muchos equipos aceptan la
captura directa en servicios pequeños.

---

## MC-02 — Collection expressions

**Respuesta recomendada:** **B**

**Explicación:** Las *collection expressions* (C# 12) usan `[...]` para crear colecciones y `..` como
**spread** para incluir los elementos de otra colección. `[]` crea una colección vacía del tipo destino.

**Principio relacionado:** Expresividad y concisión del lenguaje moderno.

**Trade-offs:** El tipo concreto creado lo determina el tipo destino (`int[]`, `List<string>`,
`Span<int>`, …); por eso el ejemplo declara el tipo explícitamente. En bucles calientes, conviene saber
qué colección se materializa.

**Contextos donde otra respuesta puede ser válida:** Ninguna. **C** confunde `..` de spread con el
operador de rango `first[1..3]`, que es otra feature (C# 8).

---

## MC-03 — Igualdad en records

**Respuesta recomendada:** **B**

**Explicación:** Los `record` generan igualdad por valor (`Equals`, `GetHashCode`, `==`, `!=`) basada en
sus miembros. Son ideales para *value objects* como `Money`.

**Principio relacionado:** Value objects; modelar conceptos del dominio con tipos.

**Trade-offs:** La igualdad es **superficial**: si un record contiene una `List<T>`, compara la referencia
de la lista, no su contenido. Para colecciones, define tu propia igualdad o usa tipos inmutables y
compáralos explícitamente.

**Contextos donde otra respuesta puede ser válida:** **D** tiene algo de verdad: puedes redefinir
`Equals` en un record (y entonces debes mantener coherente `GetHashCode`), pero sin hacerlo el
resultado es `True`.

---

## MC-04 — Miembros `required`

**Respuesta recomendada:** **B**

**Explicación:** Desde C# 11, `required` obliga a inicializar el miembro en el inicializador de objeto
(error CS9035). Convierte un posible `null` en tiempo de ejecución en un error de compilación, lo que
es mejor que un comentario o una validación tardía.

**Principio relacionado:** Contratos explícitos; *fail fast* en el momento más temprano posible.

**Trade-offs:** `required` protege la construcción **en código**. Si el objeto llega por deserialización,
`System.Text.Json` (desde .NET 7) respeta `required` y lanza una excepción si falta la propiedad: sigues
necesitando manejar ese error en el borde de la API. Además, `required` no valida el contenido
(un `Email` vacío sigue siendo válido para el compilador).

**Contextos donde otra respuesta puede ser válida:** **C** describe lo que pasa al **deserializar** JSON
sin `email`, no al construir en código.
