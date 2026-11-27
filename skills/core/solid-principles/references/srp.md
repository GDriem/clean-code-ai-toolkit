# Single Responsibility Principle (SRP)

## Intent

A module should have **one reason to change** — more precisely, it should be responsible to one
actor (a stakeholder or group whose requests drive changes). SRP is about **cohesion of change**,
not about "doing one thing" at the function level (that is a `clean-code` concern).

## When to apply

- One class changes for unrelated reasons (tax rules, PDF layout and database schema all live in
  `InvoiceService`).
- Different teams or stakeholders edit the same file for different purposes; merge conflicts repeat.
- Unit tests need setup for concerns unrelated to what they test.
- Business rules are entangled with I/O, formatting or transport details.

## When not to apply

- The class is small and all its parts change together. Splitting would scatter one concept.
- A "reason to change" is hypothetical. Do not split on imagined future actors.
- Splitting would create classes that always need each other and always change together (wrong
  seam), or Middle Man classes that only forward.
- Scripts, prototypes, simple data-transfer objects.

## Frequent violations

- "Manager"/"Service"/"Helper" classes that accumulate unrelated methods.
- Domain objects that save themselves, render themselves and send emails.
- Controllers/handlers containing business rules, SQL and response formatting.
- Utility modules with unrelated static functions.

## Incorrect example

```csharp
public class InvoiceService
{
    public decimal CalculateTotal(Invoice invoice) { /* tax + discount rules (Finance) */ }
    public byte[] RenderPdf(Invoice invoice)       { /* layout, fonts (Design/Legal) */ }
    public void Save(Invoice invoice)              { /* SQL (Persistence) */ }
    public void EmailToCustomer(Invoice invoice)   { /* SMTP (Operations) */ }
}
```

Four actors; a font change and a tax change edit and redeploy the same class, and testing the tax
rule requires constructing SQL and SMTP dependencies.

## Correct example

```typescript
// Pure business rule: changes only when Finance changes the rules.
export function invoiceTotal(invoice: Invoice, taxRate: number): Money { /* ... */ }

// Presentation: changes when the document format changes.
export function renderInvoicePdf(invoice: Invoice, total: Money): Uint8Array { /* ... */ }

// Orchestration at the edge: wires the steps, owns I/O.
export async function issueInvoice(id: InvoiceId, deps: { repo: InvoiceRepo; mailer: Mailer }) {
  const invoice = await deps.repo.get(id);
  const total = invoiceTotal(invoice, invoice.taxRate);
  await deps.mailer.send(invoice.customerEmail, renderInvoicePdf(invoice, total));
}
```

Note: the split uses plain functions and modules; no interfaces or layers were required.

## Trade-offs

- **Gain:** isolated changes, simpler tests, clearer ownership.
- **Cost:** more files and indirection; the reader must navigate to see the whole flow.
- Balance by keeping an orchestrating function that reads top-down and shows the flow.

## Overengineering risks

- One-method classes everywhere ("class per verb") that make the flow impossible to follow.
- Splitting by technical layer by default (Controller → Service → Manager → Repository → DAO) when
  most layers just forward calls.
- Treating SRP as "a class may have only one method".

## Review criteria

- Can you name the single actor or reason to change for this module in one sentence?
- Do different parts of the class change at different times in history (check version control)?
- Would a change requested by one stakeholder risk breaking behavior another stakeholder relies on?
- If split was proposed: do the resulting parts change independently, or always together?
