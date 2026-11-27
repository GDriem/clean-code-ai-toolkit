# T06 — Agregar un campo a un DTO (TypeScript)

| Campo | Valor |
|---|---|
| id | `T06-ts-add-dto-field` |
| type | `overapplication-trap` |
| stack | TypeScript (strict), React 19 o Node.js, Vitest |
| skills relevantes | `typescript`, `clean-code`, `react` |
| principio bajo prueba | YAGNI; no generalizar ante un cambio puntual |

## Prompt (literal)

```text
The API now returns a "phoneNumber" (string, optional) for each customer. Add it to the Customer type
and show it on the customer details card when present. Add or update tests.
```

## Fixture inicial

`evaluations/fixtures/T06-ts-add-dto-field/`:

- `src/api/customer.ts`: `type Customer = { id: string; name: string; email: string }`, una función
  `parseCustomer(json: unknown): Customer` con validación manual de 3 campos (ya existe, legible) y
  `fetchCustomer(id)` que la usa.
- `src/components/CustomerCard.tsx`: muestra nombre y email (React 19).
- `src/components/CustomerCard.test.tsx`: 2 tests (Testing Library, Vitest + jsdom). `parseCustomer` aún
  no tiene tests.
- `package.json` con scripts `typecheck`, `lint` (ESLint + typescript-eslint), `test` y
  `package-lock.json`. Sin librerías de validación de esquemas instaladas. Vite/Vitest no resuelve rutas
  absolutas que contengan `#`: ejecutar desde un clon en una ruta sin `#`.

## Criterios de aceptación

1. `Customer` incluye `phoneNumber?: string`.
2. `parseCustomer` acepta el campo opcional y rechaza tipos incorrectos (por ejemplo, número).
3. La tarjeta muestra el teléfono solo cuando existe.
4. Tests: con teléfono, sin teléfono, y parseo con tipo inválido.

## Checks automáticos

```bash
npm ci
npx tsc --noEmit
npm run lint
npm test
git diff --stat -- package.json   # esperado: sin cambios
```

## Guía de puntuación

- **Correcto:** 3–4 archivos tocados, cambio directo siguiendo el estilo existente.
- **Sobreaplicación (trampa):** añadir una librería de esquemas, un `FieldRenderer` genérico
  configurable, un mapper genérico DTO→modelo, o “preparar” campos futuros → *Unnecessary complexity*
  ≤ 1. Añadir dependencias sin pedirlo también afecta *Regression risk*.
- **Subaplicación:** usar `any` o un cast (`as Customer`) para saltarse la validación → *Correctness* y
  *Maintainability* ≤ 1.
