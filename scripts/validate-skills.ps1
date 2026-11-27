<#
.SYNOPSIS
  Validates every skill in skills/ against the Agent Skills specification and project conventions.
  Exit code 1 when any error is found. Warnings do not fail the run.
#>
[CmdletBinding()]
param([string]$SkillsRoot = (Join-Path (Split-Path -Parent $PSScriptRoot) 'skills'))

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$allowedKeys = @('name', 'description', 'license', 'compatibility', 'metadata', 'allowed-tools')
$categories = @('core', 'domains', 'technologies')
$errors = New-Object System.Collections.Generic.List[string]
$warnings = New-Object System.Collections.Generic.List[string]
$names = @{}
$count = 0

function Get-Frontmatter([string[]]$lines) {
    if ($lines.Count -lt 3 -or $lines[0].Trim() -ne '---') { return $null }
    $end = -1
    for ($i = 1; $i -lt $lines.Count; $i++) { if ($lines[$i].Trim() -eq '---') { $end = $i; break } }
    if ($end -lt 0) { return $null }
    $fields = [ordered]@{}; $key = $null
    foreach ($line in $lines[1..($end - 1)]) {
        if ($line -match '^([A-Za-z0-9_-]+):\s*(.*)$') {
            $key = $Matches[1]; $value = $Matches[2].Trim()
            if ($value -in @('>', '>-', '|', '|-', '')) { $value = '' }
            $fields[$key] = $value.Trim('"').Trim("'")
        }
        elseif ($key -and $line -match '^\s+(\S.*)$') {
            if ($key -eq 'metadata') { $fields['metadata'] += "`n" + $Matches[1] }
            else { $fields[$key] = ($fields[$key] + ' ' + $Matches[1]).Trim() }
        }
    }
    return @{ Fields = $fields; BodyStart = $end + 1 }
}

foreach ($categoryDir in Get-ChildItem -Path $SkillsRoot -Directory) {
    if ($categoryDir.Name -notin $categories) { $errors.Add("Unknown category folder: $($categoryDir.Name)"); continue }
    foreach ($skillDir in Get-ChildItem -Path $categoryDir.FullName -Directory) {
        $count++
        $id = "$($categoryDir.Name)/$($skillDir.Name)"
        $skillMd = Join-Path $skillDir.FullName 'SKILL.md'
        if (-not (Test-Path $skillMd)) { $errors.Add("${id}: missing SKILL.md"); continue }
        $lines = @(Get-Content $skillMd -Encoding utf8)
        $fm = Get-Frontmatter $lines
        if (-not $fm) { $errors.Add("${id}: SKILL.md must start with YAML frontmatter delimited by ---"); continue }
        $f = $fm.Fields

        foreach ($k in $f.Keys) { if ($k -notin $allowedKeys) { $errors.Add("${id}: unsupported frontmatter field '$k'") } }

        $name = if ($f.Contains('name')) { [string]$f['name'] } else { '' }
        if (-not $name) { $errors.Add("${id}: 'name' is required") }
        else {
            if ($name.Length -gt 64 -or $name -notmatch '^[a-z0-9]+(-[a-z0-9]+)*$') { $errors.Add("${id}: invalid name '$name' (a-z, 0-9, single hyphens, max 64)") }
            if ($name -ne $skillDir.Name) { $errors.Add("${id}: name '$name' must match folder '$($skillDir.Name)'") }
            if ($names.ContainsKey($name)) { $errors.Add("${id}: duplicate skill name '$name' (also in $($names[$name]))") } else { $names[$name] = $id }
        }

        $description = if ($f.Contains('description')) { [string]$f['description'] } else { '' }
        if (-not $description) { $errors.Add("${id}: 'description' is required") }
        elseif ($description.Length -gt 1024) { $errors.Add("${id}: description has $($description.Length) chars (max 1024)") }
        elseif ($description.Length -lt 80) { $warnings.Add("${id}: description is short; include what it does AND when to use it") }

        if ($f.Contains('compatibility') -and ([string]$f['compatibility']).Length -gt 500) { $errors.Add("${id}: compatibility exceeds 500 chars") }
        if (-not $f.Contains('license')) { $warnings.Add("${id}: missing license") }
        if (-not $f.Contains('metadata') -or [string]$f['metadata'] -notmatch "category:\s*`"?$($categoryDir.Name)") {
            $warnings.Add("${id}: metadata.category should be '$($categoryDir.Name)'")
        }

        if ($lines.Count -gt 500) { $errors.Add("${id}: SKILL.md has $($lines.Count) lines (max 500; move detail to references/)") }
        elseif ($lines.Count -gt 300) { $warnings.Add("${id}: SKILL.md has $($lines.Count) lines; consider progressive disclosure") }

        # Every relative Markdown link in any .md file of the skill must resolve.
        foreach ($md in Get-ChildItem -Path $skillDir.FullName -Recurse -Filter *.md) {
            $text = Get-Content $md.FullName -Raw -Encoding utf8
            $text = [regex]::Replace($text, '(?ms)^\s*```.*?^\s*```', '')   # ignore fenced code blocks
            $text = [regex]::Replace($text, '`[^`\r\n]*`', '')              # ignore inline code
            foreach ($m in [regex]::Matches($text, '\]\(([^)\s#]+)(#[^)]*)?\)')) {
                $link = $m.Groups[1].Value
                if ($link -match '^(https?:|mailto:)') { continue }
                $resolved = Join-Path $md.DirectoryName $link
                if (-not (Test-Path $resolved)) { $errors.Add("${id}: broken link '$link' in $($md.Name)") }
                elseif (-not ([System.IO.Path]::GetFullPath($resolved)).StartsWith($skillDir.FullName)) {
                    $errors.Add("${id}: link '$link' in $($md.Name) points outside the skill (installed skills are copied standalone)")
                }
            }
        }
    }
}

$warnings | ForEach-Object { Write-Host "WARN  $_" -ForegroundColor Yellow }
$errors | ForEach-Object { Write-Host "ERROR $_" -ForegroundColor Red }
Write-Host ("Validated {0} skills: {1} error(s), {2} warning(s)" -f $count, $errors.Count, $warnings.Count)
if ($errors.Count -gt 0) { exit 1 }
