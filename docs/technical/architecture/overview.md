# Architecture overview

Order intake is one Azure Functions app (.NET 10 isolated, Flex Consumption) between partners and the
ERP. It does work through Service Bus and announces facts through Event Grid
([ADR 0001](../adr/0001-event-grid-for-facts-service-bus-for-work.md)).

```mermaid
flowchart LR
    P[Partner] -->|POST order| RO[ReceiveOrder<br/>HTTP]
    P -->|upload CSV| BL[(Blob container<br/>partner-batches)]
    BL -->|BlobCreated| ST[Event Grid<br/>system topic]
    ST --> PB[ProcessBatchFile]
    RO -->|valid order| Q[[Service Bus queue<br/>orders, sessions]]
    PB -->|valid order| Q
    PB -->|invalid order| T
    Q --> FO[ForwardOrder]
    FO -->|submit| ERP[(ERP)]
    FO -->|accepted or rejected| T[Event Grid topic<br/>order events]
    T --> NP[NotifyPartner]
    NP -->|callback| P
```

## Flow

1. **Intake.** `ReceiveOrder` (HTTP, `POST /api/partners/{partnerId}/orders`) validates the order and
   answers 400 with problem details or 202. Batch files land in `partner-batches/<partnerId>/*.csv`
   on the data storage account; the storage system topic delivers `BlobCreated` to
   `ProcessBatchFile`, which parses and validates each order. Invalid batch orders are published as
   `OrderRejected` straight away.
2. **Work.** Valid orders go to the `orders` queue with session id `partnerId:partnerOrderRef` and
   message id `partnerId:partnerOrderRef:type`
   ([ADR 0002](../adr/0002-sessions-for-per-order-ordering.md)).
3. **ERP.** `ForwardOrder` maps the order to the ERP format and submits it. 2xx publishes
   `OrderAccepted`, 4xx publishes `OrderRejected`, anything else throws so Service Bus retries. After
   5 deliveries the message is dead-lettered ([runbook](../operations/dead-letter-runbook.md)).
   The ERP is a fake (`FakeErpClient`) in this repository.
4. **Facts.** Outcomes are CloudEvents (`Contoso.OrderIntake.OrderAccepted`,
   `Contoso.OrderIntake.OrderRejected`) on the custom topic, subject
   `partners/<partnerId>/orders/<partnerOrderRef>`.
5. **Callback.** The `notify-partner` subscription delivers outcomes to `NotifyPartner`, which posts
   the callback to the URL configured for that partner. Failed deliveries are retried by Event Grid
   and then dead-lettered to the `eventgrid-deadletter` container.

## Components

| Component | Bicep | Notes |
|---|---|---|
| Function app `func-oi-<env>-<suffix>` | `infra/main.bicep` | System-assigned identity, identity-based connections |
| Service Bus `sb-oi-<env>-<suffix>` | `infra/modules/messaging.bicep` | Standard, local auth off, queue `orders` |
| Event Grid topic `evgt-oi-<env>-order-events-<suffix>` | `infra/modules/messaging.bicep` | CloudEvents schema, local auth off |
| Event Grid system topic `evgst-oi-<env>-batches` | `infra/main.bicep` | Source: data storage account |
| Storage, data and host | `infra/main.bicep` | Shared keys off. Host account holds the deployment package and Event Grid dead letters |
| App Insights `appi-oi-<env>`, workspace `log-oi-<env>` | `infra/main.bicep` | Workspace-based, 30 days retention |

Security and roles: [security](../quality/security.md).
