# Local setup

No Docker and no emulators. Tests use fakes, so building and testing needs only the .NET SDK.

## Prerequisites

- .NET SDK 10.0.100 or a later feature band (`global.json`).
- PowerShell 5.1 or 7 for the scripts.
- Azure CLI with Bicep (`az bicep install`) for the Bicep build. `run-checks.ps1` skips that step with
  a warning when `az` isn't installed.
- Azure Functions Core Tools v4, only if you want to run the function app locally.

## Run the checks

From the repository root:

```powershell
powershell -File scripts\run-checks.ps1
```

It runs `dotnet build`, `dotnet test`, `scripts\check-specs.ps1` and `az bicep build`, and stops at the
first failure. CI (`.github/workflows/ci.yml`) runs the same steps.

## Run the function app locally

All connections are identity based, so the app talks to real Azure resources in dev with your own
`az login` identity.

1. Deploy `infra/main.bicep` to a dev resource group, or ask for an existing one.
2. Give your user the data roles the function identity has (see
   [security](../quality/security.md)) on those resources.
3. Copy `src/Contoso.OrderIntake.Functions/local.settings.example.json` to `local.settings.json`
   (ignored by Git) and fill in the names.
4. `az login`, then `func start` in `src/Contoso.OrderIntake.Functions`.
5. Post the sample order:

```powershell
curl.exe -X POST "http://localhost:7071/api/partners/acme-installers/orders" `
  -H "Content-Type: application/json" --data-binary "@samples/order.json"
```

Batch files and callbacks need the Event Grid subscriptions, which can't target a local function app.
Test those flows with the unit tests or in dev.
