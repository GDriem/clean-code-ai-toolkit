---
name: java
description: >-
  Idiomatic modern Java guidance: records, sealed interfaces, pattern matching for switch, virtual
  threads, Optional and streams used with restraint, exceptions, immutability, package-by-feature,
  and quality gates (Maven/Gradle, Spotless/google-java-format, Checkstyle/PMD/SpotBugs/Error Prone,
  JUnit 5, AssertJ, Mockito, OWASP Dependency-Check). Version-aware for Java 8/11/17/21/25 LTS. Use
  when a project has pom.xml, build.gradle(.kts) or .java files, including Spring Boot, Quarkus or
  Micronaut. Complements backend, testing and secure-coding.
license: MIT
metadata:
  toolkit: clean-code-ai-toolkit
  category: technologies
  version: "1.0.0"
---

# Java

## Purpose

Help the agent write contemporary Java: use the language features available in the project's
Java release to remove boilerplate (records, sealed types, pattern matching), keep classes small
and immutable where practical, and avoid the ceremonial layering that gave "enterprise Java" its
reputation. General design rules are in `clean-code` and `solid-principles`.

## When to use / When not to use

Use when `pom.xml`, `build.gradle`/`build.gradle.kts`, `.java` files, `mvnw`/`gradlew`,
`.sdkmanrc`, `.java-version` or `src/main/java` exist.

Do not use for Kotlin or Scala sources (different idioms), though JVM build and tooling notes
still apply.

## Workflow

1. Determine the Java release: `maven.compiler.release`/`<release>` in `pom.xml`,
   `java { toolchain { languageVersion = … } }` or `sourceCompatibility` in Gradle, CI images. The
   **language level**, not the JDK installed locally, decides which features are allowed.
2. Identify the framework (Spring Boot, Quarkus, Micronaut, Jakarta EE, none) and its version —
   e.g. Spring Boot 3 requires Java 17+ and uses `jakarta.*` packages.
3. Read existing conventions: Lombok or not, null-handling annotations, test libraries, package
   layout.
4. Use the build wrapper (`./mvnw`, `./gradlew`), never a globally installed tool.
5. Run build, static analysis and tests.

## Version-sensitive guidance

Only use features at or below the configured release. Preview features need `--enable-preview` and
are not for production unless the team opts in. Verify uncertain items in the JEP list / OpenJDK
release notes.

- **8**: lambdas, streams, `Optional`, `java.time`.
- **11 (LTS)**: `var` for locals (10), `HttpClient`, `String` helpers (`isBlank`, `strip`, `lines`).
- **17 (LTS)**: records, sealed classes/interfaces, pattern matching for `instanceof`, switch
  expressions, text blocks, helpful NullPointerExceptions.
- **21 (LTS)**: pattern matching for `switch` and record patterns (final), virtual threads (final),
  sequenced collections (`getFirst`, `reversed`). Structured concurrency and scoped values were
  preview here.
- **25 (LTS)**: further finalised features (e.g. scoped values, flexible constructor bodies, compact
  source files/instance `main`, module import declarations). Check the JEP status for each before
  use; some features remain in preview.
- **Virtual threads**: earlier releases could pin carrier threads inside `synchronized` blocks
  doing blocking I/O; later JDKs addressed this — verify for the project's JDK and prefer
  `ReentrantLock` where pinning matters on older versions. Don't pool virtual threads.

## Idioms and conventions

- **Records for data carriers** (DTOs, value objects, events) with validation in the compact
  constructor. Don't use records for JPA entities (they need mutability and no-arg constructors).
- **Sealed interfaces + records + `switch` pattern matching** (21+) model closed alternatives
  (results, commands, events) with compiler-checked exhaustiveness — instead of visitor
  boilerplate or `instanceof` chains.
- **Interfaces when there are (or will soon be) multiple implementations**, or at a real boundary
  (ports to external systems). Do not create `FooService` + `FooServiceImpl` for every class;
  Spring and Mockito work fine with concrete classes.
- **Immutability**: `final` fields, constructor injection, `List.of`/`Map.of`/`copyOf`,
  unmodifiable return values. Avoid setters unless a framework requires them.
- **Null handling**: return `Optional<T>` from lookups that may find nothing; never use `Optional`
  for fields, parameters or collections (return empty collections). Use the project's nullness
  annotations (JSpecify, etc.) if present.
- **Exceptions**: unchecked exceptions for programming errors and most domain failures in
  frameworks like Spring; checked exceptions only where callers can realistically recover. Never
  catch `Exception`/`Throwable` to swallow it; preserve the cause. Use try-with-resources.
- **Streams** for clear pipelines (`filter → map → toList()`); plain loops when they are clearer, need
  early exit, or have side effects. No streams nested three deep.
- **`var`** when the type is obvious from the right-hand side; spell it out otherwise.
- **Naming**: `PascalCase` types, `camelCase` members, `UPPER_SNAKE_CASE` constants, lowercase
  reversed-domain packages. Avoid `Manager`, `Helper`, `Util` grab-bags and `AbstractBaseFactory`
  names.
- **Packages by feature** (`order`, `billing`) with package-private visibility for internals, rather
  than global `controller/service/repository` layers — follow the project if it already layers.
- **Concurrency**: `ExecutorService` in try-with-resources (it is `AutoCloseable` since 19),
  `CompletableFuture` for async composition, virtual threads (21+) for blocking I/O-heavy workloads.
- **Lombok**: follow the project. With records available, new value types rarely need it.
- **Logging**: SLF4J with parameterised messages (`log.info("id={}", id)`); never log secrets.

## Quality gates

- Build: `./mvnw verify` or `./gradlew build` (compiles with `-Xlint` warnings if configured).
- Format: Spotless with google-java-format or Palantir format, or the project's formatter.
- Static analysis: Checkstyle, PMD, SpotBugs, Error Prone (+ NullAway), SonarQube — as configured.
- Tests: JUnit 5 (Jupiter), AssertJ, Mockito; Testcontainers for integration; JaCoCo for coverage;
  ArchUnit for architecture rules if present.
- Security: OWASP Dependency-Check, Snyk, GitHub dependency review, or `mvn versions`/Gradle
  dependency updates; keep the JDK patch level current.

## Anti-patterns (including typical AI-generated code)

- `Interface` + `Impl` + `Factory` + `AbstractBase` for a single implementation.
- Anemic getter/setter POJOs with logic spread across "service" classes, when a record or a small
  rich object would do.
- `Optional.get()` without a check; `Optional` as field/parameter; returning `null` collections.
- Catching `Exception` and returning `null`/`false`; `e.printStackTrace()`.
- Field injection (`@Autowired` on fields) instead of constructor injection.
- Overuse of streams with side effects (`forEach` mutating outside state), or `parallelStream()`
  without measurement.
- Using records, `switch` patterns or virtual threads in a project compiled for an older release.
- Static mutable state, `synchronized` everywhere "to be safe".
- String-concatenated SQL/JPQL; disabling TLS verification; deserialising untrusted data with Java
  serialisation (see `secure-coding`).

## Principle mapping

| Principle | Idiomatic Java expression | When not to push it |
|---|---|---|
| SRP | Small classes, package-by-feature | Do not split a cohesive class into micro-classes. |
| OCP | Sealed hierarchies with exhaustive `switch` (closed sets); interfaces + DI (open sets) | Plain conditionals for two stable cases. |
| LSP | Implementations honour interface contracts; prefer composition over inheritance | — |
| ISP | Small functional interfaces (`Function`, custom `@FunctionalInterface`) | Don't split cohesive APIs. |
| DIP | Constructor injection; interfaces at real boundaries | Not for every internal class. |
| DRY | Shared domain types, records | Duplicated mapping code across bounded contexts may be intentional. |

## Output format

Report: Java release level and framework detected, modern features used (and confirmed available),
files changed, and results of build, static analysis and tests.
