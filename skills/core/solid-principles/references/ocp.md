# Open/Closed Principle (OCP)

## Intent

Software entities should be **open for extension and closed for modification**: adding a new
variant of a known kind of behavior should be possible by adding code, without editing stable,
tested code in many places. OCP is about **known axes of variation**, not about making everything
extensible.

## When to apply

- The same conditional on a type/kind appears in several places, and new kinds are added regularly.
- Variants are added by different teams or plug-ins, and editing the core is costly or risky.
- A stable, widely used module (library, framework, shared kernel) needs customization points.

## When not to apply

- There is one variant, or two that rarely change. A conditional is simpler.
- The set of cases is closed and the language offers exhaustive pattern matching: a single `switch`
  or `match` that the compiler checks is clearer than a hierarchy, and adding a case produces
  compile errors exactly where updates are needed.
- The "extension point" is speculative (YAGNI). Wait for the second or third real variant.
- Editing the code is cheap and safe (small codebase, good tests, single owner).

## Frequent violations

- Repeated `if (type == "A") … else if (type == "B")` blocks in multiple files.
- Adding a new payment method requires editing the checkout, the refund, the reporting and the
  validation code.
- Over-correction: plug-in architectures and strategy registries for two hard-coded cases.

## Incorrect example (repeated switches, frequently extended)

```python
def fee(payment):
    if payment.method == "card":   return payment.amount * 0.029
    elif payment.method == "bank": return 0.5
    # new methods arrive every quarter...

def refund(payment):
    if payment.method == "card":   ...
    elif payment.method == "bank": ...

def settlement_days(payment):
    if payment.method == "card":   return 2
    elif payment.method == "bank": return 3
```

Each new method edits three (or more) functions; forgetting one is a production bug.

## Correct example (when the axis is real)

```python
class CardPayment:
    def fee(self, amount): return amount * CARD_FEE_RATE
    def refund(self, payment): ...
    def settlement_days(self): return 2

class BankTransfer:
    def fee(self, amount): return BANK_FLAT_FEE
    def refund(self, payment): ...
    def settlement_days(self): return 3

PAYMENT_METHODS = {"card": CardPayment(), "bank": BankTransfer()}
```

## Correct example (when the set is closed — no hierarchy needed)

```csharp
public enum Shape { Circle, Square }

public static double Area(Shape shape, double size) => shape switch
{
    Shape.Circle => Math.PI * size * size,
    Shape.Square => size * size,
    _ => throw new ArgumentOutOfRangeException(nameof(shape))
};
```

A single, local switch over a closed set is fine. Prefer exhaustive matching where the language
supports it (e.g. discriminated unions in TypeScript with a `never` check).

## Trade-offs

- **Gain:** new variants are additive; less risk to existing behavior.
- **Cost:** behavior for one operation is spread across many types; harder to see all cases at once;
  adding a new *operation* now touches every variant (the expression problem).
- Choose the axis that changes more often: new variants → polymorphism; new operations → functions
  with a switch/match.

## Overengineering risks

- Strategy/registry/plug-in mechanisms for code with one or two stable cases.
- Configuration-driven behavior that nobody configures.
- Abstract base classes "for future subclasses".

## Review criteria

- Is there evidence (history, roadmap, multiple existing variants) that this axis varies?
- How many places must change to add the next variant? Are they easy to find (compiler help)?
- Did the change add an extension mechanism with only one user? If so, is it justified?
