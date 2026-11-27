<#
.SYNOPSIS
  Creates a timestamped evaluation run folder from the results template.

.DESCRIPTION
  Creates evaluations/results/runs/<yyyyMMdd-HHmmss>-<condition>/ containing:
    - run.md       metadata (agent, model, toolkit commit, condition) and a run checklist
    - results.csv  a copy of results/results-template.csv (headers only)

  This script does NOT call any AI model or agent. It only prepares the folder.
  Mirrors evaluations/scripts/new-run.sh.

.EXAMPLE
  ./evaluations/scripts/new-run.ps1 -Condition no-skills -Agent "my-agent" -AgentVersion "1.2.3" -Model "model-id"
.EXAMPLE
  ./evaluations/scripts/new-run.ps1 -Condition skills-quality-gates -Agent "my-agent" -Model "model-id" -Task T04-dotnet-payment-result-union
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidateSet('no-skills', 'core-skills', 'core-tech-skills', 'skills-quality-gates')]
    [string]$Condition,

    [Parameter(Mandatory)]
    [ValidateNotNullOrEmpty()]
    [string]$Agent,

    [Parameter(Mandatory)]
    [ValidateNotNullOrEmpty()]
    [string]$Model,

    [string]$AgentVersion = 'unknown',

    # Optional: task ids planned for this run (informational).
    [string[]]$Task = @(),

    # Optional: override the folder where runs are created (default: evaluations/results/runs).
    [string]$RunsRoot
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$EvaluationsRoot = Split-Path -Parent $PSScriptRoot
$RepoRoot = Split-Path -Parent $EvaluationsRoot
$Template = Join-Path $EvaluationsRoot 'results/results-template.csv'

if (-not (Test-Path -LiteralPath $Template)) {
    throw "Results template not found: $Template"
}
if (-not $RunsRoot) {
    $RunsRoot = Join-Path $EvaluationsRoot 'results/runs'
}

function Get-ToolkitCommit {
    $git = Get-Command git -ErrorAction SilentlyContinue
    if (-not $git) { return @{ Commit = 'unknown'; Dirty = 'unknown' } }

    $commit = & git -C $RepoRoot rev-parse --short HEAD 2>$null
    if ($LASTEXITCODE -ne 0 -or -not $commit) { $commit = 'unknown' }

    $status = & git -C $RepoRoot status --porcelain 2>$null
    $dirty = if ($LASTEXITCODE -ne 0) { 'unknown' } elseif ($status) { 'yes' } else { 'no' }

    return @{ Commit = "$commit".Trim(); Dirty = $dirty }
}

$now = [DateTime]::UtcNow
$timestamp = $now.ToString('yyyyMMdd-HHmmss')
$runId = "$timestamp-$Condition"
$runDir = Join-Path $RunsRoot $runId

# Avoid collisions when two runs are created in the same second.
$suffix = 1
while (Test-Path -LiteralPath $runDir) {
    $suffix++
    $runId = "$timestamp-$Condition-$suffix"
    $runDir = Join-Path $RunsRoot $runId
}

New-Item -ItemType Directory -Path $runDir -Force | Out-Null
Copy-Item -LiteralPath $Template -Destination (Join-Path $runDir 'results.csv')

$toolkit = Get-ToolkitCommit
$taskList = if ($Task.Count -gt 0) { ($Task | ForEach-Object { "- $_" }) -join "`n" } else { '- (fill in)' }
$os = [System.Runtime.InteropServices.RuntimeInformation]::OSDescription

$runMd = @"
# Run $runId

| Field | Value |
|---|---|
| run_id | $runId |
| date_utc | $($now.ToString('yyyy-MM-ddTHH:mm:ssZ')) |
| condition | $Condition |
| agent | $Agent |
| agent_version | $AgentVersion |
| model | $Model |
| toolkit_commit | $($toolkit.Commit) |
| toolkit_working_tree_dirty | $($toolkit.Dirty) |
| os | $os |
| created_by | evaluations/scripts/new-run.ps1 |

## Tasks

$taskList

## Agent settings

- Temperature / effort / other parameters: (fill in, or "default")
- Persistent memory disabled: (yes/no)
- Skills installed (command used): (fill in; empty for no-skills)

## Checklist

- [ ] Fresh clone of each task fixture (no reuse of previous run directories)
- [ ] Skills installed according to the condition (none for ``no-skills``)
- [ ] New agent session; prompt pasted literally from the task file
- [ ] Diff saved (``git diff > <task-id>-run<N>.diff``), excluding installed skill folders
- [ ] Automated checks executed and logs saved
- [ ] Token usage recorded if reported by the agent/API (leave empty otherwise)
- [ ] Scores recorded in results.csv using evaluations/rubric.md (blind when possible)

## Notes

(free text)
"@

Set-Content -LiteralPath (Join-Path $runDir 'run.md') -Value $runMd -Encoding utf8NoBOM

Write-Output "Created run folder: $runDir"
Write-Output "  run.md       (condition=$Condition, agent=$Agent, model=$Model, toolkit=$($toolkit.Commit))"
Write-Output "  results.csv  (copied from results-template.csv)"
