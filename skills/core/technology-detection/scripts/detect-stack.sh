#!/usr/bin/env sh
# Read-only technology inventory of a repository. Prints a Markdown summary.
#
# Usage: sh detect-stack.sh [path] [max-depth]
#   path       directory to scan (default: .)
#   max-depth  how many directory levels below path to descend (default: 4)
#
# Scans for manifest/config files (skipping generated and vendored folders) and reports:
#   - manifest/config files grouped by directory
#   - detected ecosystems
#   - key versions found with simple pattern matching
# The script never modifies files, installs packages or runs build tools.
# Results are hints: confirm important facts by reading the files.
# Requires only POSIX sh, find, grep, sed, awk, sort, tr.

set -u
set -f  # no globbing when splitting file lists

ROOT_ARG=${1:-.}
MAX_DEPTH=${2:-4}

case "$MAX_DEPTH" in
  ''|*[!0-9]*) echo "max-depth must be a non-negative integer" >&2; exit 2 ;;
esac
if [ ! -d "$ROOT_ARG" ]; then
  echo "Not a directory: $ROOT_ARG" >&2
  exit 2
fi

ROOT=$(cd "$ROOT_ARG" && pwd)
FIND_DEPTH=$((MAX_DEPTH + 1))
EXCLUDED="node_modules bin obj .git dist build vendor .venv venv target .idea .vs __pycache__ .next .nuxt coverage .gradle out"

# ---- Collect files -------------------------------------------------------------------------
FILES=$(
  find "$ROOT" -maxdepth "$FIND_DEPTH" \
    \( -type d \( -name node_modules -o -name bin -o -name obj -o -name .git -o -name dist \
       -o -name build -o -name vendor -o -name .venv -o -name venv -o -name target -o -name .idea \
       -o -name .vs -o -name __pycache__ -o -name .next -o -name .nuxt -o -name coverage \
       -o -name .gradle -o -name out \) -prune \) \
    -o -type f \( \
       -name '*.sln' -o -name '*.slnx' -o -name '*.csproj' -o -name '*.fsproj' -o -name '*.vbproj' \
       -o -name global.json -o -name Directory.Build.props -o -name Directory.Build.targets \
       -o -name Directory.Packages.props -o -name NuGet.config -o -name nuget.config \
       -o -name package.json -o -name package-lock.json -o -name pnpm-lock.yaml \
       -o -name pnpm-workspace.yaml -o -name yarn.lock -o -name bun.lockb -o -name bun.lock \
       -o -name tsconfig.json -o -name angular.json -o -name nx.json -o -name turbo.json \
       -o -name .nvmrc -o -name .node-version -o -name 'vite.config.*' -o -name 'next.config.*' \
       -o -name 'nuxt.config.*' -o -name 'svelte.config.*' -o -name 'vitest.config.*' \
       -o -name 'jest.config.*' -o -name 'playwright.config.*' -o -name 'cypress.config.*' \
       -o -name pyproject.toml -o -name 'requirements*.txt' -o -name setup.py -o -name setup.cfg \
       -o -name Pipfile -o -name poetry.lock -o -name uv.lock -o -name .python-version \
       -o -name pytest.ini -o -name tox.ini \
       -o -name go.mod -o -name go.work -o -name Cargo.toml -o -name rust-toolchain.toml \
       -o -name pom.xml -o -name build.gradle -o -name build.gradle.kts -o -name settings.gradle \
       -o -name settings.gradle.kts \
       -o -name .editorconfig -o -name 'eslint.config.*' -o -name '.eslintrc*' -o -name '.prettierrc*' \
       -o -name biome.json -o -name ruff.toml -o -name .ruff.toml -o -name .golangci.yml \
       -o -name .golangci.yaml -o -name checkstyle.xml \
       -o -name azure-pipelines.yml -o -name .gitlab-ci.yml -o -name Jenkinsfile -o -name Dockerfile \
       -o -name compose.yaml -o -name compose.yml -o -name docker-compose.yml -o -name docker-compose.yaml \
       -o -name AGENTS.md -o -name CLAUDE.md -o -name copilot-instructions.md \
       -o -name .pre-commit-config.yaml \
    \) -print 2>/dev/null | sort -u
)
# CI workflows live in a hidden folder with a generic extension; collect them regardless of depth.
if [ -d "$ROOT/.github/workflows" ]; then
  WORKFLOWS=$(find "$ROOT/.github/workflows" -maxdepth 1 -type f \( -name '*.yml' -o -name '*.yaml' \) -print 2>/dev/null)
  FILES=$(printf '%s\n%s\n' "$FILES" "$WORKFLOWS" | sed '/^$/d' | sort -u)
fi
if [ -d "$ROOT/.cursor/rules" ]; then
  FILES=$(printf '%s\n%s\n' "$FILES" "$ROOT/.cursor/rules" | sed '/^$/d' | sort -u)
fi

rel() {
  r=${1#"$ROOT"}
  r=${r#/}
  printf '%s' "${r:-.}"
}

# Reads a file, strips CR and joins lines so that multi-line JSON/XML can be matched.
flat() {
  tr -d '\r' < "$1" 2>/dev/null | tr '\n' ' ' || true
}

ECOS=""
VERSIONS=""
add_eco() { ECOS="${ECOS}$1	$2
"; }
add_ver() { VERSIONS="${VERSIONS}- \`$1\`: $2
"; }

KEY_DEPS="typescript react next @angular/core vue nuxt svelte express fastify @nestjs/core vite vitest jest @playwright/test"

OLD_IFS=$IFS
IFS='
'
for f in $FILES; do
  IFS=$OLD_IFS
  r=$(rel "$f")
  name=$(basename "$f")

  case "$name" in
    *.csproj) add_eco '.NET (C#)' "$r" ;;
    *.fsproj) add_eco '.NET (F#)' "$r" ;;
    *.vbproj) add_eco '.NET (VB)' "$r" ;;
    *.sln|*.slnx) add_eco '.NET solution' "$r" ;;
    package.json) add_eco 'JavaScript/Node' "$r" ;;
    tsconfig.json) add_eco 'TypeScript' "$r" ;;
    package-lock.json) add_eco 'Package manager: npm' "$r" ;;
    pnpm-lock.yaml) add_eco 'Package manager: pnpm' "$r" ;;
    yarn.lock) add_eco 'Package manager: Yarn' "$r" ;;
    bun.lock|bun.lockb) add_eco 'Package manager: Bun' "$r" ;;
    angular.json) add_eco 'Angular' "$r" ;;
    next.config.*) add_eco 'Next.js' "$r" ;;
    nuxt.config.*) add_eco 'Nuxt' "$r" ;;
    vite.config.*) add_eco 'Vite' "$r" ;;
    pyproject.toml|requirements*.txt|setup.py|Pipfile) add_eco 'Python' "$r" ;;
    poetry.lock) add_eco 'Package manager: Poetry' "$r" ;;
    uv.lock) add_eco 'Package manager: uv' "$r" ;;
    go.mod) add_eco 'Go' "$r" ;;
    Cargo.toml) add_eco 'Rust' "$r" ;;
    pom.xml) add_eco 'Java (Maven)' "$r" ;;
    build.gradle|build.gradle.kts) add_eco 'Java/Kotlin (Gradle)' "$r" ;;
    Dockerfile) add_eco 'Containers' "$r" ;;
    azure-pipelines.yml) add_eco 'CI: Azure Pipelines' "$r" ;;
    .gitlab-ci.yml) add_eco 'CI: GitLab' "$r" ;;
    Jenkinsfile) add_eco 'CI: Jenkins' "$r" ;;
  esac
  case "$r" in
    .github/workflows/*) add_eco 'CI: GitHub Actions' "$r" ;;
  esac

  [ -f "$f" ] || { IFS='
'; continue; }

  case "$name" in
    *.csproj|*.fsproj|*.vbproj|Directory.Build.props)
      text=$(flat "$f")
      tfm=$(printf '%s' "$text" | sed -n 's/.*<TargetFrameworks*>[[:space:]]*\([^<]*\)<\/TargetFrameworks*>.*/\1/p' | head -n 1)
      [ -n "$tfm" ] && add_ver "$r" "TargetFramework = $tfm"
      sdk=$(printf '%s' "$text" | sed -n 's/.*<Project[[:space:]][[:space:]]*Sdk="\([^"]*\)".*/\1/p' | head -n 1)
      [ -n "$sdk" ] && [ "$sdk" != "Microsoft.NET.Sdk" ] && add_ver "$r" "Sdk = $sdk"
      ;;
    global.json)
      v=$(flat "$f" | sed -n 's/.*"version"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p' | head -n 1)
      [ -n "$v" ] && add_ver "$r" ".NET SDK = $v"
      ;;
    package.json)
      text=$(flat "$f")
      engines=$(printf '%s' "$text" | sed -n 's/.*"engines"[[:space:]]*:[[:space:]]*{\([^}]*\)}.*/\1/p' | tr -s ' ' | sed 's/^ *//; s/ *$//' | head -n 1)
      [ -n "$engines" ] && add_ver "$r" "engines = $engines"
      pm=$(printf '%s' "$text" | sed -n 's/.*"packageManager"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p' | head -n 1)
      [ -n "$pm" ] && add_ver "$r" "packageManager = $pm"
      found=""
      for dep in $KEY_DEPS; do
        dv=$(printf '%s' "$text" | sed -n "s|.*\"$dep\"[[:space:]]*:[[:space:]]*\"\([^\"]*\)\".*|\1|p" | head -n 1)
        [ -n "$dv" ] && found="${found:+$found, }$dep $dv"
      done
      [ -n "$found" ] && add_ver "$r" "$found"
      ;;
    .nvmrc|.node-version|.python-version)
      v=$(tr -d '\r' < "$f" | head -n 1)
      [ -n "$v" ] && add_ver "$r" "$v"
      ;;
    pyproject.toml)
      py=$(tr -d '\r' < "$f" | sed -n 's/^[[:space:]]*requires-python[[:space:]]*=[[:space:]]*"\([^"]*\)".*/\1/p' | head -n 1)
      [ -z "$py" ] && py=$(tr -d '\r' < "$f" | sed -n 's/^[[:space:]]*python[[:space:]]*=[[:space:]]*"\([^"]*\)".*/\1/p' | head -n 1)
      [ -n "$py" ] && add_ver "$r" "Python $py"
      ;;
    go.mod)
      v=$(tr -d '\r' < "$f" | sed -n 's/^go[[:space:]][[:space:]]*\([^[:space:]]*\).*/\1/p' | head -n 1)
      [ -n "$v" ] && add_ver "$r" "go $v"
      ;;
    Cargo.toml)
      v=$(tr -d '\r' < "$f" | sed -n 's/^[[:space:]]*edition[[:space:]]*=[[:space:]]*"\([^"]*\)".*/\1/p' | head -n 1)
      [ -n "$v" ] && add_ver "$r" "Rust edition $v"
      ;;
    pom.xml)
      v=$(flat "$f" | sed -nE 's/.*<(maven\.compiler\.release|java\.version|maven\.compiler\.source)>[[:space:]]*([^<]*)<.*/\2/p' | head -n 1)
      [ -n "$v" ] && add_ver "$r" "Java $v"
      ;;
    build.gradle|build.gradle.kts)
      v=$(flat "$f" | sed -n 's/.*JavaLanguageVersion\.of([[:space:]]*\([0-9][0-9]*\)[[:space:]]*).*/\1/p' | head -n 1)
      [ -n "$v" ] && add_ver "$r" "Java $v"
      ;;
  esac
  IFS='
'
done
IFS=$OLD_IFS

# ---- Output --------------------------------------------------------------------------------
echo '# Technology Inventory'
echo
echo "- Root: \`$ROOT\`"
echo "- Max depth: $MAX_DEPTH"
echo "- Excluded folders: $(echo "$EXCLUDED" | sed 's/ /, /g')"
echo '- Note: pattern-based hints only; confirm by reading the files.'
echo

echo '## Manifest and config files by directory'
echo
if [ -z "$FILES" ]; then
  echo '_No known manifest or config files found._'
else
  printf '%s\n' "$FILES" | while IFS= read -r f; do
    [ -n "$f" ] || continue
    d=$(rel "$(dirname "$f")")
    [ "$d" = "." ] && d="(root)"
    printf '%s\t%s\n' "$d" "$(basename "$f")"
  done | sort | awk -F '\t' '
    $1 != cur { if (cur != "") print "- **" cur "**: " list; cur = $1; list = $2; next }
    { list = list ", " $2 }
    END { if (cur != "") print "- **" cur "**: " list }'
fi
echo

echo '## Detected ecosystems'
echo
if [ -z "$ECOS" ]; then
  echo '_None detected._'
else
  printf '%s' "$ECOS" | awk -F '\t' '
    NF < 2 { next }
    !($1 in count) { order[++n] = $1 }
    { count[$1]++; if (count[$1] <= 5) shown[$1] = shown[$1] (count[$1] > 1 ? ", " : "") "`" $2 "`" }
    END {
      for (i = 1; i <= n; i++) {
        k = order[i]; extra = count[k] > 5 ? " (+" (count[k] - 5) " more)" : ""
        print "- **" k "**: " shown[k] extra
      }
    }'
fi
echo

echo '## Key versions'
echo
if [ -z "$VERSIONS" ]; then
  echo '_No versions found (not pinned or not detectable by pattern)._'
else
  printf '%s' "$VERSIONS"
fi
