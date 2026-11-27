# OWASP Review Checklist

A practical review list organized by the **OWASP Top 10 (2021)** categories, which most tooling and
policies still reference. OWASP has since published a newer edition (2025) that reorders categories,
adds *Software Supply Chain Failures* and *Mishandling of Exceptional Conditions*, and folds SSRF into
broken access control. The checks below cover both; consult owasp.org for the current list when a
policy requires exact category names.

For deeper, testable requirements use the **OWASP Application Security Verification Standard
(ASVS)** — pick the level (L1 baseline, L2 most applications, L3 high assurance) that matches the
system's risk. Verify the ASVS version the organization has adopted.

Mark only what applies to the change under review. "N/A" is a valid answer.

## A01 Broken Access Control

- [ ] Endpoints require authentication by default; public ones are explicitly marked.
- [ ] Object-level checks on every read/update/delete by id (owner, tenant, role).
- [ ] Function-level checks for admin/privileged operations.
- [ ] No reliance on hidden UI, client-side checks or obscure URLs.
- [ ] CORS configured with explicit origins; no wildcard with credentials.
- [ ] Tests exist for "user A cannot access user B's resource".

## A02 Cryptographic Failures

- [ ] Sensitive data classified; encrypted in transit (TLS) and at rest where required.
- [ ] Vetted library APIs only; AEAD modes; no MD5/SHA-1/ECB for security purposes.
- [ ] Passwords hashed with Argon2id/scrypt/bcrypt/PBKDF2 via a library.
- [ ] Tokens from a CSPRNG; keys in a key vault, not in code or config files.

## A03 Injection (includes XSS)

- [ ] Parameterized queries / ORM APIs; no string-built SQL, NoSQL, LDAP or XPath.
- [ ] No shell invocation with interpolated input; argument arrays instead.
- [ ] Context-aware output encoding; raw-HTML escape hatches sanitized with a vetted library.
- [ ] No user input compiled as a template or expression.
- [ ] LLM features: prompts separate instructions from data; model output validated before use.

## A04 Insecure Design

- [ ] Threat model (even a lite STRIDE pass) for new features with trust boundaries.
- [ ] Business limits enforced server-side (quantities, rates, workflow order).
- [ ] Rate limiting / anti-automation on authentication, signup, expensive endpoints.

## A05 Security Misconfiguration

- [ ] Secure defaults; debug features, sample apps and verbose errors disabled in production.
- [ ] Security headers appropriate to the app (CSP, HSTS, X-Content-Type-Options, frame-ancestors).
- [ ] Least-privilege service accounts, database users, cloud roles.
- [ ] XML parsers with external entities (XXE) disabled.

## A06 Vulnerable and Outdated Components (supply chain)

- [ ] SCA scan run (`dotnet list package --vulnerable`, `npm audit`, `pip-audit`, `govulncheck`,
      OWASP Dependency-Check) and findings triaged.
- [ ] Lockfiles committed; new dependencies verified to exist, be maintained and be the intended
      package (slopsquatting/typosquatting).
- [ ] CI actions and base images pinned to versions or digests where policy requires it.

## A07 Identification and Authentication Failures

- [ ] Proven identity framework / provider; no custom session or token formats.
- [ ] Brute-force protection, MFA where required, secure password reset flow.
- [ ] Session ids rotated on login; cookies `Secure`, `HttpOnly`, appropriate `SameSite`.
- [ ] JWTs: algorithm pinned, signature, issuer, audience and expiry validated.

## A08 Software and Data Integrity Failures

- [ ] No unsafe deserialization of untrusted data into arbitrary types.
- [ ] Updates, plugins and artifacts verified (signatures, checksums, trusted sources).
- [ ] CI/CD pipeline protected: least-privilege tokens, protected branches, reviewed workflow changes.

## A09 Security Logging and Monitoring Failures

- [ ] Security events logged (auth failures, access denials, privilege changes).
- [ ] No secrets or unnecessary personal data in logs; log injection prevented.
- [ ] Logs reach a place where someone will see alerts.

## A10 Server-Side Request Forgery (SSRF)

- [ ] User-influenced outbound URLs allow-listed by scheme and host.
- [ ] Private, loopback, link-local and cloud metadata addresses blocked after DNS resolution.
- [ ] Redirects disabled or re-validated; timeouts and response size limits set.

## Exceptional conditions (emphasized in the 2025 edition)

- [ ] Errors fail closed (deny) rather than open.
- [ ] Exceptions are not swallowed silently; resources released on all paths.
- [ ] Error responses generic to the user; details logged with a correlation id.

## AI-assisted development

- [ ] No secrets or customer data in prompts or AI tool context.
- [ ] AI-suggested dependencies verified before install.
- [ ] AI-generated code reviewed with this checklist like any other code.
