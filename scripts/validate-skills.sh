#!/usr/bin/env bash
# Validates every skill in skills/ against the Agent Skills specification and project conventions.
# Mirrors scripts/validate-skills.ps1. Exit code 1 when any error is found.
set -euo pipefail

SKILLS_ROOT="${1:-$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)/skills}"
errors=0; warnings=0; count=0
seen_names=$'\n'   # "<name>=<id>" lines; no associative arrays (macOS ships bash 3.2)

err()  { echo "ERROR $1"; errors=$((errors+1)); }
warn() { echo "WARN  $1"; warnings=$((warnings+1)); }

# Prints "key<TAB>value" for each top-level frontmatter field (folded/multiline values joined with spaces).
frontmatter() {
  awk '
    NR==1 { if ($0 !~ /^---[[:space:]]*$/) exit 3; infm=1; next }
    infm && /^---[[:space:]]*$/ { if (key!="") print key "\t" val; found=1; exit }
    infm && /^[A-Za-z0-9_-]+:/ {
      if (key!="") print key "\t" val
      key=$0; sub(/:.*/, "", key); val=$0; sub(/^[^:]*:[[:space:]]*/, "", val)
      if (val ~ /^[>|]-?$/) val=""
      gsub(/^["'\'']|["'\'']$/, "", val); next
    }
    infm && /^[[:space:]]+[^[:space:]]/ { line=$0; sub(/^[[:space:]]+/, "", line); val = (val=="" ? line : val " " line); next }
    END { if (!found) exit 3 }
  ' "$1"
}

for category_dir in "$SKILLS_ROOT"/*/; do
  category="$(basename "$category_dir")"
  case "$category" in core|domains|technologies) ;; *) err "Unknown category folder: $category"; continue ;; esac
  for skill_dir in "$category_dir"*/; do
    [[ -d "$skill_dir" ]] || continue
    count=$((count+1))
    folder="$(basename "$skill_dir")"; id="$category/$folder"; skill_md="${skill_dir}SKILL.md"
    [[ -f "$skill_md" ]] || { err "$id: missing SKILL.md"; continue; }
    if ! fm="$(frontmatter "$skill_md")"; then err "$id: SKILL.md must start with YAML frontmatter delimited by ---"; continue; fi

    name=""; description=""; compatibility=""; has_license=0; metadata=""
    while IFS=$'\t' read -r key value; do
      case "$key" in
        name) name="$value" ;;
        description) description="$value" ;;
        compatibility) compatibility="$value" ;;
        license) has_license=1 ;;
        metadata) metadata="$value" ;;
        allowed-tools) ;;
        *) err "$id: unsupported frontmatter field '$key'" ;;
      esac
    done <<<"$fm"

    if [[ -z "$name" ]]; then err "$id: 'name' is required"
    else
      [[ ${#name} -le 64 && "$name" =~ ^[a-z0-9]+(-[a-z0-9]+)*$ ]] || err "$id: invalid name '$name' (a-z, 0-9, single hyphens, max 64)"
      [[ "$name" == "$folder" ]] || err "$id: name '$name' must match folder '$folder'"
      previous="$(printf '%s' "$seen_names" | awk -F= -v n="$name" '$1==n {print $2; exit}')"
      if [[ -n "$previous" ]]; then err "$id: duplicate skill name '$name' (also in $previous)"; else seen_names="$seen_names$name=$id"$'\n'; fi
    fi
    if [[ -z "$description" ]]; then err "$id: 'description' is required"
    elif [[ ${#description} -gt 1024 ]]; then err "$id: description has ${#description} chars (max 1024)"
    elif [[ ${#description} -lt 80 ]]; then warn "$id: description is short; include what it does AND when to use it"; fi
    [[ ${#compatibility} -le 500 ]] || err "$id: compatibility exceeds 500 chars"
    [[ $has_license -eq 1 ]] || warn "$id: missing license"
    grep -Eq "^[[:space:]]+category:[[:space:]]*\"?$category" "$skill_md" || warn "$id: metadata.category should be '$category'"

    lines=$(wc -l < "$skill_md" | tr -d ' ')
    if [[ $lines -gt 500 ]]; then err "$id: SKILL.md has $lines lines (max 500; move detail to references/)"
    elif [[ $lines -gt 300 ]]; then warn "$id: SKILL.md has $lines lines; consider progressive disclosure"; fi

    skill_abs="$(cd "$skill_dir" && pwd -P)"
    while IFS= read -r md; do
      md_dir="$(dirname "$md")"
      while IFS= read -r link; do
        [[ -z "$link" || "$link" =~ ^(https?:|mailto:) ]] && continue
        target="$md_dir/$link"
        if [[ ! -e "$target" ]]; then err "$id: broken link '$link' in $(basename "$md")"; continue; fi
        target_abs="$(cd "$(dirname "$target")" && pwd -P)"
        [[ "$target_abs" == "$skill_abs"* ]] || err "$id: link '$link' in $(basename "$md") points outside the skill (installed skills are copied standalone)"
      done < <(awk '/^[[:space:]]*```/ { fence = !fence; next } !fence' "$md" | sed 's/`[^`]*`//g' \
               | grep -oE '\]\([^)[:space:]#]+(#[^)]*)?\)' | sed -E 's/^\]\(//; s/(#[^)]*)?\)$//' || true)
    done < <(find "$skill_dir" -type f -name '*.md')
  done
done

echo "Validated $count skills: $errors error(s), $warnings warning(s)"
[[ $errors -eq 0 ]]
