#requires -Version 5.1
<#
Checks the feature specs, the proposals and the test traceability.
Format: .github/instructions/specs.instructions.md. Template: docs/functional/specs/_template.md.
Runs on Windows PowerShell 5.1 and PowerShell 7, no modules.
#>
[CmdletBinding()]
param(
    [string]$RepoRoot
)

if (-not $RepoRoot) { $RepoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath) }

$ErrorActionPreference = 'Stop'
$failures = New-Object System.Collections.Generic.List[string]
$specStatuses = @('draft', 'validated', 'implemented')
$proposalStatuses = @('draft', 'validated')
$requiredSections = @('Purpose', 'Flow', 'Acceptance criteria', 'Out of scope', 'Open questions')
$deltaSections = @('Added', 'Modified', 'Removed')
$acMention = '\b[A-Z]{2,4}-AC-\d+\b'
$definitionPattern = '^- ([A-Z]{2,4}-AC-\d{2}): \S'
$proposedPattern = '^- ([A-Z]{2,4}-AC-\d{2}) \(proposed\): \S'
$listItemPattern = '^([-*+]|\d+[.)])\s+\S'
$listMarkerPattern = '^([-*+]|\d+[.)])\s+'

$specIds = @{}          # spec id -> spec file name
$definitions = @{}      # criterion id -> @{ File; Line }
$references = New-Object System.Collections.Generic.List[object]
$specsByName = @{}      # spec name (no extension) -> parsed spec

# ---------- Reporting ----------

function Add-Failure {
    param([string]$File, [int]$Line, [string]$Message)
    if ($Line -gt 0) { $script:failures.Add("${File}:$Line $Message") }
    else { $script:failures.Add("$File $Message") }
}

# ---------- Parsing ----------

function Read-Document {
    # Splits a markdown file into front matter, H1 titles and H2 sections. Headings inside code fences
    # are ignored. A section's Start and End are 0-based line indexes (End is exclusive).
    param([string]$Path, [string]$Label, [switch]$NoFrontMatter)

    $lines = [System.IO.File]::ReadAllLines($Path)
    $doc = @{
        Label     = $Label
        Lines     = $lines
        Meta      = @{}
        MetaLine  = @{}
        BodyStart = 0
        InFence   = New-Object 'bool[]' $lines.Length
        Titles    = New-Object System.Collections.Generic.List[object]
        Sections  = New-Object System.Collections.Generic.List[object]
        DefLines  = @{}
        Criteria  = New-Object System.Collections.Generic.List[string]
    }

    if (-not $NoFrontMatter) {
        if ($lines.Length -gt 0 -and $lines[0].Trim() -eq '---') {
            $end = -1
            for ($i = 1; $i -lt $lines.Length; $i++) {
                if ($lines[$i].Trim() -eq '---') { $end = $i; break }
                if ($lines[$i] -match '^(\w+):\s*(.*?)\s*$') {
                    $doc.Meta[$Matches[1]] = $Matches[2]
                    $doc.MetaLine[$Matches[1]] = $i + 1
                }
            }
            if ($end -lt 0) {
                Add-Failure $Label 1 'front matter is not closed with ---'
                $end = 0
            }
            $doc.BodyStart = $end + 1
        }
        else {
            Add-Failure $Label 1 'missing front matter (the first line must be ---)'
        }
    }

    $inFence = $false
    $current = $null
    for ($i = $doc.BodyStart; $i -lt $lines.Length; $i++) {
        $line = $lines[$i]
        if ($line -match '^\s*(```|~~~)') {
            $inFence = -not $inFence
            $doc.InFence[$i] = $true
            continue
        }
        if ($inFence) { $doc.InFence[$i] = $true; continue }

        if ($line -match '^#\s+(.+?)\s*$') {
            if ($current) { $current.End = $i; $current = $null }
            $doc.Titles.Add(@{ Line = $i + 1; Text = $Matches[1] })
        }
        elseif ($line -match '^##\s+(.+?)\s*$') {
            if ($current) { $current.End = $i }
            $current = @{ Name = $Matches[1]; Line = $i + 1; Start = $i + 1; End = $lines.Length }
            $doc.Sections.Add($current)
        }
    }
    return $doc
}

function Get-Section {
    param($Doc, [string]$Name)
    foreach ($section in $Doc.Sections) { if ($section.Name -ceq $Name) { return $section } }
    return $null
}

function Get-TopLevelItems {
    # Unindented list items of a section. Indented continuation lines belong to the item above.
    param($Doc, $Section)
    $items = New-Object System.Collections.Generic.List[object]
    if ($Section) {
        for ($i = $Section.Start; $i -lt $Section.End; $i++) {
            if ($Doc.InFence[$i]) { continue }
            if ($Doc.Lines[$i] -match $listItemPattern) {
                $items.Add(@{ Line = $i + 1; Text = $Doc.Lines[$i].TrimEnd() })
            }
        }
    }
    Write-Output -NoEnumerate $items
}

# ---------- Shared rules ----------

function Test-FrontMatterValue {
    param($Doc, [string]$Key, [string[]]$Allowed)
    $value = $Doc.Meta[$Key]
    $line = $Doc.MetaLine[$Key]
    if (-not $line) { $line = 1 }
    if (-not $value) { Add-Failure $Doc.Label $line "front matter needs '$Key'" }
    elseif ($Allowed -and ($Allowed -cnotcontains $value)) {
        Add-Failure $Doc.Label $line "$Key '$value' must be one of $($Allowed -join '|')"
    }
}

function Test-OpenQuestionsEmpty {
    param($Doc, [string]$Status)
    if ($Status -ne 'validated' -and $Status -ne 'implemented') { return }
    $section = Get-Section $Doc 'Open questions'
    foreach ($item in (Get-TopLevelItems $Doc $section)) {
        Add-Failure $Doc.Label $item.Line "status is '$Status' but an open question remains"
    }
}

function Test-SingleTitle {
    param($Doc)
    if ($Doc.Titles.Count -ne 1) {
        $line = 1
        if ($Doc.Titles.Count -gt 1) { $line = $Doc.Titles[1].Line }
        Add-Failure $Doc.Label $line "expected exactly one H1 title, found $($Doc.Titles.Count)"
    }
}

# ---------- Specs ----------

function Test-RequiredSections {
    param($Doc)
    $found = @()
    foreach ($name in $requiredSections) {
        $matching = @($Doc.Sections | Where-Object { $_.Name -ceq $name })
        if ($matching.Count -eq 0) { Add-Failure $Doc.Label 0 "missing required section '## $name'" }
        elseif ($matching.Count -gt 1) {
            Add-Failure $Doc.Label $matching[1].Line "duplicate section '## $name'"
        }
        else { $found += $matching[0] }
    }
    for ($i = 1; $i -lt $found.Count; $i++) {
        if ($found[$i].Line -lt $found[$i - 1].Line) {
            Add-Failure $Doc.Label $found[$i].Line (
                "section '## $($found[$i].Name)' is out of order; required order is " +
                ($requiredSections -join ', '))
            break
        }
    }
}

function Test-Criteria {
    param($Doc)
    $specId = $Doc.Meta['id']
    $section = Get-Section $Doc 'Acceptance criteria'
    foreach ($item in (Get-TopLevelItems $Doc $section)) {
        $m = [regex]::Match($item.Text, $definitionPattern)
        if (-not $m.Success) {
            Add-Failure $Doc.Label $item.Line (
                "list item in 'Acceptance criteria' is not a criterion definition " +
                "(expected '- <ID>-AC-nn: text')")
            continue
        }
        $id = $m.Groups[1].Value
        $Doc.DefLines[$item.Line] = $id
        $prefix = $id.Substring(0, $id.IndexOf('-AC-'))
        if ($specId -and $prefix -cne $specId) {
            Add-Failure $Doc.Label $item.Line "criterion $id must start with the spec id '$specId-AC-'"
        }
        if ($Doc.Criteria.Contains($id)) {
            Add-Failure $Doc.Label $item.Line "duplicate criterion $id"
        }
        elseif ($script:definitions.ContainsKey($id)) {
            $first = $script:definitions[$id]
            Add-Failure $Doc.Label $item.Line (
                "duplicate criterion $id (first defined in $($first.File):$($first.Line))")
        }
        else {
            $Doc.Criteria.Add($id)
            $script:definitions[$id] = @{ File = $Doc.Label; Line = $item.Line }
        }
    }
}

function Find-References {
    # Every criterion ID outside its own definition is a reference to a criterion defined somewhere.
    param($Doc)
    for ($i = $Doc.BodyStart; $i -lt $Doc.Lines.Length; $i++) {
        foreach ($m in [regex]::Matches($Doc.Lines[$i], $acMention)) {
            if ($Doc.DefLines.ContainsKey($i + 1) -and $m.Index -eq 2) { continue }
            $script:references.Add(@{ File = $Doc.Label; Line = $i + 1; Id = $m.Value })
        }
    }
}

function Test-Spec {
    param([System.IO.FileInfo]$File)
    $doc = Read-Document -Path $File.FullName -Label $File.Name

    $id = $doc.Meta['id']
    $idLine = $doc.MetaLine['id']
    if (-not $idLine) { $idLine = 1 }
    if (-not $id) { Add-Failure $doc.Label $idLine "front matter needs 'id'" }
    elseif ($id -cnotmatch '^[A-Z]{2,4}$') {
        Add-Failure $doc.Label $idLine "id '$id' must be 2 to 4 uppercase letters"
    }
    elseif ($script:specIds.ContainsKey($id)) {
        Add-Failure $doc.Label $idLine "duplicate spec id $id (also used by $($script:specIds[$id]))"
    }
    else { $script:specIds[$id] = $doc.Label }

    Test-FrontMatterValue $doc 'status' $specStatuses
    Test-FrontMatterValue $doc 'owner' $null
    Test-SingleTitle $doc
    Test-RequiredSections $doc
    Test-Criteria $doc
    Test-OpenQuestionsEmpty $doc $doc.Meta['status']
    Find-References $doc

    $script:specsByName[$File.BaseName] = $doc
    Write-Host "Spec $($doc.Label): id=$id status=$($doc.Meta['status']) owner=$($doc.Meta['owner'])"
}

function Test-References {
    foreach ($ref in $references) {
        if (-not $definitions.ContainsKey($ref.Id)) {
            Add-Failure $ref.File $ref.Line "reference to unknown criterion $($ref.Id)"
        }
    }
}

# ---------- Proposals ----------

function Test-DeltaItems {
    param($Doc, $Target)
    $targetSectionNames = @($Target.Sections | ForEach-Object { $_.Name })
    $targetId = $Target.Meta['id']
    $seenAdded = @{}
    foreach ($section in $Doc.Sections) {
        foreach ($item in (Get-TopLevelItems $Doc $section)) {
            $name = ($item.Text -replace $listMarkerPattern, '').Trim()
            if ($section.Name -ceq 'Added') {
                $m = [regex]::Match($item.Text, $proposedPattern)
                if (-not $m.Success) {
                    Add-Failure $Doc.Label $item.Line (
                        "item in 'Added' must look like '- <ID>-AC-nn (proposed): text'")
                    continue
                }
                $id = $m.Groups[1].Value
                $prefix = $id.Substring(0, $id.IndexOf('-AC-'))
                if ($prefix -cne $targetId) {
                    Add-Failure $Doc.Label $item.Line "proposed $id must start with '$targetId-AC-'"
                }
                if ($Target.Criteria.Contains($id)) {
                    Add-Failure $Doc.Label $item.Line "proposed $id already exists in $($Target.Label)"
                }
                if ($seenAdded.ContainsKey($id)) {
                    Add-Failure $Doc.Label $item.Line "duplicate proposed criterion $id"
                }
                $seenAdded[$id] = $true
            }
            elseif ($section.Name -ceq 'Modified') {
                if (($Target.Criteria -cnotcontains $name) -and ($targetSectionNames -cnotcontains $name)) {
                    Add-Failure $Doc.Label $item.Line (
                        "'$name' is not a criterion or a section of $($Target.Label)")
                }
            }
            elseif ($section.Name -ceq 'Removed') {
                if ($Target.Criteria -cnotcontains $name) {
                    Add-Failure $Doc.Label $item.Line "removed '$name' is not a criterion of $($Target.Label)"
                }
            }
        }
    }
}

function Test-Delta {
    param([string]$Path, [string]$Label)
    $doc = Read-Document -Path $Path -Label $Label -NoFrontMatter
    Test-SingleTitle $doc

    $actual = @($doc.Sections | ForEach-Object { $_.Name })
    if (($actual -join '|') -cne ($deltaSections -join '|')) {
        Add-Failure $Label 0 (
            "sections must be exactly $($deltaSections -join ', ') in that order (found: " +
            "$($actual -join ', '))")
    }

    $target = $null
    if ($doc.Titles.Count -ge 1) {
        $title = $doc.Titles[0]
        if ($title.Text -cmatch '^Delta: (\S+)$') {
            $target = $script:specsByName[$Matches[1]]
            if (-not $target) {
                Add-Failure $Label $title.Line "no spec docs/functional/specs/$($Matches[1]).md exists"
            }
        }
        else { Add-Failure $Label $title.Line "title must be '# Delta: <spec-name>'" }
    }
    if ($target) { Test-DeltaItems $doc $target }
}

function Test-Proposal {
    param([System.IO.DirectoryInfo]$Folder)
    $name = $Folder.Name

    $proposalPath = Join-Path $Folder.FullName 'proposal.md'
    if (Test-Path -LiteralPath $proposalPath) {
        $doc = Read-Document -Path $proposalPath -Label "$name/proposal.md"
        Test-FrontMatterValue $doc 'status' $proposalStatuses
        Test-FrontMatterValue $doc 'owner' $null
        Test-FrontMatterValue $doc 'workItem' $null
        $workItem = $doc.Meta['workItem']
        if ($workItem -and $workItem -cnotmatch '^https?://\S+$') {
            Add-Failure $doc.Label $doc.MetaLine['workItem'] "workItem '$workItem' must be a URL"
        }
        Test-OpenQuestionsEmpty $doc $doc.Meta['status']
    }
    else { Add-Failure "$name/proposal.md" 0 'is missing' }

    $deltaPath = Join-Path $Folder.FullName 'delta.md'
    if (Test-Path -LiteralPath $deltaPath) { Test-Delta -Path $deltaPath -Label "$name/delta.md" }
    else { Add-Failure "$name/delta.md" 0 'is missing' }

    Write-Host "Proposal $name"
}

# ---------- Traceability ----------

function Test-Traceability {
    $testDir = Join-Path $RepoRoot 'tests'
    $testFiles = @(Get-ChildItem -Path $testDir -Filter '*.cs' -File -Recurse -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' })
    $traits = @{}   # criterion id -> @{ File; Line }
    foreach ($file in $testFiles) {
        $lines = [System.IO.File]::ReadAllLines($file.FullName)
        for ($i = 0; $i -lt $lines.Length; $i++) {
            foreach ($m in [regex]::Matches($lines[$i], 'Trait\(\s*"AC"\s*,\s*"([^"]+)"\s*\)')) {
                $id = $m.Groups[1].Value
                if (-not $traits.ContainsKey($id)) { $traits[$id] = @{ File = $file.Name; Line = $i + 1 } }
                if (-not $script:definitions.ContainsKey($id)) {
                    Add-Failure $file.Name ($i + 1) "Trait references $id, which is not defined in any spec"
                }
            }
        }
    }
    foreach ($id in ($script:definitions.Keys | Sort-Object)) {
        $def = $script:definitions[$id]
        if ($traits.ContainsKey($id)) { Write-Host "  OK       $id covered in $($traits[$id].File)" }
        else { Add-Failure $def.File $def.Line "criterion $id has no test with Trait(""AC"", ""$id"")" }
    }
}

# ---------- Main ----------

$specDir = Join-Path $RepoRoot 'docs/functional/specs'
$specFiles = @(Get-ChildItem -Path $specDir -Filter '*.md' -File -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -ne 'README.md' -and -not $_.Name.StartsWith('_') } |
    Sort-Object Name)
if ($specFiles.Count -eq 0) { Add-Failure $specDir 0 'contains no specs' }
foreach ($file in $specFiles) { Test-Spec $file }
Test-References

$proposalDir = Join-Path $RepoRoot 'docs/functional/proposedspecs'
$proposalFolders = @(Get-ChildItem -Path $proposalDir -Directory -ErrorAction SilentlyContinue |
    Where-Object { -not $_.Name.StartsWith('_') } |
    Sort-Object Name)
foreach ($folder in $proposalFolders) { Test-Proposal $folder }

Test-Traceability

if ($failures.Count -gt 0) {
    Write-Host ''
    Write-Host "check-specs FAILED with $($failures.Count) problem(s):" -ForegroundColor Red
    foreach ($f in $failures) { Write-Host "  - $f" -ForegroundColor Red }
    exit 1
}
Write-Host ''
Write-Host ("check-specs passed: $($definitions.Count) acceptance criteria, all covered; " +
    "$($proposalFolders.Count) proposal(s) checked.") -ForegroundColor Green
exit 0
