---
applyTo: "src/Contoso.OrderIntake.Functions/**"
---
- One class per function. The trigger only binds and delegates to a service class
  (`ReceiveOrder` to `IOrderQueue`, `ProcessBatchFile` to `BatchProcessor`, `ForwardOrder` to
  `OrderForwarder`, `NotifyPartner` to `PartnerNotifier`). Logic goes in the service class or in
  Core, so tests run without the Functions host.
- Register services in `Program.cs`. Azure clients use the shared `DefaultAzureCredential`.
- Connections are identity based (`ServiceBus__fullyQualifiedNamespace`,
  `AzureWebJobsStorage__accountName`). A new setting goes in `local.settings.example.json` and in the
  `appSettings` of `infra/main.bicep`.
- Validate with `OrderValidator` before anything is queued, on every intake channel.
- Queue orders only through `IOrderQueue`; session and message ids come from `OrderQueueKeys`.
- Business rejection: publish `OrderRejected` through `IOrderEvents`. Transient failure: throw, so
  Service Bus retries. Never complete or dead-letter messages by hand.
- Function names are referenced by Event Grid subscriptions in Bicep and by the KQL queries in
  `.github/skills/investigate-azure-issue/queries/`. Renaming a function means updating both.
- Don't log delivery addresses or full order payloads. Partner id and order reference are fine.
- Text a partner sees follows
  [partner communication](../../docs/functional/guidelines/partner-communication.md).
