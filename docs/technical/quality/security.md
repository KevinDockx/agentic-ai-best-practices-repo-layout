# Security

How order intake meets the security and privacy rules. Infra rules:
[bicep instructions](../../../.github/instructions/bicep.instructions.md). Who may access what:
[access model](../operations/access-model.md).

## Identity, no secrets

- The function app has a system-assigned managed identity and uses `DefaultAzureCredential` for
  Service Bus, Event Grid and Storage.
- Local auth is off: `disableLocalAuth` on Service Bus and the order events topic,
  `allowSharedKeyAccess: false` on both storage accounts. There are no connection strings or keys to
  leak. The App Insights connection string is an ingestion endpoint, not a secret.
- Event Grid writes dead letters with its own system-assigned identity.
- CI holds no Azure credentials. A deployment pipeline uses OIDC federation
  (`permissions: id-token: write`); the client, tenant and subscription ids it stores are
  identifiers, not secrets.

## Roles per component

Defined in `infra/modules/roles.bicep`, each scoped to one resource.

| Principal | Role | Scope | Why |
|---|---|---|---|
| Function app | Azure Service Bus Data Sender | Service Bus namespace | Queue orders |
| Function app | Azure Service Bus Data Receiver | Service Bus namespace | `ForwardOrder` trigger |
| Function app | EventGrid Data Sender | Order events topic | Publish outcomes |
| Function app | Storage Blob Data Reader | Data storage | Read batch files |
| Function app | Storage Blob Data Owner, Queue and Table Data Contributor | Host storage | Functions runtime and deployment package |
| Order events topic, batch system topic | Storage Blob Data Contributor | Host storage | Write dead letters |

## Input

- Partners call `ReceiveOrder` with a function key (`AuthorizationLevel.Function`). The route `partnerId` must match the body.
- Every channel runs `OrderValidator` before queueing. Batch files are only accepted from
  `partner-batches/<partnerId>/*.csv`, enforced by the event subscription filter and `BlobSubject`.
- Callback URLs come from configuration per partner, never from the event or request, so nobody can
  make the app call an arbitrary URL.

## Personal data

Delivery addresses can identify a person. They're in queue messages, dead letters, batch blobs and
can show up in exception messages. Logs only carry partner ids, order references and counts.
Callbacks and events don't carry addresses. Telemetry is kept 30 days.
