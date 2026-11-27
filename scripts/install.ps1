<#
.SYNOPSIS
  Installs, updates or uninstalls clean-code-ai-toolkit Agent Skills into a project or user profile.

.DESCRIPTION
  Single source of truth: skills/<category>/<skill>/ in this repository.
  Each selected skill is copied to a flat <agent skills dir>/<skill>/ folder and tagged with a
  marker file (.clean-code-ai-toolkit) so the installer can update or remove ONLY what it installed.

  - Idempotent: unchanged skills are reported as "unchanged" and not touched.
  - Safe: folders that exist without the marker belong to the user and are skipped (use -Force
    to replace them; the previous folder is moved to a backup directory first).
  - -DryRun prints every change without writing anything.

.EXAMPLE
  ./scripts/install.ps1 -Target ../my-api -Bundle backend -Tech auto
.EXAMPLE
  ./scripts/install.ps1 -Target . -Bundle fullstack -Agent claude,copilot -DryRun
.EXAMPLE
  ./scripts/install.ps1 -Scope user -Bundle core
.EXAMPLE
  ./scripts/install.ps1 -Target ../my-api -Uninstall
#>
[CmdletBinding()]
param(
    # Which group of skills to install: core, backend, frontend, fullstack, all, none.
    [ValidateSet('core', 'backend', 'frontend', 'fullstack', 'all', 'none')]
    [string]$Bundle = 'core',

    # Technology skills to add (e.g. modern-dotnet,react) or 'auto' to detect from the target project.
    [string[]]$Tech = @(),

    # Individual skills to add on top of the profile (or alone with -Bundle none).
    [string[]]$Skills = @(),

    # Target agents: all (default), claude, copilot, codex, cursor, agents.
    [string[]]$Agent = @('all'),

    # project = install into -Target; user = install into the user's home directory.
    [ValidateSet('project', 'user')]
    [string]$Scope = 'project',

    # Project directory (only for -Scope project).
    [string]$Target = '.',

    # Add/refresh a delimited toolkit block in <Target>/AGENTS.md (project scope only).
    [switch]$WithAgentsMd,

    [switch]$Uninstall,
    [switch]$DryRun,
    [switch]$Force,
    [switch]$List
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$RepoRoot = Split-Path -Parent $PSScriptRoot
$SkillsRoot = Join-Path $RepoRoot 'skills'
$Marker = '.clean-code-ai-toolkit'
$Version = (Get-Content (Join-Path $RepoRoot 'VERSION') -Raw).Trim()
$BlockStart = '<!-- clean-code-ai-toolkit:start -->'
$BlockEnd = '<!-- clean-code-ai-toolkit:end -->'

function Get-AvailableSkills {
    Get-ChildItem -Path $SkillsRoot -Directory | ForEach-Object {
        $category = $_.Name
        Get-ChildItem -Path $_.FullName -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'SKILL.md') } |
            ForEach-Object { [pscustomobject]@{ Name = $_.Name; Category = $category; Path = $_.FullName } }
    }
}

function Get-DetectedTechSkills([string]$projectDir) {
    $found = New-Object System.Collections.Generic.List[string]
    $excluded = '[\\/](node_modules|bin|obj|\.git|dist|build|vendor|\.venv|venv|target)[\\/]'
    $files = Get-ChildItem -Path $projectDir -Recurse -File -Depth 4 -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch $excluded }
    $names = $files | ForEach-Object { $_.Name }
    if ($names | Where-Object { $_ -match '\.(csproj|fsproj|slnx?)$' -or $_ -eq 'global.json' }) { $found.Add('modern-dotnet') }
    if ($names -contains 'go.mod') { $found.Add('go') }
    if ($names | Where-Object { $_ -in @('pom.xml', 'build.gradle', 'build.gradle.kts') }) { $found.Add('java') }
    if ($names | Where-Object { $_ -in @('pyproject.toml', 'requirements.txt', 'setup.py', 'Pipfile') }) { $found.Add('python') }
    if ($names -contains 'tsconfig.json') { $found.Add('typescript') }
    foreach ($pkg in ($files | Where-Object { $_.Name -eq 'package.json' })) {
        $json = Get-Content $pkg.FullName -Raw
        if ($json -match '"typescript"\s*:') { $found.Add('typescript') }
        if ($json -match '"react"\s*:') { $found.Add('react') }
        if ($json -match '"@angular/core"\s*:') { $found.Add('angular') }
        if ($json -match '"vue"\s*:') { $found.Add('vue') }
        if ($json -match '"(express|fastify|koa|hono|@nestjs/core)"\s*:' -or $json -match '"engines"\s*:\s*\{[^}]*"node"') { $found.Add('nodejs') }
    }
    return $found | Select-Object -Unique
}

function Get-SkillHash([string]$dir) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    # Must produce the same value as skill_hash() in install.sh: ordinal path sort, lowercase hex,
    # one "<relative path>:<sha256>\n" line per file.
    $dir = (Resolve-Path $dir).Path.TrimEnd('\', '/')
    $rels = [string[]]@(Get-ChildItem -Path $dir -Recurse -File -Force | Where-Object { $_.Name -ne $Marker } |
            ForEach-Object { $_.FullName.Substring($dir.Length).Replace('\', '/') })
    [System.Array]::Sort($rels, [System.StringComparer]::Ordinal)
    $text = -join ($rels | ForEach-Object {
            $_ + ':' + (Get-FileHash -Algorithm SHA256 -LiteralPath ($dir + $_)).Hash.ToLowerInvariant() + "`n"
        })
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($text)
    return ([System.BitConverter]::ToString($sha.ComputeHash($bytes))).Replace('-', '').ToLowerInvariant()
}

function Resolve-AgentDirs([string[]]$agents, [string]$scope, [string]$base) {
    $map = @{
        project = @{ claude = '.claude/skills'; copilot = '.github/skills'; codex = '.agents/skills'; cursor = '.cursor/skills'; agents = '.agents/skills' }
        user    = @{ claude = '.claude/skills'; copilot = '.copilot/skills'; codex = '.agents/skills'; cursor = '.cursor/skills'; agents = '.agents/skills' }
    }
    $expanded = New-Object System.Collections.Generic.List[string]
    foreach ($a in ($agents | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim().ToLowerInvariant() } | Where-Object { $_ })) {
        if ($a -eq 'all') {
            # .claude/skills -> Claude Code (also read by Copilot and Cursor)
            # .agents/skills -> Codex, GitHub Copilot and Cursor
            $expanded.Add('claude'); $expanded.Add('agents')
        }
        elseif ($map[$scope].ContainsKey($a)) { $expanded.Add($a) }
        else { throw "Unknown agent '$a'. Use: all, claude, copilot, codex, cursor, agents." }
    }
    $expanded | ForEach-Object { Join-Path $base $map[$scope][$_] } | Select-Object -Unique
}

function Write-Change([string]$symbol, [string]$message, [string]$color = 'Gray') {
    $prefix = if ($DryRun) { '[dry-run] ' } else { '' }
    Write-Host ("{0}{1} {2}" -f $prefix, $symbol, $message) -ForegroundColor $color
}

# ---------- selection ----------
$available = @(Get-AvailableSkills)
if ($List) {
    $available | Sort-Object Category, Name | Format-Table Name, Category -AutoSize | Out-String | Write-Host
    return
}

$base = if ($Scope -eq 'user') { $HOME } else { (Resolve-Path -Path $Target).Path }

$selected = New-Object System.Collections.Generic.List[string]
switch ($Bundle) {
    'core'      { $available | Where-Object Category -eq 'core' | ForEach-Object { $selected.Add($_.Name) } }
    'backend'   { $available | Where-Object { $_.Category -eq 'core' -or $_.Name -eq 'backend' } | ForEach-Object { $selected.Add($_.Name) } }
    'frontend'  { $available | Where-Object { $_.Category -eq 'core' -or $_.Name -eq 'frontend' } | ForEach-Object { $selected.Add($_.Name) } }
    'fullstack' { $available | Where-Object { $_.Category -in @('core', 'domains') } | ForEach-Object { $selected.Add($_.Name) } }
    'all'       { $available | ForEach-Object { $selected.Add($_.Name) } }
    'none'      { }
}
$techList = @($Tech | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ })
if ($techList -contains 'auto') {
    if ($Scope -eq 'user') { throw "-Tech auto requires -Scope project." }
    $detected = @(Get-DetectedTechSkills $base)
    Write-Host ("Detected technologies: {0}" -f ($(if ($detected.Count) { $detected -join ', ' } else { '(none)' })))
    $techList = @($techList | Where-Object { $_ -ne 'auto' }) + $detected
}
foreach ($name in @($techList) + @($Skills | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ })) {
    if ($name -eq 'dotnet') { $name = 'modern-dotnet' }
    if (-not ($available | Where-Object Name -eq $name)) { throw "Unknown skill '$name'. Run with -List to see available skills." }
    $selected.Add($name)
}
$selected = @($selected | Select-Object -Unique)

# Uninstall without an explicit -Agent cleans every known agent folder.
$agentsForRun = if ($Uninstall -and -not $PSBoundParameters.ContainsKey('Agent')) { @('claude', 'copilot', 'codex', 'cursor') } else { $Agent }
$targetDirs = @(Resolve-AgentDirs $agentsForRun $Scope $base)
Write-Host ("clean-code-ai-toolkit {0} | {1} | scope={2} | base={3}" -f $Version, $(if ($Uninstall) { 'uninstall' } else { 'install' }), $Scope, $base)

$stats = @{ installed = 0; updated = 0; unchanged = 0; skipped = 0; removed = 0 }

foreach ($dir in $targetDirs) {
    Write-Host "`n$dir" -ForegroundColor Cyan

    if ($Uninstall) {
        if (-not (Test-Path $dir)) { Write-Change '=' 'nothing installed here'; continue }
        $names = if ($PSBoundParameters.ContainsKey('Bundle') -or $Skills.Count -or $techList.Count) { $selected } else { $available.Name }
        foreach ($name in $names) {
            $dest = Join-Path $dir $name
            if (-not (Test-Path $dest)) { continue }
            if (-not (Test-Path (Join-Path $dest $Marker))) { Write-Change '!' "$name (not installed by the toolkit, left untouched)" 'Yellow'; $stats.skipped++; continue }
            if (-not $DryRun) { Remove-Item -Recurse -Force $dest }
            Write-Change '-' "$name removed" 'Red'; $stats.removed++
        }
        if (-not $DryRun -and (Test-Path $dir) -and -not (Get-ChildItem $dir -Force)) {
            Remove-Item $dir
            $parent = Split-Path -Parent $dir   # e.g. .agents/ — remove only when left empty
            if ((Test-Path $parent) -and -not (Get-ChildItem $parent -Force) -and $parent -ne $base) { Remove-Item $parent }
        }
        continue
    }

    foreach ($name in $selected) {
        $source = ($available | Where-Object Name -eq $name).Path
        $dest = Join-Path $dir $name
        $sourceHash = Get-SkillHash $source
        $markerPath = Join-Path $dest $Marker
        $action = 'install'

        if (Test-Path $dest) {
            if (Test-Path $markerPath) {
                $info = Get-Content $markerPath -Raw | ConvertFrom-Json
                if ($info.hash -eq $sourceHash -and (Get-SkillHash $dest) -eq $sourceHash) {
                    Write-Change '=' "$name unchanged"; $stats.unchanged++; continue
                }
                $action = 'update'
            }
            elseif (-not $Force) {
                Write-Change '!' "$name exists and was not installed by the toolkit; skipped (use -Force to replace)" 'Yellow'
                $stats.skipped++; continue
            }
            else { $action = 'replace' }
        }

        if (-not $DryRun) {
            if ($action -eq 'replace') {
                $backupRoot = Join-Path (Split-Path -Parent $dir) '.clean-code-ai-toolkit-backups'
                New-Item -ItemType Directory -Force $backupRoot | Out-Null
                Move-Item $dest (Join-Path $backupRoot ("{0}-{1:yyyyMMddHHmmss}" -f $name, (Get-Date)))
            }
            elseif ($action -eq 'update') { Remove-Item -Recurse -Force $dest }
            New-Item -ItemType Directory -Force $dest | Out-Null
            Copy-Item -Path (Join-Path $source '*') -Destination $dest -Recurse -Force
            [ordered]@{ toolkit = 'clean-code-ai-toolkit'; version = $Version; skill = $name; hash = $sourceHash } |
                ConvertTo-Json | Set-Content -Path $markerPath -Encoding utf8
        }
        switch ($action) {
            'install' { Write-Change '+' "$name installed" 'Green'; $stats.installed++ }
            'update'  { Write-Change '~' "$name updated" 'Green'; $stats.updated++ }
            'replace' { Write-Change '~' "$name replaced (previous folder backed up)" 'Yellow'; $stats.updated++ }
        }
    }
}

# ---------- AGENTS.md block ----------
if ($WithAgentsMd -and $Scope -eq 'project') {
    $agentsMd = Join-Path $base 'AGENTS.md'
    $snippet = (Get-Content (Join-Path $RepoRoot 'integrations/agents-md-snippet.md') -Raw).Trim()
    $block = "$BlockStart`n$snippet`n$BlockEnd"
    $current = if (Test-Path $agentsMd) { Get-Content $agentsMd -Raw } else { '' }
    $pattern = [regex]::Escape($BlockStart) + '[\s\S]*?' + [regex]::Escape($BlockEnd)
    if ($Uninstall) { $new = [regex]::Replace($current, "\r?\n?$pattern\r?\n?", "`n").Trim() }
    elseif ($current -match $pattern) { $new = [regex]::Replace($current, $pattern, $block.Replace('$', '$$')) }
    else { $new = ($current.TrimEnd() + "`n`n" + $block).Trim() }
    if ($new.Trim() -ne $current.Trim()) {
        if (-not $DryRun) {
            if ($new) { Set-Content -Path $agentsMd -Value ($new + "`n") -Encoding utf8 } elseif (Test-Path $agentsMd) { Remove-Item $agentsMd }
        }
        Write-Change '~' "AGENTS.md toolkit block $(if ($Uninstall) { 'removed' } else { 'written' })" 'Green'
    }
    else { Write-Change '=' 'AGENTS.md unchanged' }
}

Write-Host ("`nSummary: {0} installed, {1} updated, {2} unchanged, {3} skipped, {4} removed{5}" -f `
        $stats.installed, $stats.updated, $stats.unchanged, $stats.skipped, $stats.removed, $(if ($DryRun) { ' (dry-run: nothing written)' } else { '' }))
