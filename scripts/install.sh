#!/usr/bin/env bash
# Installs, updates or uninstalls clean-code-ai-toolkit Agent Skills (Linux, macOS, Git Bash/WSL).
# Behaviour mirrors scripts/install.ps1. Run with --help for usage.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(dirname "$SCRIPT_DIR")"
SKILLS_ROOT="$REPO_ROOT/skills"
MARKER=".clean-code-ai-toolkit"
VERSION="$(tr -d '[:space:]' < "$REPO_ROOT/VERSION")"
BLOCK_START="<!-- clean-code-ai-toolkit:start -->"
BLOCK_END="<!-- clean-code-ai-toolkit:end -->"

BUNDLE="core"; BUNDLE_SET=0
TECH=""; SKILLS=""; AGENTS="all"; AGENTS_SET=0; SCOPE="project"; TARGET="."
WITH_AGENTS_MD=0; UNINSTALL=0; DRY_RUN=0; FORCE=0; LIST=0

usage() {
  cat <<'EOF'
Usage: scripts/install.sh [options]

  --bundle <core|backend|frontend|fullstack|all|none>  Skill bundle (default: core)
  --tech <list|auto>      Technology skills, comma separated (e.g. modern-dotnet,react) or auto-detect
  --skills <list>         Extra individual skills, comma separated
  --agent <list>          all (default), claude, copilot, codex, cursor, agents
  --scope <project|user>  Install into --target (default) or into $HOME
  --target <dir>          Project directory (default: .)
  --with-agents-md        Add/refresh a delimited toolkit block in <target>/AGENTS.md
  --uninstall             Remove skills previously installed by the toolkit
  --dry-run               Show changes without writing anything
  --force                 Replace user-owned folders with the same name (backed up first)
  --list                  List available skills
  -h, --help              Show this help

Examples:
  scripts/install.sh --target ../my-api --bundle backend --tech auto
  scripts/install.sh --scope user --bundle core --agent claude
  scripts/install.sh --target ../my-api --uninstall --dry-run
EOF
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    --bundle) BUNDLE="$2"; BUNDLE_SET=1; shift 2 ;;
    --tech) TECH="$2"; shift 2 ;;
    --skills) SKILLS="$2"; shift 2 ;;
    --agent) AGENTS="$2"; AGENTS_SET=1; shift 2 ;;
    --scope) SCOPE="$2"; shift 2 ;;
    --target) TARGET="$2"; shift 2 ;;
    --with-agents-md) WITH_AGENTS_MD=1; shift ;;
    --uninstall) UNINSTALL=1; shift ;;
    --dry-run) DRY_RUN=1; shift ;;
    --force) FORCE=1; shift ;;
    --list) LIST=1; shift ;;
    -h|--help) usage; exit 0 ;;
    *) echo "Unknown option: $1" >&2; usage >&2; exit 2 ;;
  esac
done

case "$BUNDLE" in core|backend|frontend|fullstack|all|none) ;; *) echo "Invalid --bundle '$BUNDLE'" >&2; exit 2 ;; esac
case "$SCOPE" in project|user) ;; *) echo "Invalid --scope '$SCOPE'" >&2; exit 2 ;; esac

# ---------- helpers ----------
say() { # symbol message
  local prefix=""; [[ $DRY_RUN -eq 1 ]] && prefix="[dry-run] "
  printf '%s%s %s\n' "$prefix" "$1" "$2"
}

sha256() {
  if command -v sha256sum >/dev/null 2>&1; then sha256sum | cut -d' ' -f1
  else shasum -a 256 | cut -d' ' -f1; fi
}

skill_hash() { # dir -> content hash of all files except the marker (path-sorted, '/' separators)
  local dir="$1"
  (cd "$dir" && find . -type f ! -name "$MARKER" | sed 's|^\.||' | LC_ALL=C sort | while IFS= read -r f; do
     printf '%s:%s\n' "$f" "$(sha256 < ".$f")"
   done) | sha256
}

# Lists "<name> <category> <path>" for every skill with a SKILL.md
available_skills() {
  local cat_dir skill_dir
  for cat_dir in "$SKILLS_ROOT"/*/; do
    for skill_dir in "$cat_dir"*/; do
      [[ -f "${skill_dir}SKILL.md" ]] || continue
      printf '%s %s %s\n' "$(basename "$skill_dir")" "$(basename "$cat_dir")" "${skill_dir%/}"
    done
  done
}

trim_trailing_blank() { awk '{ line[NR] = $0 } NF { last = NR } END { for (i = 1; i <= last; i++) print line[i] }'; }

skill_path() {
  available_skills | awk -v n="$1" '$1==n {sub(/^[^ ]+ [^ ]+ /, ""); print}'
}

detect_tech() { # dir -> newline separated tech skill names
  local dir="$1" files
  files="$(find "$dir" -maxdepth 5 \( -name node_modules -o -name bin -o -name obj -o -name .git -o -name dist \
           -o -name build -o -name vendor -o -name .venv -o -name venv -o -name target \) -prune -o -type f -print 2>/dev/null)"
  {
    grep -Eq '\.(csproj|fsproj|sln|slnx)$|/global\.json$' <<<"$files" && echo modern-dotnet
    grep -Eq '/go\.mod$' <<<"$files" && echo go
    grep -Eq '/(pom\.xml|build\.gradle|build\.gradle\.kts)$' <<<"$files" && echo java
    grep -Eq '/(pyproject\.toml|requirements\.txt|setup\.py|Pipfile)$' <<<"$files" && echo python
    grep -Eq '/tsconfig\.json$' <<<"$files" && echo typescript
    while IFS= read -r pkg; do
      [[ -n "$pkg" ]] || continue
      grep -Eq '"typescript"[[:space:]]*:' "$pkg" && echo typescript
      grep -Eq '"react"[[:space:]]*:' "$pkg" && echo react
      grep -Eq '"@angular/core"[[:space:]]*:' "$pkg" && echo angular
      grep -Eq '"vue"[[:space:]]*:' "$pkg" && echo vue
      awk '
        { json = json $0 "\n" }
        END {
          json = tolower(json)
          exit !(json ~ /"(express|fastify|koa|hono|@nestjs\/core)"[[:space:]]*:/ ||
                 json ~ /"engines"[[:space:]]*:[[:space:]]*\{[^}]*"node"/)
        }
      ' "$pkg" && echo nodejs
    done < <(grep -E '/package\.json$' <<<"$files" || true)
    true # a non-matching grep above must not fail the pipeline (set -o pipefail)
  } | awk '!seen[$0]++'
}

agent_dirs() { # base -> unique list of skill dirs
  local base="$1" a list=()
  IFS=',' read -r -a requested <<<"$AGENTS"
  for a in ${requested[@]+"${requested[@]}"}; do
    a="$(echo "$a" | tr '[:upper:]' '[:lower:]' | tr -d '[:space:]')"
    case "$a" in
      all) list+=(".claude/skills" ".agents/skills") ;;  # Claude Code + (Codex, Copilot, Cursor)
      claude) list+=(".claude/skills") ;;
      copilot) if [[ $SCOPE == user ]]; then list+=(".copilot/skills"); else list+=(".github/skills"); fi ;;
      codex|agents) list+=(".agents/skills") ;;
      cursor) list+=(".cursor/skills") ;;
      "") ;;
      *) echo "Unknown agent '$a'. Use: all, claude, copilot, codex, cursor, agents." >&2; exit 2 ;;
    esac
  done
  printf '%s\n' ${list[@]+"${list[@]}"} | awk 'NF && !seen[$0]++' | while IFS= read -r d; do printf '%s/%s\n' "$base" "$d"; done
}

# ---------- selection ----------
if [[ $LIST -eq 1 ]]; then available_skills | awk '{printf "%-26s %s\n", $1, $2}' | sort -k2,2 -k1,1; exit 0; fi

if [[ $SCOPE == user ]]; then BASE="$HOME"; else BASE="$(cd "$TARGET" && pwd)"; fi

selected=()
while read -r name category _; do
  case "$BUNDLE" in
    core) [[ $category == core ]] && selected+=("$name") ;;
    backend) [[ $category == core || $name == backend ]] && selected+=("$name") ;;
    frontend) [[ $category == core || $name == frontend ]] && selected+=("$name") ;;
    fullstack) [[ $category == core || $category == domains ]] && selected+=("$name") ;;
    all) selected+=("$name") ;;
  esac
done < <(available_skills)

extra=()
IFS=',' read -r -a tech_items <<<"$TECH"
for t in ${tech_items[@]+"${tech_items[@]}"}; do
  t="$(echo "$t" | tr -d '[:space:]')"; [[ -n "$t" ]] || continue
  if [[ $t == auto ]]; then
    [[ $SCOPE == user ]] && { echo "--tech auto requires --scope project" >&2; exit 2; }
    detected="$(detect_tech "$BASE")"
    echo "Detected technologies: $(echo "${detected:-(none)}" | paste -sd, - | sed 's/,/, /g')"
    while IFS= read -r d; do [[ -n "$d" ]] && extra+=("$d"); done <<<"$detected"
  else extra+=("$t"); fi
done
IFS=',' read -r -a skill_items <<<"$SKILLS"
for s in ${skill_items[@]+"${skill_items[@]}"}; do s="$(echo "$s" | tr -d '[:space:]')"; [[ -n "$s" ]] && extra+=("$s"); done
for s in "${extra[@]+"${extra[@]}"}"; do
  [[ $s == dotnet ]] && s=modern-dotnet
  [[ -n "$(skill_path "$s")" ]] || { echo "Unknown skill '$s'. Run with --list to see available skills." >&2; exit 2; }
  selected+=("$s")
done
# Deduplicate preserving order (no mapfile: macOS ships bash 3.2)
deduped=()
while IFS= read -r s; do deduped+=("$s"); done < <(printf '%s\n' "${selected[@]+"${selected[@]}"}" | awk 'NF && !seen[$0]++')
selected=("${deduped[@]+"${deduped[@]}"}")

mode="install"; [[ $UNINSTALL -eq 1 ]] && mode="uninstall"
# Uninstall without an explicit --agent cleans every known agent folder.
[[ $UNINSTALL -eq 1 && $AGENTS_SET -eq 0 ]] && AGENTS="claude,copilot,codex,cursor"
target_dirs="$(agent_dirs "$BASE")"
echo "clean-code-ai-toolkit $VERSION | $mode | scope=$SCOPE | base=$BASE"

installed=0; updated=0; unchanged=0; skipped=0; removed=0

while IFS= read -r dir; do
  [[ -n "$dir" ]] || continue
  printf '\n%s\n' "$dir"
  if [[ $UNINSTALL -eq 1 ]]; then
    [[ -d "$dir" ]] || { say "=" "nothing installed here"; continue; }
    if [[ $BUNDLE_SET -eq 1 || -n "$TECH" || -n "$SKILLS" ]]; then names=("${selected[@]+"${selected[@]}"}")
    else names=(); while IFS= read -r s; do names+=("$s"); done < <(available_skills | awk '{print $1}'); fi
    for name in "${names[@]+"${names[@]}"}"; do
      dest="$dir/$name"; [[ -d "$dest" ]] || continue
      if [[ ! -f "$dest/$MARKER" ]]; then say "!" "$name (not installed by the toolkit, left untouched)"; skipped=$((skipped+1)); continue; fi
      [[ $DRY_RUN -eq 1 ]] || rm -rf "$dest"
      say "-" "$name removed"; removed=$((removed+1))
    done
    if [[ $DRY_RUN -eq 0 && -d "$dir" && -z "$(ls -A "$dir")" ]]; then
      rmdir "$dir"
      parent="$(dirname "$dir")"  # e.g. .agents/ — remove only when left empty
      [[ "$parent" != "$BASE" && -z "$(ls -A "$parent")" ]] && rmdir "$parent"
    fi
    continue
  fi

  for name in "${selected[@]+"${selected[@]}"}"; do
    source="$(skill_path "$name")"; dest="$dir/$name"; action="install"
    source_hash="$(skill_hash "$source")"
    if [[ -d "$dest" ]]; then
      if [[ -f "$dest/$MARKER" ]]; then
        if grep -q "\"hash\": *\"$source_hash\"" "$dest/$MARKER" && [[ "$(skill_hash "$dest")" == "$source_hash" ]]; then
          say "=" "$name unchanged"; unchanged=$((unchanged+1)); continue
        fi
        action="update"
      elif [[ $FORCE -eq 0 ]]; then
        say "!" "$name exists and was not installed by the toolkit; skipped (use --force to replace)"; skipped=$((skipped+1)); continue
      else action="replace"; fi
    fi
    if [[ $DRY_RUN -eq 0 ]]; then
      if [[ $action == replace ]]; then
        backup_root="$(dirname "$dir")/.clean-code-ai-toolkit-backups"; mkdir -p "$backup_root"
        mv "$dest" "$backup_root/$name-$(date +%Y%m%d%H%M%S)"
      elif [[ $action == update ]]; then rm -rf "$dest"; fi
      mkdir -p "$dest"; cp -R "$source"/. "$dest"/
      printf '{\n  "toolkit": "clean-code-ai-toolkit",\n  "version": "%s",\n  "skill": "%s",\n  "hash": "%s"\n}\n' \
        "$VERSION" "$name" "$source_hash" > "$dest/$MARKER"
    fi
    case "$action" in
      install) say "+" "$name installed"; installed=$((installed+1)) ;;
      update) say "~" "$name updated"; updated=$((updated+1)) ;;
      replace) say "~" "$name replaced (previous folder backed up)"; updated=$((updated+1)) ;;
    esac
  done
done <<<"$target_dirs"

# ---------- AGENTS.md block ----------
if [[ $WITH_AGENTS_MD -eq 1 && $SCOPE == project ]]; then
  agents_md="$BASE/AGENTS.md"
  current=""; [[ -f "$agents_md" ]] && current="$(cat "$agents_md")"
  stripped="$(printf '%s\n' "$current" | awk -v s="$BLOCK_START" -v e="$BLOCK_END" '$0==s{skip=1;next} $0==e{skip=0;next} !skip')"
  if [[ $UNINSTALL -eq 1 ]]; then
    new="$(printf '%s\n' "$stripped" | trim_trailing_blank)"
  else
    snippet="$(cat "$REPO_ROOT/integrations/agents-md-snippet.md")"
    if [[ -n "$(printf '%s' "$stripped" | tr -d '[:space:]')" ]]; then
      new="$(printf '%s\n\n%s\n%s\n%s' "$(printf '%s\n' "$stripped" | trim_trailing_blank)" "$BLOCK_START" "$snippet" "$BLOCK_END")"
    else
      new="$(printf '%s\n%s\n%s' "$BLOCK_START" "$snippet" "$BLOCK_END")"
    fi
  fi
  if [[ "$new" != "$current" ]]; then
    if [[ $DRY_RUN -eq 0 ]]; then
      if [[ -n "$(printf '%s' "$new" | tr -d '[:space:]')" ]]; then printf '%s\n' "$new" > "$agents_md"; else rm -f "$agents_md"; fi
    fi
    say "~" "AGENTS.md toolkit block $([[ $UNINSTALL -eq 1 ]] && echo removed || echo written)"
  else say "=" "AGENTS.md unchanged"; fi
fi

suffix=""; [[ $DRY_RUN -eq 1 ]] && suffix=" (dry-run: nothing written)"
printf '\nSummary: %d installed, %d updated, %d unchanged, %d skipped, %d removed%s\n' \
  "$installed" "$updated" "$unchanged" "$skipped" "$removed" "$suffix"
