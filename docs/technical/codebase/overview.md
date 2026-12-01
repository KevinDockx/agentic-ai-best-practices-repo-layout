# Codebase overview

The rules are in `.github/instructions/`; this page explains why they exist.

## Projects

| Project | Holds |
|---|---|
| `src/Contoso.OrderIntake.Core` | `Models.cs` (`PartnerOrder`, `OrderLine`, `Address`), `OrderValidator`, `BatchCsvParser`, `ErpOrderMapper` and ERP contracts, `OrderEvents.cs` (event types and payloads), `OrderQueueKeys`, `OrderJson` |
| `src/Contoso.OrderIntake.Functions` | The four functions, their service classes (`BatchProcessor`, `OrderForwarder`, `PartnerNotifier`), Azure adapters (`ServiceBusOrderQueue`, `EventGridOrderEvents`, `BlobBatchStore`), `FakeErpClient`, `Program.cs` |
| `tests/Contoso.OrderIntake.Tests` | xUnit tests per class, `Fakes.cs`, `TestData.cs` |

Solution: `ContosoOrderIntake.slnx`. Shared build settings: `Directory.Build.props` (net10.0, nullable,
warnings as errors). SDK pinned in `global.json`.

## Conventions and why

- **Thin triggers, logic in service classes.** Function classes only bind and delegate. Tests call
  `BatchProcessor`, `OrderForwarder` and `PartnerNotifier` directly, with fakes behind `IOrderQueue`,
  `IOrderEvents` and `IErpClient`. That's why the test suite needs no Functions host, no emulator and
  no Docker.
- **Core has no Azure dependencies.** Validation and mapping are the business logic; keeping them free
  of SDKs keeps them easy to test and to reuse in a second host.
- **One JSON setup.** `OrderJson.Options` (web defaults, camelCase) is used for the
  API, queue messages, events and callbacks, so the same order looks the same everywhere.
- **Keys in one place.** Session and message ids come only from `OrderQueueKeys`
  ([ADR 0002](../adr/0002-sessions-for-per-order-ordering.md)); a second implementation would break
  ordering or duplicate detection.
- **Errors decide retries.** `OrderForwarder` publishes a rejection for a 4xx and throws
  `ErpTransientException` otherwise, so Service Bus retries
  ([ADR 0001](../adr/0001-event-grid-for-facts-service-bus-for-work.md)).
- **`TimeProvider` for dates.** "Not in the past" depends on today; tests pin it with `FixedTime`.
- **Spec traceability.** Tests carry `Trait("AC", ...)` so `scripts/check-specs.ps1` can prove every
  acceptance criterion has a test.

## Partner-facing messages

The [partner communication guideline](../../functional/guidelines/partner-communication.md) maps to:

- API validation errors: `ValidationProblemDetails` from `ReceiveOrder`, keyed by field
  (`lines[0].quantity`), messages from `OrderValidator`.
- Batch rejections: the validator messages joined into one reason on `OrderRejected`.
- Callbacks: `PartnerCallback` in `PartnerNotifier`, posted to the `PartnerCallbacks:<partnerId>`
  setting.

## Configuration

| Setting | Used by |
|---|---|
| `AzureWebJobsStorage__accountName` | Functions host (host storage account) |
| `ServiceBus__fullyQualifiedNamespace` | `ServiceBusTrigger` and `ServiceBusClient` |
| `EventGrid__TopicEndpoint` | `EventGridPublisherClient` |
| `PartnerCallbacks__<partnerId>` | `PartnerNotifier` |
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Telemetry (set by Bicep) |

Template: `src/Contoso.OrderIntake.Functions/local.settings.example.json`.
