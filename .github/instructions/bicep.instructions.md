---
applyTo: "infra/**"
---
- Names follow `<type>-${namePrefix}`, plus the `uniqueString` suffix where names must be globally
  unique. `namePrefix` is `<workload>-<environment>`; environments are dev, tst, acc and prd.
- No keys, SAS tokens, `listKeys()` or connection strings. Keep `disableLocalAuth: true` and
  `allowSharedKeyAccess: false`. The App Insights connection string is the only exception.
- Role assignments go in `modules/roles.bicep`: role definition ids in the `roles` variable,
  `guid(scope, principal, role)` as name, scoped to the single resource that needs it.
- The Service Bus namespace stays on Standard or higher: the `orders` queue needs sessions and
  duplicate detection. Both can only be set when the queue is created.
- Every Event Grid subscription dead-letters to `eventgrid-deadletter` with its resource identity.
- Event subscriptions target functions by name and need deployed code: keep
  `deployEventSubscriptions` false on a first deployment.
- Validate with `az bicep build --file infra/main.bicep --stdout`.
- Background: [security](../../docs/technical/quality/security.md).
