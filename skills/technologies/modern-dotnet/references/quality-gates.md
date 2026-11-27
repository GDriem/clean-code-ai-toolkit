# .NET quality gates

Open this file when setting up or reviewing build-time quality: `.editorconfig`, analyzers,
warning policy, shared MSBuild props, package management and formatting. Introduce gates
**proportionally**: a legacy codebase with 3,000 warnings needs a ratchet, not a big-bang
`TreatWarningsAsErrors`.

## 1. Directory.Build.props

Centralize settings shared by all projects in the repository root:

```xml
<Project>
  <PropertyGroup>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <AnalysisLevel>latest-recommended</AnalysisLevel>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
    <TreatWarningsAsErrors Condition="'$(ContinuousIntegrationBuild)' == 'true'">true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

- Do not set `TargetFramework` or `LangVersion` here unless the repository already does; changing
  them is an upgrade decision for humans.
- Keep per-project `.csproj` files minimal; override only what differs.
- `ContinuousIntegrationBuild` is set by your CI configuration (or use the CI's own variable);
  adapt the condition to what the pipeline provides.

## 2. Analyzers and AnalysisLevel

- The .NET SDK ships the code-quality analyzers (CAxxxx). `AnalysisLevel` controls which rules
  are on: `latest` (default set), `latest-recommended`, `latest-all`, or a fixed version
  (`9.0`, `10.0-recommended`, …). A **fixed** version keeps builds stable across SDK updates;
  `latest-*` picks up new rules automatically.
- Start with `latest-recommended` for new projects; `latest-all` is noisy and usually needs many
  suppressions.
- Per-category control: `AnalysisModeSecurity`, `AnalysisModePerformance`, etc.
- Add third-party analyzers only for a specific gap (e.g. async misuse, xUnit rules). Each package
  adds build time and opinions.
- Code style rules (IDExxxx) are enforced at build only with `EnforceCodeStyleInBuild=true`.
- Trimming/AOT analyzers: `IsAotCompatible`/`IsTrimmable` in libraries meant for AOT.

## 3. .editorconfig

- Single root `.editorconfig` (`root = true`) with formatting, naming and analyzer severities:

```ini
root = true

[*.cs]
indent_style = space
indent_size = 4
csharp_style_namespace_declarations = file_scoped:warning
csharp_style_var_for_built_in_types = true:suggestion
dotnet_style_prefer_collection_expression = when_types_loosely_match:suggestion
dotnet_diagnostic.CA2007.severity = none          # app code: ConfigureAwait not required
dotnet_diagnostic.CA1848.severity = suggestion    # LoggerMessage in hot paths only

[tests/**.cs]
dotnet_diagnostic.CA1707.severity = none          # underscores in test names
```

- Set severities deliberately; keep comments explaining non-obvious choices.
- Use `.globalconfig` only if you need analyzer config independent of file paths.
- Prefer configuring severities over `#pragma warning disable`; when suppressing, use
  `[SuppressMessage(..., Justification = "...")]` or a pragma with a comment.

## 4. Warnings as errors — proportionally

| Codebase | Policy |
|---|---|
| New project | `TreatWarningsAsErrors=true` from day one (at least in CI) |
| Existing, few warnings | Fix them, then enable |
| Legacy, many warnings | `WarningsAsErrors` for specific critical IDs (e.g. `nullable`, CA2100 SQL injection, CA5xxx security), fix incrementally, ratchet up |

- `<WarningsAsErrors>nullable</WarningsAsErrors>` promotes all nullable warnings.
- `<WarningsNotAsErrors>` exempts noisy IDs (e.g. NU1901-NU1904 vulnerability audit) if you
  handle them separately — but do handle them.
- Keep local builds friendly if the team prefers; enforce in CI.

## 5. Central Package Management (CPM)

`Directory.Packages.props` at the root:

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="Microsoft.Extensions.Caching.Hybrid" Version="x.y.z" />
  </ItemGroup>
</Project>
```

- Projects then use `<PackageReference Include="…" />` without versions.
- Worth it with several projects; overkill for a single project.
- Enable NuGet audit (on by default in recent SDKs) and lock files
  (`RestorePackagesWithLockFile`) where reproducibility matters; run `dotnet list package
  --vulnerable --include-transitive` in CI.
- Never bump package versions as a side effect of an unrelated change.

## 6. Formatting

- `dotnet format` applies `.editorconfig` rules (whitespace, style, analyzers). In CI:
  `dotnet format --verify-no-changes`.
- Since .NET 11, `dotnet format` also supports file-based apps.
- Run it on changed files in the same commit as the change; mass reformatting belongs in its own
  commit.

## 7. Tests in the gate

- `dotnet test` runs in CI on every change. .NET 11 xUnit v3 templates default to
  Microsoft.Testing.Platform; keep the runner the project already uses unless migrating
  deliberately.
- Collect coverage to spot untested risk, not as a vanity target.

## 8. SDK pinning

- `global.json` pins the SDK for reproducible builds; use `rollForward` (`latestFeature` or
  `latestPatch`) so patch/security updates still apply.
- `CheckSdkVulnerabilities=true` warns when the resolved SDK is end of life.

## 9. Review checklist

- [ ] `Nullable` enabled; no unexplained `!` or `#nullable disable`.
- [ ] AnalysisLevel set deliberately; build has zero new warnings.
- [ ] Warnings-as-errors policy matches codebase maturity.
- [ ] Package versions central (if multi-project) and audited.
- [ ] `dotnet format --verify-no-changes` passes.
