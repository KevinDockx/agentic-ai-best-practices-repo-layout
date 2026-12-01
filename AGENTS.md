# Contoso partner order intake

Partners send orders (HTTP API or batch CSV). Orders go through a Service Bus queue to the ERP; the
outcome is published on Event Grid and sent back to the partner as a callback. Azure Functions
(.NET 10 isolated), xUnit, Bicep.

## Commands

- All checks (build, test, spec check, Bicep build): `powershell -File scripts/run-checks.ps1`
- Build: `dotnet build ContosoOrderIntake.slnx`
- Test: `dotnet test ContosoOrderIntake.slnx`
- Spec and test traceability only: `powershell -File scripts/check-specs.ps1`
- Bicep only: `az bicep build --file infra/main.bicep --stdout`

Run `scripts/run-checks.ps1` before you call a change done. Tests need no Azure and no Docker.

## Where things live

- `src/Contoso.OrderIntake.Core/`: models, validation, ERP mapping. No Azure SDKs.
- `src/Contoso.OrderIntake.Functions/`: function triggers and Azure adapters.
- `tests/Contoso.OrderIntake.Tests/`: xUnit tests with fakes.
- `infra/`: Bicep (`main.bicep`, `modules/`). `samples/`: example order JSON and batch CSV.
- Current behavior per feature: `docs/functional/specs/`
- Glossary and business rules: `docs/functional/domain/`
- Partner-facing wording: `docs/functional/guidelines/`
- Proposals: `docs/functional/proposedspecs/`. Ignore unless the task names one. Never implement a
  proposal with status `draft`.
- Architecture, ADRs, codebase, quality, operations: `docs/technical/`
- Implementation plans: `docs/technical/plans/`
- Review checklist: `REVIEW.md`
- `guide/`: human explanation of how this repository is organized. Not project context; ignore it.

## Rules

- Event Grid carries facts, Service Bus carries work. See
  [ADR 0001](docs/technical/adr/0001-event-grid-for-facts-service-bus-for-work.md).
- A behavior change updates the spec and its tests in the same pull request.
- No secrets, keys or connection strings anywhere. Managed identity only.
