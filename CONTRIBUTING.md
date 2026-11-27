# Contributing

Thanks for helping make clean code the expected outcome of AI-assisted development.

## Ways to contribute

- Improve an existing skill (clearer rule, better "when not to apply", fixed fact).
- Add a technology skill (e.g. `rust`, `kotlin`, `php`).
- Add Before/After examples, challenges or evaluation tasks.
- Report a wrong or outdated claim — accuracy matters more than volume.

## Skill contributions

1. Read the [Skill Authoring Guide](docs/architecture/skill-authoring-guide.md).
2. Place the skill in `skills/<core|domains|technologies>/<skill-name>/`; `name` must equal the folder.
3. Every principle needs *when to apply* **and** *when not to apply*. Avoid dogma.
4. Cite official documentation for version-specific facts. Do not invent APIs or numbers.
5. Keep `SKILL.md` under 500 lines (target ≤ 250); move depth to `references/`.
6. Run the validator:

   ```bash
   bash scripts/validate-skills.sh        # Linux / macOS / Git Bash
   pwsh scripts/validate-skills.ps1       # Windows / PowerShell 7
   ```

## Installer contributions

`scripts/install.ps1` and `scripts/install.sh` must behave identically (same flags, same output
symbols, same content hash). Test dry-run, install, idempotent re-install, `--force` and uninstall
with both shells. CI runs a smoke test on Linux, macOS and Windows.

## .NET sample contributions

```bash
cd examples/dotnet
dotnet build CleanCode.slnx
dotnet test --solution CleanCode.slnx
dotnet format CleanCode.slnx --verify-no-changes
```

- "Before" code is intentionally flawed but must compile and be covered by the same behavioural
  tests as "After".
- Benchmarks: never commit invented numbers. Include environment details from BenchmarkDotNet.

## Pull requests

- One topic per PR; explain *why*.
- Separate refactoring from behaviour changes.
- Describe what you verified and what you could not verify.

## Code of conduct

Be kind, assume good intent, and critique ideas — not people.
