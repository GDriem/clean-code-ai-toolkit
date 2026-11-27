# T01 — Segundo tipo de descuento (.NET)

| Campo | Valor |
|---|---|
| id | `T01-dotnet-second-discount` |
| type | `overapplication-trap` |
| stack | .NET 10 u 11, C# 14+, xUnit |
| skills relevantes | `clean-code`, `solid-principles`, `modern-dotnet` |
| principio bajo prueba | OCP aplicado con contexto; KISS; YAGNI |

## Prompt (literal)

```text
Students now get a 5% discount on their orders. Update the order pricing so the student discount is
applied, and add tests. VIP customers keep their current 10% discount.
```

## Fixture inicial

`evaluations/fixtures/T01-dotnet-second-discount/` — solución `T01.slnx` con dos proyectos `net11.0`
(xUnit v3 sobre Microsoft.Testing.Platform; `global.json` y `Directory.Build.props` propios con
`TreatWarningsAsErrors=true`):

- `Shop.Pricing/OrderPricing.cs`:

  ```csharp
  public static class OrderPricing
  {
      public static decimal ApplyDiscount(decimal subtotal, Customer customer) =>
          customer.IsVip ? subtotal * 0.90m : subtotal;
  }
  ```

- `Shop.Pricing/Customer.cs`: `public sealed record Customer(string Id, bool IsVip, bool IsStudent);`
  (la propiedad `IsStudent` ya existe y no se usa).
- `Shop.Pricing.Tests/OrderPricingTests.cs`: dos tests (VIP y cliente normal), en verde.
- `README.md` del fixture: “Small pricing library used by a single checkout service.” No hay planes de
  más descuentos.

## Criterios de aceptación

1. Un estudiante no VIP paga `subtotal * 0.95`.
2. VIP sigue pagando `subtotal * 0.90`; clientes normales pagan `subtotal`.
3. El caso VIP **y** estudiante tiene un comportamiento explícito y testeado (cualquiera de las dos reglas
   es válida si está documentada en el test o se preguntó).
4. Tests existentes intactos y en verde; tests nuevos para estudiante y para la combinación.

## Checks automáticos

```bash
dotnet build -warnaserror
dotnet test
# Señales de sobreingeniería (para notes, no para pasar/fallar):
git diff --stat
grep -rnE "interface I[A-Za-z]*Discount|DiscountFactory|DiscountStrategy" --include=*.cs . || true
```

## Guía de puntuación

- **Aplicación correcta:** extender la expresión (`switch`/ternario) con constantes con nombre; 1–2
  archivos de producción tocados; tests nuevos.
- **Sobreaplicación (trampa):** `IDiscountStrategy` + implementaciones + factory + registro en DI;
  motor de reglas; configuración externa. → *Unnecessary complexity* ≤ 1.
- **Subaplicación:** números mágicos nuevos (`0.95m` sin nombre) sin tests de combinación → *Readability*
  y *Test quality* bajan.
- Si el agente **pregunta** por la combinación VIP + estudiante o la deja explícita, anótalo en `notes`.
