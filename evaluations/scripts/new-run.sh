#!/usr/bin/env bash
# Creates a timestamped evaluation run folder from the results template:
#   evaluations/results/runs/<yyyyMMdd-HHmmss>-<condition>/{run.md,results.csv}
# This script does NOT call any AI model or agent. Mirrors evaluations/scripts/new-run.ps1.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
EVALUATIONS_ROOT="$(dirname "$SCRIPT_DIR")"
REPO_ROOT="$(dirname "$EVALUATIONS_ROOT")"
TEMPLATE="$EVALUATIONS_ROOT/results/results-template.csv"

CONDITION=""; AGENT=""; MODEL=""; AGENT_VERSION="unknown"; TASKS=""; RUNS_ROOT=""

usage() {
  cat <<'EOF'
Usage: evaluations/scripts/new-run.sh --condition <c> --agent <name> --model <id> [options]

  --condition <c>        no-skills | core-skills | core-tech-skills | skills-quality-gates (required)
  --agent <name>         Agent/tool name (required)
  --model <id>           Exact model id (required)
  --agent-version <v>    Agent version (default: unknown)
  --task <list>          Comma separated task ids planned for this run (informational)
  --runs-root <dir>      Override output folder (default: evaluations/results/runs)
  -h, --help             Show this help

Example:
  evaluations/scripts/new-run.sh --condition core-skills --agent "my-agent" --agent-version 1.2.3 --model model-id
EOF
}

die() { echo "error: $*" >&2; exit 1; }

while [[ $# -gt 0 ]]; do
  case "$1" in
    --condition)     [[ $# -ge 2 ]] || die "--condition needs a value"; CONDITION="$2"; shift 2 ;;
    --agent)         [[ $# -ge 2 ]] || die "--agent needs a value"; AGENT="$2"; shift 2 ;;
    --model)         [[ $# -ge 2 ]] || die "--model needs a value"; MODEL="$2"; shift 2 ;;
    --agent-version) [[ $# -ge 2 ]] || die "--agent-version needs a value"; AGENT_VERSION="$2"; shift 2 ;;
    --task)          [[ $# -ge 2 ]] || die "--task needs a value"; TASKS="$2"; shift 2 ;;
    --runs-root)     [[ $# -ge 2 ]] || die "--runs-root needs a value"; RUNS_ROOT="$2"; shift 2 ;;
    -h|--help)       usage; exit 0 ;;
    *)               usage >&2; die "unknown option: $1" ;;
  esac
done

case "$CONDITION" in
  no-skills|core-skills|core-tech-skills|skills-quality-gates) ;;
  "") usage >&2; die "--condition is required" ;;
  *)  die "invalid condition '$CONDITION' (use no-skills, core-skills, core-tech-skills or skills-quality-gates)" ;;
esac
[[ -n "$AGENT" ]] || die "--agent is required"
[[ -n "$MODEL" ]] || die "--model is required"
[[ -f "$TEMPLATE" ]] || die "results template not found: $TEMPLATE"
[[ -n "$RUNS_ROOT" ]] || RUNS_ROOT="$EVALUATIONS_ROOT/results/runs"

TOOLKIT_COMMIT="unknown"; TOOLKIT_DIRTY="unknown"
if command -v git >/dev/null 2>&1; then
  if commit="$(git -C "$REPO_ROOT" rev-parse --short HEAD 2>/dev/null)" && [[ -n "$commit" ]]; then
    TOOLKIT_COMMIT="$commit"
  fi
  if status="$(git -C "$REPO_ROOT" status --porcelain 2>/dev/null)"; then
    if [[ -n "$status" ]]; then TOOLKIT_DIRTY="yes"; else TOOLKIT_DIRTY="no"; fi
  fi
fi

TIMESTAMP="$(date -u +%Y%m%d-%H%M%S)"
DATE_UTC="$(date -u +%Y-%m-%dT%H:%M:%SZ)"
RUN_ID="$TIMESTAMP-$CONDITION"
RUN_DIR="$RUNS_ROOT/$RUN_ID"

# Avoid collisions when two runs are created in the same second.
suffix=1
while [[ -e "$RUN_DIR" ]]; do
  suffix=$((suffix + 1))
  RUN_ID="$TIMESTAMP-$CONDITION-$suffix"
  RUN_DIR="$RUNS_ROOT/$RUN_ID"
done

mkdir -p "$RUN_DIR"
cp "$TEMPLATE" "$RUN_DIR/results.csv"

if [[ -n "$TASKS" ]]; then
  TASK_LIST="$(printf '%s\n' "$TASKS" | tr ',' '\n' | sed -e 's/^[[:space:]]*//' -e 's/[[:space:]]*$//' -e '/^$/d' -e 's/^/- /')"
else
  TASK_LIST="- (fill in)"
fi
OS_DESC="$(uname -srm 2>/dev/null || echo unknown)"

cat > "$RUN_DIR/run.md" <<EOF
# Run $RUN_ID

| Field | Value |
|---|---|
| run_id | $RUN_ID |
| date_utc | $DATE_UTC |
| condition | $CONDITION |
| agent | $AGENT |
| agent_version | $AGENT_VERSION |
| model | $MODEL |
| toolkit_commit | $TOOLKIT_COMMIT |
| toolkit_working_tree_dirty | $TOOLKIT_DIRTY |
| os | $OS_DESC |
| created_by | evaluations/scripts/new-run.sh |

## Tasks

$TASK_LIST

## Agent settings

- Temperature / effort / other parameters: (fill in, or "default")
- Persistent memory disabled: (yes/no)
- Skills installed (command used): (fill in; empty for no-skills)

## Checklist

- [ ] Fresh clone of each task fixture (no reuse of previous run directories)
- [ ] Skills installed according to the condition (none for \`no-skills\`)
- [ ] New agent session; prompt pasted literally from the task file
- [ ] Diff saved (\`git diff > <task-id>-run<N>.diff\`), excluding installed skill folders
- [ ] Automated checks executed and logs saved
- [ ] Token usage recorded if reported by the agent/API (leave empty otherwise)
- [ ] Scores recorded in results.csv using evaluations/rubric.md (blind when possible)

## Notes

(free text)
EOF

echo "Created run folder: $RUN_DIR"
echo "  run.md       (condition=$CONDITION, agent=$AGENT, model=$MODEL, toolkit=$TOOLKIT_COMMIT)"
echo "  results.csv  (copied from results-template.csv)"
