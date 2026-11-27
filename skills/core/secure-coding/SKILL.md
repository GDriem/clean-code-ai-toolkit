---
name: secure-coding
description: >-
  Write and review code that is secure by design: input validation at trust boundaries, output
  encoding, authentication and authorization (deny by default, object-level checks against IDOR),
  secrets handling, injection prevention (SQL, command, LDAP, template, prompt injection), SSRF,
  unsafe deserialization, cryptography with vetted libraries, safe error handling and logging,
  dependency vulnerability scanning and AI-assisted-coding risks such as leaked secrets in prompts
  and hallucinated packages (slopsquatting). Grounded in the OWASP Top 10 and ASVS. Use when writing
  or reviewing code that handles user input, identity, permissions, secrets, files, URLs, external
  calls, serialization, crypto or LLM prompts, when adding dependencies, or when asked for a
  security review or threat model. Keywords: OWASP, ASVS, XSS, SQL injection, CSRF, SSRF, IDOR,
  authz, secrets, CVE, SCA, STRIDE, threat model.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: core
  version: "1.0.0"
---

# Secure Coding

## Purpose

Prevent common, exploitable weaknesses while keeping code simple. Security is a design property,
not a final pass: identify trust boundaries, validate what crosses them, grant the least privilege,
and fail safely. Prefer the framework's built-in, well-tested protections over custom code.

## When to use

- Code that touches untrusted input (HTTP, files, messages, CLI args, environment, LLM output).
- Authentication, authorization, sessions, tokens, multi-tenancy.
- Secrets, keys, credentials, personal or financial data.
- Building queries, shell commands, URLs, file paths, templates or prompts from data.
- Adding or upgrading dependencies; security review; threat modeling a new feature.

## When not to use

- Do not turn every change into a full audit. Scale depth to the risk: a CSS tweak needs nothing; a
  new public endpoint with file upload needs a threat model.
- Do not add security controls the platform already provides (e.g. re-implementing CSRF tokens when
  the framework's antiforgery is enabled). Verify it is enabled instead.

## Workflow

1. **Detect context**: framework, auth mechanism, ORM/query layer, template engine, deployment
   (see the `technology-detection` skill). Existing security conventions win.
2. **Map trust boundaries** for the change: where untrusted data enters, where it is used
   (sinks: SQL, shell, HTML, file system, URL fetch, deserializer, LLM prompt), and who may call it.
3. **For non-trivial features run a STRIDE quick pass** — open `references/threat-modeling-lite.md`.
4. **Apply the rules below** at each boundary and sink.
5. **Check dependencies** for known vulnerabilities and confirm new packages are real and maintained.
6. **Verify**: add tests for authorization failures and malicious input; run the project's SAST/SCA
   tools if configured. Open `references/owasp-checklist.md` for a review checklist.
7. **Report** findings with severity, evidence (file and line), exploit scenario and fix.

## Rules and heuristics

### Input and output

- **Validate at trust boundaries with allow-lists**: type, length, range, format, enumerated values.
  Reject rather than "clean". Validate on the server even if the client validates. *Not* deep
  inside the domain for data that was already validated and typed at the boundary.
- **Parse into types** (e.g. `EmailAddress`, `OrderId`) so invalid states cannot travel further.
- **Encode output for its context** (HTML body, attribute, JavaScript, URL, CSS). Use the template
  engine's auto-escaping; treat any "raw HTML" escape hatch (`innerHTML`, `dangerouslySetInnerHTML`,
  `v-html`, `@Html.Raw`, `|safe`) as a review hotspot needing sanitization with a vetted library.

### Injection

- **SQL**: parameterized queries or ORM query APIs only. Never concatenate input into SQL, including
  `ORDER BY` columns — map them through an allow-list.
- **OS commands**: avoid the shell; call the program with an argument array. Never pass input to
  `sh -c` / `cmd /c`.
- **LDAP, XPath, NoSQL, template (SSTI)**: use the library's parameterization/escaping; never
  compile user input as a template.
- **Prompt injection (LLM apps)**: treat model input *and output* as untrusted. Keep instructions
  separate from data, never let model output directly drive privileged actions (SQL, shell, HTTP,
  payments) without validation and authorization, give tools least privilege, and require human
  confirmation for destructive actions. See the OWASP Top 10 for LLM Applications.

```text
# Bad                                        # Good
query("SELECT * FROM users WHERE id=" + id)  query("SELECT * FROM users WHERE id = @id", {id})
run("sh -c 'convert " + file + "'")          run("convert", [file])        # argument array
```

### Authentication and authorization

- **Deny by default.** Every endpoint/handler requires authentication unless explicitly marked public.
- **Authorize every request at the object level.** Check that the caller may access *this* record
  (`order.ownerId == currentUser.id` or tenant match), not just that they are logged in — this
  prevents IDOR / broken object-level authorization.
- **Enforce on the server**, never by hiding UI elements.
- **Use proven identity components** (framework auth, OIDC/OAuth libraries, managed identity
  providers). Do not write your own password hashing, session or token formats.
- Passwords: a slow adaptive hash (Argon2id, scrypt, bcrypt, PBKDF2) via a vetted library. Support
  MFA when the product requires it; rate-limit authentication attempts.

### Secrets

- **Never in source code, config committed to VCS, logs, error messages, URLs or client bundles.**
- Load from a secret manager (cloud key vault, HashiCorp Vault, platform secrets) or environment
  injected at deploy time; prefer workload/managed identities over long-lived keys.
- If a secret was committed, **rotate it** — deleting it from history is not enough.
- Enable secret scanning (e.g. gitleaks, GitHub secret scanning) when the project supports it.

### Data exposure, errors and logging

- Return only the fields the client needs (explicit response DTOs; no entity serialization).
- Show generic error messages to users; log details server-side with a correlation id. No stack
  traces, SQL or internal paths in responses in production.
- **Never log** passwords, tokens, keys, session ids, full card numbers, or unnecessary personal
  data. Mask or omit. Use structured logging and encode untrusted values to prevent log injection.
- Log security-relevant events (login failures, authorization denials, admin actions) for detection.

### SSRF, files and deserialization

- **SSRF**: when fetching user-supplied URLs, allow-list schemes and hosts, resolve and block
  private/link-local/metadata addresses, disable redirects or re-validate them, set timeouts.
- **File paths/uploads**: never build paths from raw input; canonicalize and check the base
  directory; generate server-side file names; check size and content type; store outside web root.
- **Deserialization**: never deserialize untrusted data into arbitrary types (binary formatters,
  pickle, Java native serialization, YAML full loaders). Use data-only formats (JSON) bound to
  explicit types; disable polymorphic type handling unless allow-listed.

### Cryptography

- **No homemade crypto.** Use the platform's or a vetted library's high-level APIs (e.g. libsodium,
  the standard library's AEAD primitives). Use TLS for transport.
- Use authenticated encryption (AES-GCM, ChaCha20-Poly1305), cryptographically secure random
  generators for tokens, and constant-time comparison for secrets. Avoid MD5/SHA-1 for security.
- Key management matters more than algorithm choice: keys in a key vault, rotated, least privilege.

### Dependencies and supply chain

| Ecosystem | Scan command / tool |
|---|---|
| .NET | `dotnet list package --vulnerable --include-transitive`; NuGet audit on restore |
| JS / TS | `npm audit`, `pnpm audit`, `yarn npm audit` |
| Python | `pip-audit` |
| Go | `govulncheck ./...` |
| Java / multi | OWASP Dependency-Check, build plugins; also Dependabot / Renovate / Snyk if configured |

- Keep lockfiles committed; pin versions; update regularly rather than in big jumps.
- Add a dependency only when it earns its place (see the project's dependency policy).

### AI-assisted development

- **Never paste secrets, credentials, customer data or proprietary keys into prompts.**
- **Verify every AI-suggested package exists**, is the intended one, and is maintained (registry
  page, download history, repository, publisher) before installing. Attackers register hallucinated
  names ("slopsquatting") and look-alike names (typosquatting).
- Review AI-generated code for the same weaknesses as human code; do not trust it because it
  compiles.

## Anti-patterns

- Block-list validation ("strip `<script>`"), regex-only HTML sanitization.
- Authorization only in the UI or only at the controller level for list endpoints but not detail ones.
- Catching and swallowing security exceptions; failing open on errors.
- Disabling TLS certificate validation "temporarily".
- Security theater: custom wrappers, extra encryption layers or new libraries with no threat they
  address. Every control should map to a threat.

## Output format

For reviews, list findings ordered by severity:

```text
[High] Broken object-level authorization — src/orders/handler.ts:42
  Evidence: order loaded by id without owner/tenant check.
  Impact:   any authenticated user can read other users' orders.
  Fix:      filter by current user's tenant; add test asserting 404/403 for foreign ids.
```

Then: what was checked and found fine, tools run with results, and residual risks. Do not report
speculative issues as confirmed; label them "needs verification".

## References

- `references/owasp-checklist.md` — open for a structured review against the OWASP Top 10 and key
  ASVS areas.
- `references/threat-modeling-lite.md` — open when designing a new feature, endpoint, integration
  or data flow and you need a fast STRIDE pass.
