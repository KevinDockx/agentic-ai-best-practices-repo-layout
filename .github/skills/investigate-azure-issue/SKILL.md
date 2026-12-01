---
name: investigate-azure-issue
description: Investigate failed order intake in Azure (failed function invocations, exceptions, dead letters, Event Grid delivery failures, tracing one partner order) with read-only az CLI and KQL against Application Insights.
---
# Investigate an Azure issue

Read-only. Environment rules (what may run where, prd is KQL only) are in the
[azure-investigator agent](../../agents/azure-investigator.agent.md); access per role is in the
[access model](../../../docs/technical/operations/access-model.md).

## Resources

`namePrefix` is `oi-<env>`. Names with a suffix end in `uniqueString(resourceGroup().id)`; list
them with `az resource list -g <rg> -o table`.

| What | Name |
|---|---|
| Function app | `func-oi-<env>-<suffix>` with `ReceiveOrder`, `ProcessBatchFile`, `ForwardOrder`, `NotifyPartner` |
| App Insights / workspace | `appi-oi-<env>` / `log-oi-<env>` |
| Service Bus | `sb-oi-<env>-<suffix>`, session queue `orders` (max delivery count 5) |
| Event Grid | custom topic `evgt-oi-<env>-order-events-<suffix>` (subscription `notify-partner`), system topic `evgst-oi-<env>-batches` (subscription `process-batch-file`) |
| Storage | host account `stoi<env>h...` with container `eventgrid-deadletter`; data account `stoi<env>d...` with `partner-batches` |

## Steps

1. Confirm the environment and subscription (`az account show`).
2. Get the workspace id:
   `az monitor log-analytics workspace show -g <rg> -n log-oi-<env> --query customerId -o tsv`.
3. Start broad, then narrow. Run a query with
   `az monitor log-analytics query -w <workspace-id> --analytics-query "@<file>.kql" -t P1D`, or hand
   the query to a human on prd.
   - [failed-invocations.kql](queries/failed-invocations.kql): failures per function.
   - [exceptions-by-operation.kql](queries/exceptions-by-operation.kql): exception types and messages.
   - [dead-letter-count.kql](queries/dead-letter-count.kql): dead-lettered messages over time.
   - [eventgrid-delivery-failures.kql](queries/eventgrid-delivery-failures.kql): failed and
     dead-lettered event deliveries.
   - [trace-order.kql](queries/trace-order.kql): everything for one `partnerOrderRef`.
4. Check current queue state: `az servicebus queue show -g <rg> --namespace-name <sb> -n orders
   --query countDetails`.
5. Map the cause to code: `ForwardOrder` failures start in `OrderForwarder` and `ErpOrderMapper`,
   `NotifyPartner` failures in `PartnerNotifier`, `ProcessBatchFile` in `BatchProcessor`. Check the
   spec in `docs/functional/specs/` for the expected behavior.
6. Report: what happened, evidence, likely cause, proposed fix. Recovery of dead letters is a human
   step in the [dead-letter runbook](../../../docs/technical/operations/dead-letter-runbook.md).

The metric queries read `AzureMetrics`. The infra sends Service Bus and Event Grid metrics to
`log-oi-<env>` through diagnostic settings. For near real-time values, use
`az monitor metrics list` from [allowed-commands.md](allowed-commands.md).
