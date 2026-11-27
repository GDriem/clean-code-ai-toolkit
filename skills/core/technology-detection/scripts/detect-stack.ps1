#Requires -Version 7.0
<#
.SYNOPSIS
    Read-only technology inventory of a repository. Prints a Markdown summary.

.DESCRIPTION
    Scans the given path (default: current directory) up to -MaxDepth levels, skipping generated and
    vendored folders, and reports:
      - manifest/config files grouped by directory
      - detected ecosystems
      - key versions found with simple pattern matching
    The script never modifies files, installs packages or runs build tools.
    Results are hints: confirm important facts by reading the files.

.EXAMPLE
    pwsh ./detect-stack.ps1
    pwsh ./detect-stack.ps1 -Path ../my-repo -MaxDepth 3
#>
[CmdletBinding()]
param(
    [string]$Path = '.',
    [ValidateRange(0, 20)]
    [int]$MaxDepth = 4
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$ExcludedDirs = @('node_modules', 'bin', 'obj', '.git', 'dist', 'build', 'vendor', '.venv', 'venv',
    'target', '.idea', '.vs', '__pycache__', '.next', '.nuxt', 'coverage', '.gradle', 'out')

# File name patterns (wildcards allowed) considered manifests or relevant configuration.
$ManifestPatterns = @(
    '*.sln', '*.slnx', '*.csproj', '*.fsproj', '*.vbproj', 'global.json', 'Directory.Build.props',
    'Directory.Build.targets', 'Directory.Packages.props', 'NuGet.config', 'nuget.config',
    'package.json', 'package-lock.json', 'pnpm-lock.yaml', 'pnpm-workspace.yaml', 'yarn.lock',
    'bun.lockb', 'bun.lock', 'tsconfig.json', 'angular.json', 'nx.json', 'turbo.json', '.nvmrc',
    '.node-version', 'vite.config.*', 'next.config.*', 'nuxt.config.*', 'svelte.config.*',
    'vitest.config.*', 'jest.config.*', 'playwright.config.*', 'cypress.config.*',
    'pyproject.toml', 'requirements*.txt', 'setup.py', 'setup.cfg', 'Pipfile', 'poetry.lock',
    'uv.lock', '.python-version', 'pytest.ini', 'tox.ini',
    'go.mod', 'go.work', 'Cargo.toml', 'rust-toolchain.toml',
    'pom.xml', 'build.gradle', 'build.gradle.kts', 'settings.gradle', 'settings.gradle.kts',
    '.editorconfig', 'eslint.config.*', '.eslintrc*', '.prettierrc*', 'biome.json', 'ruff.toml',
    '.ruff.toml', '.golangci.yml', '.golangci.yaml', 'checkstyle.xml',
    'azure-pipelines.yml', '.gitlab-ci.yml', 'Jenkinsfile', 'Dockerfile', 'compose.yaml',
    'compose.yml', 'docker-compose.yml', 'docker-compose.yaml',
    'AGENTS.md', 'CLAUDE.md', 'copilot-instructions.md', '.pre-commit-config.yaml'
)

function Test-IsManifest([string]$name) {
    foreach ($pattern in $ManifestPatterns) {
        if ($name -like $pattern) { return $true }
    }
    return $false
}

function Get-RelativePath([string]$root, [string]$full) {
    $relative = [System.IO.Path]::GetRelativePath($root, $full)
    return ($relative -replace '\\', '/')
}

function Get-ManifestFile([string]$directory, [int]$depth) {
    $entries = @()
    try {
        $entries = Get-ChildItem -LiteralPath $directory -Force -ErrorAction Stop
    } catch {
        Write-Verbose "Skipping unreadable directory: $directory"
        return
    }
    foreach ($entry in $entries) {
        if ($entry.PSIsContainer) {
            $isExcluded = $ExcludedDirs -contains $entry.Name
            $isLink = [bool]($entry.Attributes -band [System.IO.FileAttributes]::ReparsePoint)
            if ($depth -lt $MaxDepth -and -not $isExcluded -and -not $isLink) {
                Get-ManifestFile -directory $entry.FullName -depth ($depth + 1)
            }
        } elseif (Test-IsManifest $entry.Name) {
            $entry
        }
    }
}

function Get-FileText([string]$file) {
    try { return [System.IO.File]::ReadAllText($file) } catch { return '' }
}

function Get-FirstMatch([string]$text, [string]$pattern) {
    $m = [regex]::Match($text, $pattern)
    if ($m.Success) { return $m.Groups[1].Value.Trim() }
    return $null
}

$root = (Resolve-Path -LiteralPath $Path).ProviderPath
$files = @(Get-ManifestFile -directory $root -depth 0)

# CI workflows live in a hidden folder with a generic extension; collect them explicitly.
$workflowDir = Join-Path $root '.github/workflows'
if (Test-Path -LiteralPath $workflowDir) {
    $files += @(Get-ChildItem -LiteralPath $workflowDir -File | Where-Object { $_.Extension -in '.yml', '.yaml' })
}
$cursorRules = Join-Path $root '.cursor/rules'
if (Test-Path -LiteralPath $cursorRules) {
    $files += @(Get-Item -LiteralPath $cursorRules)
}
$files = @($files | Sort-Object FullName -Unique)

$ecosystems = [ordered]@{}
$versions = [System.Collections.Generic.List[string]]::new()

function Add-Ecosystem([string]$name, [string]$evidence) {
    if (-not $ecosystems.Contains($name)) { $ecosystems[$name] = [System.Collections.Generic.List[string]]::new() }
    if (-not $ecosystems[$name].Contains($evidence)) { $ecosystems[$name].Add($evidence) }
}

foreach ($file in $files) {
    $rel = Get-RelativePath $root $file.FullName
    $name = $file.Name

    switch -Wildcard ($name) {
        '*.csproj' { Add-Ecosystem '.NET (C#)' $rel }
        '*.fsproj' { Add-Ecosystem '.NET (F#)' $rel }
        '*.vbproj' { Add-Ecosystem '.NET (VB)' $rel }
        '*.sln' { Add-Ecosystem '.NET solution' $rel }
        '*.slnx' { Add-Ecosystem '.NET solution' $rel }
        'package.json' { Add-Ecosystem 'JavaScript/Node' $rel }
        'tsconfig.json' { Add-Ecosystem 'TypeScript' $rel }
        'package-lock.json' { Add-Ecosystem 'Package manager: npm' $rel }
        'pnpm-lock.yaml' { Add-Ecosystem 'Package manager: pnpm' $rel }
        'yarn.lock' { Add-Ecosystem 'Package manager: Yarn' $rel }
        'bun.lock*' { Add-Ecosystem 'Package manager: Bun' $rel }
        'angular.json' { Add-Ecosystem 'Angular' $rel }
        'next.config.*' { Add-Ecosystem 'Next.js' $rel }
        'nuxt.config.*' { Add-Ecosystem 'Nuxt' $rel }
        'vite.config.*' { Add-Ecosystem 'Vite' $rel }
        'pyproject.toml' { Add-Ecosystem 'Python' $rel }
        'requirements*.txt' { Add-Ecosystem 'Python' $rel }
        'setup.py' { Add-Ecosystem 'Python' $rel }
        'Pipfile' { Add-Ecosystem 'Python' $rel }
        'poetry.lock' { Add-Ecosystem 'Package manager: Poetry' $rel }
        'uv.lock' { Add-Ecosystem 'Package manager: uv' $rel }
        'go.mod' { Add-Ecosystem 'Go' $rel }
        'Cargo.toml' { Add-Ecosystem 'Rust' $rel }
        'pom.xml' { Add-Ecosystem 'Java (Maven)' $rel }
        'build.gradle' { Add-Ecosystem 'Java/Kotlin (Gradle)' $rel }
        'build.gradle.kts' { Add-Ecosystem 'Java/Kotlin (Gradle)' $rel }
        'Dockerfile' { Add-Ecosystem 'Containers' $rel }
        'azure-pipelines.yml' { Add-Ecosystem 'CI: Azure Pipelines' $rel }
        '.gitlab-ci.yml' { Add-Ecosystem 'CI: GitLab' $rel }
        'Jenkinsfile' { Add-Ecosystem 'CI: Jenkins' $rel }
    }
    if ($rel -like '.github/workflows/*') { Add-Ecosystem 'CI: GitHub Actions' $rel }

    if ($file.PSIsContainer) { continue }
    $text = $null

    if ($name -like '*.??proj' -or $name -eq 'Directory.Build.props') {
        $text = Get-FileText $file.FullName
        $tfm = Get-FirstMatch $text '<TargetFrameworks?>\s*([^<]+)</TargetFrameworks?>'
        if ($tfm) { $versions.Add("``$rel``: TargetFramework = $tfm") }
        $sdk = Get-FirstMatch $text '<Project\s+Sdk="([^"]+)"'
        if ($sdk -and $sdk -ne 'Microsoft.NET.Sdk') { $versions.Add("``$rel``: Sdk = $sdk") }
    } elseif ($name -eq 'global.json') {
        $text = Get-FileText $file.FullName
        $v = Get-FirstMatch $text '"version"\s*:\s*"([^"]+)"'
        if ($v) { $versions.Add("``$rel``: .NET SDK = $v") }
    } elseif ($name -eq 'package.json') {
        $text = Get-FileText $file.FullName
        $engines = Get-FirstMatch $text '"engines"\s*:\s*\{([^}]*)\}'
        if ($engines) { $versions.Add("``$rel``: engines = " + ($engines -replace '\s+', ' ').Trim()) }
        $pm = Get-FirstMatch $text '"packageManager"\s*:\s*"([^"]+)"'
        if ($pm) { $versions.Add("``$rel``: packageManager = $pm") }
        $keyDeps = @('typescript', 'react', 'next', '@angular/core', 'vue', 'nuxt', 'svelte', 'express',
            'fastify', '@nestjs/core', 'vite', 'vitest', 'jest', '@playwright/test')
        $found = foreach ($dep in $keyDeps) {
            $depVersion = Get-FirstMatch $text ('"' + [regex]::Escape($dep) + '"\s*:\s*"([^"]+)"')
            if ($depVersion) { "$dep $depVersion" }
        }
        if ($found) { $versions.Add("``$rel``: " + ($found -join ', ')) }
    } elseif ($name -in @('.nvmrc', '.node-version', '.python-version')) {
        $text = (Get-FileText $file.FullName).Trim()
        if ($text) { $versions.Add("``$rel``: $text") }
    } elseif ($name -eq 'pyproject.toml') {
        $text = Get-FileText $file.FullName
        $py = Get-FirstMatch $text 'requires-python\s*=\s*"([^"]+)"'
        if (-not $py) { $py = Get-FirstMatch $text '(?m)^\s*python\s*=\s*"([^"]+)"' }
        if ($py) { $versions.Add("``$rel``: Python $py") }
    } elseif ($name -eq 'go.mod') {
        $text = Get-FileText $file.FullName
        $go = Get-FirstMatch $text '(?m)^go\s+(\S+)'
        if ($go) { $versions.Add("``$rel``: go $go") }
    } elseif ($name -eq 'Cargo.toml') {
        $text = Get-FileText $file.FullName
        $edition = Get-FirstMatch $text 'edition\s*=\s*"([^"]+)"'
        if ($edition) { $versions.Add("``$rel``: Rust edition $edition") }
    } elseif ($name -eq 'pom.xml') {
        $text = Get-FileText $file.FullName
        $java = Get-FirstMatch $text '<(?:maven\.compiler\.release|java\.version|maven\.compiler\.source)>\s*([^<]+)<'
        if ($java) { $versions.Add("``$rel``: Java $java") }
    } elseif ($name -like 'build.gradle*') {
        $text = Get-FileText $file.FullName
        $java = Get-FirstMatch $text 'JavaLanguageVersion\.of\(\s*(\d+)\s*\)'
        if (-not $java) { $java = Get-FirstMatch $text 'sourceCompatibility\s*=\s*(?:JavaVersion\.VERSION_)?[''"]?([\w.]+)' }
        if ($java) { $versions.Add("``$rel``: Java $java") }
    }
}

# ---- Output ----
Write-Output '# Technology Inventory'
Write-Output ''
Write-Output "- Root: ``$root``"
Write-Output "- Max depth: $MaxDepth"
Write-Output "- Excluded folders: $($ExcludedDirs -join ', ')"
Write-Output '- Note: pattern-based hints only; confirm by reading the files.'
Write-Output ''

Write-Output '## Manifest and config files by directory'
Write-Output ''
if ($files.Count -eq 0) {
    Write-Output '_No known manifest or config files found._'
} else {
    $groups = $files | Group-Object { $d = Get-RelativePath $root (Split-Path -Parent $_.FullName); if ($d -eq '.') { '(root)' } else { $d } } |
        Sort-Object @{ Expression = { $_.Name -ne '(root)' } }, Name
    foreach ($group in $groups) {
        $names = ($group.Group | ForEach-Object { $_.Name } | Sort-Object) -join ', '
        Write-Output "- **$($group.Name)**: $names"
    }
}
Write-Output ''

Write-Output '## Detected ecosystems'
Write-Output ''
if ($ecosystems.Count -eq 0) {
    Write-Output '_None detected._'
} else {
    foreach ($key in $ecosystems.Keys) {
        $evidence = $ecosystems[$key]
        $shown = ($evidence | Select-Object -First 5 | ForEach-Object { "``$_``" }) -join ', '
        $more = if ($evidence.Count -gt 5) { " (+$($evidence.Count - 5) more)" } else { '' }
        Write-Output "- **$key**: $shown$more"
    }
}
Write-Output ''

Write-Output '## Key versions'
Write-Output ''
if ($versions.Count -eq 0) {
    Write-Output '_No versions found (not pinned or not detectable by pattern)._'
} else {
    $versions | ForEach-Object { Write-Output "- $_" }
}
