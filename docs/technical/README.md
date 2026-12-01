# Technical documentation

How the system is built, run and secured. Owned by developers and architects. Taken together, this
folder is the technical specification; there's no technical document per feature.

| Folder | Holds |
|---|---|
| [architecture/](architecture/overview.md) | Components, message flow, diagram |
| [adr/](adr/) | Decisions with rationale: [0001](adr/0001-event-grid-for-facts-service-bus-for-work.md), [0002](adr/0002-sessions-for-per-order-ordering.md) |
| [codebase/](codebase/overview.md) | Projects, where things live, why the conventions are what they are |
| [development/](development/local-setup.md) | Local setup and running checks |
| [quality/](quality/security.md) | How security requirements are met |
| [operations/](operations/access-model.md) | Environments, access, [dead-letter runbook](operations/dead-letter-runbook.md) |
| [plans/](plans/) | Plans for changes in progress. Deleted when the change is merged. |

Rules for code and infrastructure aren't here: they're in `.github/instructions/`. This folder
explains them. Functional counterpart: [docs/functional](../functional/README.md).
