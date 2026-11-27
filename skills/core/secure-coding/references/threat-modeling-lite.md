# Threat Modeling Lite (STRIDE Quick Pass)

A 15–30 minute exercise for a feature, endpoint or integration. The goal is a short list of concrete
threats and mitigations, not a document. Scale up (full data-flow diagrams, formal review) only for
high-risk systems: payments, identity, health data, multi-tenant platforms.

## Step 1 — Sketch the flow

Answer four questions in a few lines:

1. **What are we building?** Components, data stores, external services.
2. **Where are the trust boundaries?** Browser ↔ API, API ↔ database, service ↔ third party,
   tenant ↔ tenant, app ↔ LLM.
3. **What data crosses them?** Classify: public, internal, personal, secret, financial.
4. **Who are the actors?** Anonymous user, authenticated user, admin, other services, attackers.

```text
[Browser] --HTTPS--> [API] --SQL--> [DB]
                       |--HTTPS--> [Payment provider]
                       |--prompt--> [LLM]        <- trust boundary on every arrow
```

## Step 2 — Walk STRIDE across each boundary

| Threat | Question | Typical mitigations |
|---|---|---|
| **S**poofing | Can someone pretend to be another user or service? | Strong authentication, verified tokens (issuer, audience, expiry), mTLS/managed identity between services |
| **T**ampering | Can data be modified in transit or at rest, or can input alter behavior? | TLS, input validation, parameterized queries, signatures/checksums, integrity constraints |
| **R**epudiation | Could someone deny an action we cannot prove? | Audit logs for sensitive actions with actor, time, target; tamper-resistant log storage |
| **I**nformation disclosure | Can data leak to the wrong party? | Object-level authorization, minimal response fields, encryption, generic errors, no secrets in logs |
| **D**enial of service | Can someone exhaust resources? | Rate limits, timeouts, pagination limits, payload size limits, bounded queues |
| **E**levation of privilege | Can someone gain rights they should not have? | Deny by default, least privilege, server-side role checks, no mass assignment, tool permissions for LLM agents |

Add for LLM features: prompt injection via retrieved content, data exfiltration through model
output, excessive agency of tools.

## Step 3 — Record and decide

Keep a short table in the PR description, design doc or ADR:

| # | Threat | Boundary | Likelihood | Impact | Mitigation | Status |
|---|---|---|---|---|---|---|
| 1 | User reads another tenant's invoices by changing id | Browser → API | High | High | Tenant filter in repository + test | Done |
| 2 | Webhook spoofed by attacker | Provider → API | Medium | High | Verify provider signature | To do |
| 3 | Large export exhausts memory | Browser → API | Medium | Medium | Stream results, cap rows | Accepted risk (internal only) |

- Accepting a risk is a valid decision when it is explicit, owned and recorded.
- Each mitigation should map to a test, configuration or code change you can point to.

## When not to do this

- Pure refactors with no change to boundaries, data or permissions.
- Cosmetic UI changes.
- Re-modeling an unchanged flow already covered by a recent model — update the existing one instead.
