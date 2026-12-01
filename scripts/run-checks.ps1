#requires -Version 5.1
[CmdletBinding()]
param()

$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    function Invoke-Step {
        param([string]$Name, [scriptblock]$Action)
        Write-Host "==> $Name" -ForegroundColor Cyan
        & $Action
        if ($LASTEXITCODE -ne 0) {
            Write-Host "FAILED: $Name" -ForegroundColor Red
            exit 1
        }
    }

    Invoke-Step 'dotnet build' { dotnet build ContosoOrderIntake.slnx --nologo }
    Invoke-Step 'dotnet test' { dotnet test ContosoOrderIntake.slnx --nologo --no-build }
    Invoke-Step 'check-specs' { & (Join-Path $PSScriptRoot 'check-specs.ps1') }

    if (Get-Command az -ErrorAction SilentlyContinue) {
        Invoke-Step 'az bicep build' {
            az bicep build --file infra/main.bicep --stdout --only-show-errors | Out-Null
        }
    }
    else {
        Write-Warning 'az CLI not found: skipping the Bicep build.'
    }
    Write-Host 'All checks passed.' -ForegroundColor Green
}
finally {
    Pop-Location
}
exit 0
