#requires -Version 5.1
[CmdletBinding()]
param(
    [string]$RepoRoot
)

if (-not $RepoRoot) { $RepoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath) }

$ErrorActionPreference = 'Stop'
$failures = New-Object System.Collections.Generic.List[string]
$validStatuses = @('draft', 'validated', 'implemented')
$acPattern = '[A-Z]+-AC-\d+'

function Get-Section {
    param([string[]]$Lines, [string]$Heading)

    $inside = $false
    $found = $false
    $body = New-Object System.Collections.Generic.List[string]
    foreach ($line in $Lines) {
        if ($line -match '^#{1,6}\s+(.+?)\s*$') {
            $inside = ($Matches[1] -eq $Heading)
            if ($inside) { $found = $true }
            continue
        }
        if ($inside) { $body.Add($line) }
    }
    if ($found) { return , $body.ToArray() }
    return $null
}

$specDir = Join-Path $RepoRoot 'docs/functional/specs'
$specs = @(Get-ChildItem -Path $specDir -Filter '*.md' -File -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -ne 'README.md' })
if ($specs.Count -eq 0) { $failures.Add("No specs found in $specDir") }

$specAcs = @{}
foreach ($spec in $specs) {
    $name = $spec.Name
    $lines = @(Get-Content -LiteralPath $spec.FullName)

    $meta = @{}
    if ($lines.Count -gt 0 -and $lines[0].Trim() -eq '---') {
        for ($i = 1; $i -lt $lines.Count -and $lines[$i].Trim() -ne '---'; $i++) {
            if ($lines[$i] -match '^(\w+):\s*(.*?)\s*$') { $meta[$Matches[1]] = $Matches[2] }
        }
    }
    else {
        $failures.Add("$name : missing YAML front matter")
    }

    if (-not $meta['status']) { $failures.Add("$name : front matter needs 'status'") }
    elseif ($validStatuses -notcontains $meta['status']) {
        $failures.Add("$name : status '$($meta['status'])' must be one of $($validStatuses -join '|')")
    }
    if (-not $meta['owner']) { $failures.Add("$name : front matter needs 'owner'") }

    $acSection = Get-Section -Lines $lines -Heading 'Acceptance criteria'
    if ($null -eq $acSection) { $failures.Add("$name : missing 'Acceptance criteria' section") }
    else {
        foreach ($line in $acSection) {
            foreach ($m in [regex]::Matches($line, $acPattern)) { $specAcs[$m.Value] = $name }
        }
    }

    if ($meta['status'] -in @('validated', 'implemented')) {
        $open = Get-Section -Lines $lines -Heading 'Open questions'
        $items = @($open | Where-Object { $_ -match '^\s*([-*+]|\d+\.)\s+\S' })
        if ($items.Count -gt 0) {
            $failures.Add("$name : status '$($meta['status'])' but $($items.Count) open question(s) remain")
        }
    }
    Write-Host "Spec $name : status=$($meta['status']) owner=$($meta['owner'])"
}

$testFiles = @(Get-ChildItem -Path (Join-Path $RepoRoot 'tests') -Filter '*.cs' -File -Recurse |
    Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' })
$testAcs = @{}
foreach ($file in $testFiles) {
    $text = Get-Content -LiteralPath $file.FullName -Raw
    foreach ($m in [regex]::Matches($text, 'Trait\(\s*"AC"\s*,\s*"([^"]+)"\s*\)')) {
        $testAcs[$m.Groups[1].Value] = $file.Name
    }
}

foreach ($ac in ($specAcs.Keys | Sort-Object)) {
    if ($testAcs.ContainsKey($ac)) { Write-Host "  OK       $ac covered in $($testAcs[$ac])" }
    else { $failures.Add("$ac ($($specAcs[$ac])) has no test with Trait(""AC"", ""$ac"")") }
}
foreach ($ac in ($testAcs.Keys | Sort-Object)) {
    if (-not $specAcs.ContainsKey($ac)) {
        $failures.Add("$ac is referenced in $($testAcs[$ac]) but not defined in any spec")
    }
}

if ($failures.Count -gt 0) {
    Write-Host ''
    Write-Host "check-specs FAILED with $($failures.Count) problem(s):" -ForegroundColor Red
    foreach ($f in $failures) { Write-Host "  - $f" -ForegroundColor Red }
    exit 1
}
Write-Host ''
Write-Host "check-specs passed: $($specAcs.Count) acceptance criteria, all covered." -ForegroundColor Green
exit 0
