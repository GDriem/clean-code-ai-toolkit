# Naming Guide

Names are the cheapest documentation and the most frequently read. Use this guide when choosing or
reviewing names. Project conventions and linters always take precedence.

## Contents

- Principles
- By kind of element
- Ecosystem casing conventions
- Naming smells and fixes
- When not to rename

## Principles

1. **Reveal intent.** A name answers *why it exists, what it does, how it is used*.
   `int d; // elapsed days` → `elapsedDays`.
2. **Use the domain's vocabulary** (ubiquitous language). If the business says "policyholder", do not
   call it `user` in the insurance module.
3. **One word per concept.** Pick `fetch` *or* `get` *or* `load` for the same kind of operation and
   keep it across the codebase.
4. **Different concepts get different words.** Do not reuse `add` for both "append to collection" and
   "sum two amounts".
5. **Scope determines length.** Short names in tiny scopes (`i`, `x` in a lambda); descriptive names
   for fields, public members and module-level values.
6. **Pronounceable and searchable.** `generationTimestamp`, not `genymdhms`. Avoid single letters
   outside very small scopes, because they cannot be searched.
7. **No noise words.** `ProductInfo`, `ProductData`, `TheProduct` are indistinguishable from `Product`.
8. **No misleading names.** `accountList` that is a set or a map; `isValid()` that also saves.
9. **Units in the name when the type does not carry them:** `timeoutSeconds`, `distanceKm`,
   `priceCents` — or better, a type that carries the unit.

## By kind of element

| Element | Guideline | Example |
| --- | --- | --- |
| Variable / field | Noun phrase describing the content | `pendingOrders`, `retryCount` |
| Boolean | Predicate: `is`/`has`/`can`/`should` | `isExpired`, `hasAccess` |
| Function / method | Verb phrase describing the effect or result | `calculateTax`, `sendInvoice` |
| Query function | Name the returned value; no side effects | `totalAmount()`, `findById()` |
| Type / class | Noun of a domain or technical concept | `Invoice`, `RetryPolicy` |
| Interface | Capability or role; follow ecosystem prefix rules | `IPaymentGateway` (C#), `PaymentGateway` (TS) |
| Collection | Plural noun | `customers`, `lineItems` |
| Constant | Domain meaning, not value | `MAX_UPLOAD_BYTES`, not `TEN_MEGABYTES` |
| Event | Past tense fact | `OrderPlaced`, `PaymentFailed` |
| Command / handler | Imperative | `PlaceOrder`, `CancelSubscription` |
| Test | Behavior and condition | `rejects_order_when_stock_is_insufficient` |

Avoid vague suffixes (`Manager`, `Helper`, `Util`, `Processor`, `Handler`) unless the project uses
them with a precise meaning. They often hide a class with several responsibilities.

## Ecosystem casing conventions

Verify against the project's linter/formatter configuration; these are common defaults.

| Ecosystem | Types | Methods/functions | Locals/params | Constants | Private fields |
| --- | --- | --- | --- | --- | --- |
| C# / .NET | `PascalCase` | `PascalCase` | `camelCase` | `PascalCase` | `_camelCase` (common) |
| TypeScript / JavaScript | `PascalCase` | `camelCase` | `camelCase` | `UPPER_SNAKE` or `camelCase` | `#field` or `camelCase` |
| Python (PEP 8) | `PascalCase` | `snake_case` | `snake_case` | `UPPER_SNAKE` | `_snake_case` |
| Java / Kotlin | `PascalCase` | `camelCase` | `camelCase` | `UPPER_SNAKE` | `camelCase` |
| Go | `PascalCase` (exported) / `camelCase` | same rule | `camelCase` | same rule | unexported `camelCase` |

Consistency with the surrounding code outweighs the table: in a codebase that deviates, follow the
codebase and mention the deviation only if it causes real problems.

## Naming smells and fixes

| Smell | Example | Fix |
| --- | --- | --- |
| Abbreviation | `cstmrAddr` | `customerAddress` |
| Type encoding | `strName`, `lstItems` | `name`, `items` |
| Generic | `data`, `info`, `temp`, `obj`, `result` (in large scope) | name the content |
| Numbered | `order1`, `order2` | `originalOrder`, `amendedOrder` |
| Negated boolean | `isNotEnabled` | `isEnabled` and invert usage |
| Lying name | `getUser()` that creates one if missing | `getOrCreateUser()` |
| Side effect hidden | `checkPassword()` that also starts a session | split, or name both effects |
| Inconsistent verbs | `fetchX`, `getY`, `retrieveZ` | align to the project's verb |

## When not to rename

- Public APIs, serialized contracts, database columns, configuration keys or message schemas — a
  rename is a breaking change. Use deprecation and migration instead, and only with authorization.
- Names that mirror an external system (third-party API fields, standards terminology).
- Mass renames outside the area you are touching — propose them separately (scoped Boy Scout Rule).
- When the "better" name is only a personal preference with no gain in clarity.

## Example

```python
# Before
def calc(l, f):
    t = 0
    for x in l:
        if x[2]:
            t += x[1] * f
    return t

# After
def total_taxable_amount(line_items, tax_rate):
    return sum(item.price * tax_rate for item in line_items if item.is_taxable)
```

```csharp
// Before
public decimal Calc(List<Item> l, decimal f) { /* ... */ }

// After
public decimal TotalTaxableAmount(IEnumerable<LineItem> lineItems, decimal taxRate) =>
    lineItems.Where(item => item.IsTaxable).Sum(item => item.Price * taxRate);
```
