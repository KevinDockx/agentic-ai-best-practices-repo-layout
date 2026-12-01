# Access model

Who and what can do what in Azure. The rule that ties it together: **an agent has exactly the access
of the identity it runs under.** Tool permissions in an agent file limit what it tries; RBAC limits
what it can do.

## Environments

One subscription per environment. Same Bicep, different `environment` parameter.

| Environment | Purpose | Data | Agent investigation |
|---|---|---|---|
| dev | Development, experiments | Test data | Runs read-only commands and KQL |
| tst | Automated and manual testing | Test data | Runs read-only commands and KQL |
| acc | Acceptance with partners | Partner test data, may contain real addresses | Runs read-only commands and KQL |
| prd | Production | Real partner orders and addresses | Writes KQL and commands; a human runs them |

## Identities

| Identity | Kind | Gets access through |
|---|---|---|
| Developer, operator | Human (Entra ID user) | Standing read roles plus eligible roles activated with PIM |
| Agent in VS Code or Copilot CLI | Whatever `az login` session it runs in, so your user | Your roles, including any PIM role you activated |
| Copilot cloud agent | Cloud sandbox or GitHub Actions runner | No Azure credentials; `copilot-setup-steps.yml` adds none |
| CI and deployment pipeline | Workload identity, OIDC federated credential per environment | Assigned roles; no stored secrets |
| Function app | System-assigned managed identity | Data roles in `infra/modules/roles.bicep` ([security](../quality/security.md)) |
| Event Grid topics | System-assigned managed identity | Write dead letters to host storage |

## Human roles per environment

| Role | dev | tst, acc | prd |
|---|---|---|---|
| Reader, Monitoring Reader, Log Analytics Reader | Standing | Standing | Eligible (PIM) |
| Azure Service Bus Data Receiver (peek dead letters) | Standing | Eligible (PIM) | Eligible (PIM), on-call only |
| Azure Service Bus Data Sender (resubmit) | Standing | Eligible (PIM) | Eligible (PIM), on-call only |
| Storage Blob Data Reader (dead-letter and batch blobs) | Standing | Eligible (PIM) | Eligible (PIM), on-call only |
| Contributor | Standing | None (pipeline deploys) | None (pipeline deploys) |

PIM activation is time-bound and per subscription, through the portal (or the ARM role assignment
schedule request API). Agents never activate roles.

## What each role allows

- **Reader**: see resources and settings, including queue counts (`az servicebus queue show`). No
  message contents, no logs.
- **Monitoring Reader**: platform metrics, like dead-lettered message counts.
- **Log Analytics Reader**: run KQL on `log-oi-<env>`, so all App Insights telemetry.
- **Azure Service Bus Data Receiver**: needed to peek the dead-letter queue. Reader, Monitoring Reader
  and Log Analytics Reader can't.
- **Azure Service Bus Data Sender**: put messages on the queue, so resubmit dead letters.

## Read access is data access

Read roles aren't harmless. Exception messages, dead-lettered messages and batch blobs can contain
delivery addresses, which are personal data. Whoever reads them, human or agent, summarizes instead
of copying them into issues, pull requests or chat. That's also why the agent doesn't run anything on
prd: a human decides what production data leaves the portal.

Investigation procedure: [investigate-azure-issue skill](../../../.github/skills/investigate-azure-issue/SKILL.md).
Recovery: [dead-letter runbook](dead-letter-runbook.md).
