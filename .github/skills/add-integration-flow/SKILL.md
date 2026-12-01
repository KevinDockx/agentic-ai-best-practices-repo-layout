---
name: add-integration-flow
description: Add a new intake channel or integration flow to order intake (new trigger function, contract, validation, tests with AC traits, Bicep, spec update). Use when a task adds a trigger, a message type or a new partner-facing flow.
---
# Add an integration flow

Rules live in the scoped instructions; this is the order of work. Representative code:
`ProcessBatchFile.cs` plus `BatchProcessor.cs` for an Event Grid trigger, `ForwardOrder.cs` plus
`OrderForwarder.cs` for a Service Bus trigger, `ReceiveOrder.cs` for HTTP.

1. **Spec first.** Find the validated proposal in `docs/functional/proposedspecs/` or the spec in
   `docs/functional/specs/` that describes the flow. No validated description: stop and ask. Note
   the AC IDs you're implementing.
2. **Decide the transport.** Must it be processed, in order, never lost: Service Bus. Is it a fact
   others may react to: Event Grid. See
   [ADR 0001](../../../docs/technical/adr/0001-event-grid-for-facts-service-bus-for-work.md) and
   [ADR 0002](../../../docs/technical/adr/0002-sessions-for-per-order-ordering.md).
3. **Contract.** Data types in `src/Contoso.OrderIntake.Core` (records, next to `Models.cs` or
   `OrderEvents.cs`). New event types get a constant in `OrderEventTypes` with the
   `Contoso.OrderIntake.` prefix.
4. **Validation.** Reuse or extend `OrderValidator`. Messages follow
   [partner communication](../../../docs/functional/guidelines/partner-communication.md).
5. **Service class.** Logic in a class in the Functions project behind interfaces that already have
   fakes (`IOrderQueue`, `IOrderEvents`, `IErpClient`). Register it in `Program.cs`.
6. **Trigger.** A thin function class that binds and delegates. Identity-based connections only.
7. **Tests.** In `tests/Contoso.OrderIntake.Tests`, one or more tests per AC ID with
   `[Trait("AC", "...")]`. Use `Fakes.cs`, `TestData.cs` and `FixedTime`.
8. **Infrastructure.** Queue, topic, subscription or container in `infra/main.bicep` or
   `infra/modules/messaging.bicep`; role assignments for the function identity in
   `infra/modules/roles.bicep`; new app settings in `main.bicep` and
   `local.settings.example.json`. Event subscriptions get a dead-letter destination.
9. **Docs.** Promote the proposal delta into the spec (keep AC IDs, drop `(proposed)`), update
   `docs/functional/specs/README.md` (a new spec starts from `specs/_template.md`), the
   [architecture overview](../../../docs/technical/architecture/overview.md) and, if a function name
   is new, the queries in `.github/skills/investigate-azure-issue/queries/`. Delete the proposal
   folder and its plan in `docs/technical/plans/`.
10. **Check.** `powershell -File scripts/run-checks.ps1` passes.
