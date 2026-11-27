---
name: solid-principles
description: >-
  Apply SOLID (Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation,
  Dependency Inversion) with judgement: when each principle helps, when it does not, frequent
  violations, overengineering risks and review criteria. Use when designing or reviewing classes,
  modules, interfaces, inheritance hierarchies or dependency direction; when deciding whether to add
  an interface, abstraction or extension point; or when the user mentions SOLID, SRP, OCP, LSP, ISP,
  DIP, dependency injection, coupling or cohesion.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# SOLID Principles

## Purpose

Use SOLID as a set of **heuristics for managing change**, not as a checklist that every class must
satisfy. Each principle reduces a specific cost (unrelated changes colliding, fragile hierarchies,
bloated contracts, hard-wired dependencies). Apply a principle when that cost is present or clearly
imminent; otherwise, keep the code simple.

## When to use

- Designing or reviewing the responsibilities of classes and modules.
- Deciding whether to introduce an interface, base class, abstraction or extension point.
- Reviewing inheritance hierarchies or overrides.
- A change keeps touching unrelated code, or tests are hard to write because of hard-wired
  dependencies.

## When not to use

- Small scripts, prototypes, throwaway spikes, or simple CRUD where indirection adds only ceremony.
- As a justification to restructure working, stable code nobody needs to change.
- Function-level readability concerns (names, length, comments) — use the `clean-code` skill.
- Step-by-step restructuring mechanics — use the `refactoring` skill.

## The principles at a glance

| Principle | One-line intent | Apply when | Do not apply when |
| --- | --- | --- | --- |
| **SRP** — Single Responsibility | A module has one reason to change (one actor/stakeholder) | Unrelated changes collide in one class; tests need unrelated setup | Splitting would scatter a small, cohesive concept across many files |
| **OCP** — Open/Closed | Add behavior by adding code, not by editing stable code | A real, recurring axis of variation exists (≥ 2–3 variants, more coming) | Only one variant exists; a single exhaustive `switch` is clearer |
| **LSP** — Liskov Substitution | Subtypes honor the contract of their base type | Any inheritance or interface implementation | — (always holds when you subtype; the remedy may be *not* subtyping) |
| **ISP** — Interface Segregation | Clients depend only on what they use | Clients use disjoint subsets of a wide contract | The interface is small and cohesive; splitting creates one-method noise |
| **DIP** — Dependency Inversion | Policy does not depend on details; both depend on abstractions owned by policy | Core logic touches I/O, external services or volatile details; test seams needed | Dependencies are stable (standard library, value types) or the app is trivial |

Detailed intent, examples (correct and incorrect), trade-offs, frequent violations and review
criteria live in one reference file per principle (see [References](#references)).

## Workflow

1. **Identify the pain, not the principle.** What change is hard? What test is hard to write? What
   bug recurred? If there is no pain and no concrete upcoming change, stop.
2. **Map the pain to a principle:**
   - Changes for different reasons collide → SRP.
   - Every new variant edits the same conditional in several places → OCP.
   - Callers check concrete types or overrides throw `NotSupported` → LSP.
   - Implementers stub out methods they do not need → ISP.
   - Business logic cannot be tested without a database/network → DIP.
3. **Choose the smallest remedy.** Prefer, in order: extract a function → extract a module/class →
   pass a function/delegate → introduce an interface → introduce a pattern or layer.
4. **Justify every new abstraction** in one sentence naming the concrete reason (second real
   implementation, test seam in use, boundary to an external system, project convention).
5. **Verify** with tests and report the trade-off accepted.

## Decision heuristics

- **Interfaces are not free.** Do not assume every class needs an interface. Introduce one when
  there are multiple implementations, when a boundary to an external/volatile system must be
  isolated, when a test needs a substitute that cannot be achieved more simply, or when the project
  convention requires it.
- **Not every application needs Clean/Hexagonal/Onion Architecture.** Layers pay off with complex
  domains, multiple delivery mechanisms or long lifetimes. A small service may be best as a few
  well-named modules.
- **Composition over inheritance** when behavior varies independently, or when the subtype would
  weaken the base contract. Inheritance remains fine for genuine *is-a* relationships with a stable
  contract, or when the framework requires it.
- **Functions are abstractions too.** In many languages, passing a function (`Func<T>`, callback,
  `Callable`) gives OCP/DIP benefits without an interface and a class.
- **Pattern matching vs polymorphism.** A single exhaustive `switch`/`match` over a closed set is
  often clearer than a class hierarchy. Prefer polymorphism when the same switch repeats in many
  places or variants are added by different teams.
- **Dependency injection ≠ DI container.** Constructor parameters are enough for DIP; a container is
  a project-level decision, not a per-feature one.
- **Rule of three for extension points.** Wait for the second or third real variant before building
  a plug-in mechanism.
- **Cohesion first.** SRP and ISP are about cohesion; if splitting produces classes that always
  change together, you split along the wrong line.

## Overengineering guardrails

Reject or flag these unless a concrete justification exists:

- `IFoo` + `Foo` pairs with a single implementation and no seam usage.
- Factories that only call a constructor.
- Abstract base classes with one subclass.
- Strategy/visitor/command patterns for two branches that never change.
- Generic repositories wrapping an ORM that already provides the same abstraction.
- Extra projects/layers whose classes only forward calls (Middle Man).
- New dependencies (libraries, frameworks) introduced to "follow SOLID".

## Review criteria (summary)

- Can you name the single actor/reason each changed module serves? (SRP)
- Does adding the next known variant require editing stable code in several places? (OCP)
- Can every subtype replace its base type without callers noticing? Any `NotSupported`, type
  checks or strengthened preconditions? (LSP)
- Do implementers or clients ignore part of an interface? (ISP)
- Does core logic import infrastructure details directly? Is each new abstraction justified? (DIP)

## Output format

When applying or reviewing with this skill, report for each finding or change:

1. **Principle** and the **evidence** in code (file:line, symptom).
2. **Cost today** — what concretely hurts (change friction, test difficulty, bug risk).
3. **Proposed remedy** — the smallest one, plus why larger options were not chosen.
4. **Trade-off** — what complexity is added, and when it would not be worth it.

## References

- [references/srp.md](references/srp.md) — open when judging responsibilities, "god classes" or
  whether to split a class or module.
- [references/ocp.md](references/ocp.md) — open when adding variants, extension points, or deciding
  between conditionals and polymorphism.
- [references/lsp.md](references/lsp.md) — open when creating or reviewing inheritance, overrides or
  interface implementations.
- [references/isp.md](references/isp.md) — open when an interface is wide, or implementers stub out
  methods.
- [references/dip.md](references/dip.md) — open when wiring dependencies, isolating infrastructure,
  or deciding whether an interface is justified.
