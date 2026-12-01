# Review checklist

Used by Copilot code review on github.com and by the
[code-reviewer agent](.github/agents/code-reviewer.agent.md). Report findings only; skip what
`.editorconfig` and the build already enforce.

## Behavior and specs

- Behavior changes update `docs/functional/specs/` and the tests in the same pull request.
- New or changed tests carry the right `Trait("AC", ...)`; no AC ID is renumbered or reused.
- No code implements a proposal whose `proposal.md` still says `status: draft`.
- Rejection reasons and callbacks follow
  [partner communication](docs/functional/guidelines/partner-communication.md).

## Messaging

- Facts go on Event Grid, work goes on Service Bus
  ([ADR 0001](docs/technical/adr/0001-event-grid-for-facts-service-bus-for-work.md)).
- Session and message ids come from `OrderQueueKeys`
  ([ADR 0002](docs/technical/adr/0002-sessions-for-per-order-ordering.md)).
- Business rejections publish `OrderRejected`; transient failures throw so Service Bus retries.
  Nothing swallows an exception that should lead to a retry.
- Every intake channel validates before it queues.

## Security

- No secrets, keys, SAS tokens or connection strings. Managed identity and RBAC only.
- New role assignments are scoped to one resource and use the least privileged data role.
- No delivery addresses or full payloads in logs, exceptions or events.
- Callback URLs come from configuration, never from a request or event.
- Anything touching auth, identity, RBAC or partner data also gets the
  [security-reviewer agent](.github/agents/security-reviewer.agent.md) and a human reviewer.

## Infrastructure and operations

- Bicep follows [the infra rules](.github/instructions/bicep.instructions.md).
- A renamed function is also renamed in Bicep event subscriptions and in the KQL under
  `.github/skills/investigate-azure-issue/queries/`.
- A new app setting appears in `local.settings.example.json` and `infra/main.bicep`.

## Output

Group findings by severity (blocking, should fix, nit). Give file and line, what's wrong and why,
and a concrete fix. Say so when you found nothing.
