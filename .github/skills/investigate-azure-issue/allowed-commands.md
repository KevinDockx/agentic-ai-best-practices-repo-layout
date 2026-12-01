# Allowed az commands (read-only)

Only these, only on dev, tst and acc. On prd, write them out for a human. Anything else, including
any `create`, `update`, `delete`, `set`, `purge`, `restart`, `start`, `stop`, `deploy`,
`role assignment`, `az rest` and `az functionapp config appsettings list`, is not allowed.

| Purpose | Command | Role needed |
|---|---|---|
| Confirm context | `az account show` | none |
| Find resources | `az resource list -g <rg> -o table` | Reader |
| Function app state | `az functionapp show -g <rg> -n <func>` | Reader |
| Functions in the app | `az functionapp function list -g <rg> -n <func> -o table` | Reader |
| Workspace id | `az monitor log-analytics workspace show -g <rg> -n log-oi-<env> --query customerId` | Reader |
| Run KQL | `az monitor log-analytics query -w <workspace-id> --analytics-query "<kql>" -t P1D` | Log Analytics Reader |
| Queue counts (incl. dead letters) | `az servicebus queue show -g <rg> --namespace-name <sb> -n orders --query countDetails` | Reader |
| Dead-letter metric | `az monitor metrics list --resource <sb-resource-id> --metrics DeadletteredMessages --interval PT1H` | Monitoring Reader |
| Event Grid metrics | `az monitor metrics list --resource <topic-resource-id> --metrics DeliveryAttemptFailCount DeadLetteredCount` | Monitoring Reader |
| Topic subscriptions | `az eventgrid event-subscription list --source-resource-id <topic-resource-id>` | Reader |
| System topic subscriptions | `az eventgrid system-topic event-subscription list -g <rg> --system-topic-name <evgst>` | Reader |
| Event Grid dead-letter blobs (names only) | `az storage blob list --account-name <host-storage> -c eventgrid-deadletter --auth-mode login --query "[].name"` | Storage Blob Data Reader |

Reading message or blob contents isn't on this list: they hold delivery addresses. See the
[access model](../../../docs/technical/operations/access-model.md).
