# Agentic AI best practices: repository layout

Hi there! This repository goes with a knowledge sharing session I gave at Inetum about how you actually work with AI agents on a real project. I didn't want a toy prompt in an empty folder, so this is a codebase with specs, infrastructure, tests, reviews, and an Azure subscription that the agent may or may not be allowed to touch.

So it's two things at once. It's a small but working integration project, and it's an example of how I'd lay out a repository so that both people and agents can find their way around in it. The explanation of the "why" lives in [guide/](guide/README.md). Everything else is the project itself.

## The scenario

Contoso Technical Supplies is a technical wholesaler: sanitary, heating, and electrical supplies. Its partners (installers, DIY chains, and webshops in Belgium, the Netherlands, Luxembourg, and France) send in orders, and this repository handles that partner order intake:

- Partners post an order to an HTTP API, or drop a CSV batch file in Blob Storage. Event Grid picks up the new blob and triggers the batch processor.
- Every order becomes a message on a Service Bus queue, with one session per partner order, so messages for the same order are processed in sequence.
- A function forwards the order to the ERP (a fake one in this repo), and publishes the outcome as a fact on an Event Grid custom topic.
- Another function picks up that fact and calls the partner back.

There's one design rule you'll see coming back everywhere: Event Grid carries facts (something happened, and whoever is interested can react), and Service Bus carries work (something must be processed, in order, and never lost). The reasoning is in [ADR 0001](docs/technical/adr/0001-event-grid-for-facts-service-bus-for-work.md).

## A quick tour

| Where | What you'll find |
|---|---|
| [AGENTS.md](AGENTS.md) | The always-loaded map for agents: where things live, how to build and test |
| [.github/copilot-instructions.md](.github/copilot-instructions.md) | A short pointer to AGENTS.md, for tools that look here first |
| [.github/instructions/](.github/instructions/) | Scoped rules for C#, Functions, Bicep, specs, and tests, each with an `applyTo` glob |
| [.github/agents/](.github/agents/) | Custom agents for code review, security, Azure investigation, specifications, and focused Bicep changes |
| [.github/skills/](.github/skills/) | Project procedures and adapted community skills for Azure investigation, integration work, C# async, xUnit, and Bicep preflight |
| [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) | Pinned sources, adaptation notes, and licence terms for community customizations |
| [REVIEW.md](REVIEW.md) | The review checklist, used by Copilot code review on github.com and by the code reviewer agent |
| [docs/functional/](docs/functional/README.md) | What the system does, in business language: glossary, business rules, specs, and proposals |
| [docs/technical/](docs/technical/README.md) | How it's built: architecture, ADRs, codebase notes, security, operations, plans |
| `src/` | The Azure Functions app (`Contoso.OrderIntake.Functions`) and its core logic (`Contoso.OrderIntake.Core`) |
| `tests/` | xUnit tests, tagged with the acceptance criteria they cover |
| `infra/` | Bicep for the whole thing, managed identity and RBAC included |
| `scripts/` | Build, test, and spec checks that people, agents, and CI all run the same way |
| [guide/](guide/README.md) | The human explanation of all of the above. Agents are told to ignore it. |

## Running the checks

You'll need the .NET 10 SDK and PowerShell. The Azure CLI is optional: if it's installed, the Bicep build runs too. No Docker, no emulators; the tests use fakes.

```powershell
pwsh scripts/run-checks.ps1
```

That builds the solution, runs the tests, runs [scripts/check-specs.ps1](scripts/check-specs.ps1) (which checks that every acceptance criterion in the specs has a test, and the other way around), and builds the Bicep. CI in [.github/workflows/ci.yml](.github/workflows/ci.yml) runs the same steps. More on local setup in [docs/technical/development/local-setup.md](docs/technical/development/local-setup.md).

## Where to start reading

If you're here for the repository layout, start with [guide/01-repository-layout.md](guide/01-repository-layout.md) and keep going from there. If you're mainly interested in what happens when an agent gets access to Azure, jump to [guide/05-agents-on-github-and-azure.md](guide/05-agents-on-github-and-azure.md). That's the one people usually have the most questions about.

A word of warning: none of this is set in stone. Copilot features, agent capabilities, and even file conventions change every few months. What's in here was checked against the documentation in December 2026. [guide/06-staying-current.md](guide/06-staying-current.md) has a few tips on keeping up.
