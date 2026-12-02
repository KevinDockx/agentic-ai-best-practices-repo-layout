# Repository layout

When you ask an agent to do something in a repository, it works with whatever context it can reach. A colleague who's unsure about a business rule can walk over and ask. An agent usually can't, so it reads what's there: instructions, specs, docs, code, tests. That's why I treat a repository as two things at the same time. It's a workspace for developers, and it's the main context source for the agents working next to them.

The layout of this repository follows from one question: how does a given piece of knowledge reach the model?

## How context reaches an agent

I think of it as a ladder with four steps.

**Always loaded.** [AGENTS.md](../AGENTS.md), [.github/copilot-instructions.md](../.github/copilot-instructions.md), and the scoped files in `.github/instructions/` are sent along with every matching request. The agent doesn't need to find them. A scoped file like [.github/instructions/bicep.instructions.md](../.github/instructions/bicep.instructions.md) only applies to files matching its `applyTo` glob (`infra/**` in that case), so the Bicep rules don't get sent when you're editing a C# test.

**Discoverable.** Everything under [docs/](../docs/functional/README.md) is in the repository, so an agent can search and read it when a task makes it relevant. Nobody needs to paste the glossary into a prompt. Mind you, "can find it" doesn't mean "will find it". An agent adding a rejection reason has no particular reason to open [docs/functional/guidelines/partner-communication.md](../docs/functional/guidelines/partner-communication.md) unless something points it there.

**Invoked on demand.** Custom agents in `.github/agents/` and skills in `.github/skills/` are loaded when you pick them, or when the tool decides the task needs them. The [add-integration-flow skill](../.github/skills/add-integration-flow/SKILL.md) is a good example: it walks through adding a new trigger function, its contract, validation, tests, Bicep, and the spec update. That's far too long to send with every request, and you only need it a few times a year.

You don't have to author every useful skill yourself. This repository adapts a few focused entries from [GitHub's Awesome Copilot collection](../THIRD-PARTY-NOTICES.md): C# async guidance, xUnit guidance, an Azure Bicep preflight skill, and a Bicep specialist agent. They were checked against this codebase and trimmed where the upstream defaults didn't fit. For example, the xUnit skill points to our test fakes and acceptance-criteria traits; the Bicep preflight allows a local build and an explicitly requested `what-if`, but never deployment. The notice pins the exact upstream commit and records the licence. Review updates deliberately rather than pulling community content in blindly.

**Gated behind a tool.** Anything outside the repository, like a work item, a log in Azure, or a wiki page, only exists for the agent if it has a tool to fetch it. Investigating a dead-lettered order in Azure is that kind of task, which is why the [investigate-azure-issue skill](../.github/skills/investigate-azure-issue/SKILL.md) brings its own KQL queries and a list of allowed commands.

Once you see that ladder, most layout decisions become a lot easier. If the agent must respect something on every task, it's an instruction. If it needs to be reachable when it's relevant, it's a file in `docs/`, ideally with a pointer to it from a scoped instruction. If it's a procedure, it's a skill.

## One home per rule

This is the part I care about most, because it's where most repositories go wrong after a few months. Instructions, skills, and docs overlap easily, and once the same rule lives in two places, those two places drift apart. An agent that loads both gets contradictory guidance and picks one, and you won't know which.

So every piece of knowledge gets one home, and the other places link to it:

- The rule itself, in a line or two, goes in an instruction file. [.github/instructions/tests.instructions.md](../.github/instructions/tests.instructions.md) says every test that covers an acceptance criterion carries a `Trait("AC", ...)` attribute.
- The procedure goes in a skill.
- The reasoning goes in [docs/technical/codebase/overview.md](../docs/technical/codebase/overview.md) or an ADR. Why do we use sessions on the orders queue? [ADR 0002](../docs/technical/adr/0002-sessions-for-per-order-ordering.md) explains it, so an instruction only needs to state the rule.

The review checklist is another example. Both Copilot code review on github.com and the custom [code reviewer agent](../.github/agents/code-reviewer.agent.md) need it. Instead of copying it into the agent file, it lives in [REVIEW.md](../REVIEW.md), which code review on github.com picks up by itself, and the agent file points to it.

[.github/copilot-instructions.md](../.github/copilot-instructions.md) follows the same idea. It's tiny and points to `AGENTS.md`, because `AGENTS.md` is the cross-tool option and I want one primary home for always-on rules. If your team only uses Copilot, you could do it the other way around. Just don't maintain both.

## A map in AGENTS.md

`AGENTS.md` is always loaded, so it's the right place for a map: where specs live, where ADRs live, which folder holds proposals that should be ignored unless the task names one, and how to build and test. It points to folders instead of summarizing what's in them, because every line costs tokens on every single request.

It also tells agents to ignore `guide/`. This folder explains the repository to you; it doesn't describe the order intake system. Be careful though: that line asks agents to skip the folder, but nothing enforces it. An agent that searches the whole repository can still stumble on these pages.

## The two halves of docs/

`docs/` splits along ownership. [docs/functional/](../docs/functional/README.md) is owned by analysts and product owners and describes what the system does in business language. [docs/technical/](../docs/technical/README.md) is owned by developers and architects and is, taken together, the technical specification. A functional spec and the technical docs don't map one to one: [ADR 0001](../docs/technical/adr/0001-event-grid-for-facts-service-bus-for-work.md) serves every flow in this system, not one feature.

[.github/CODEOWNERS](../.github/CODEOWNERS) makes that ownership real by routing changes under `docs/functional/` to an analyst.

## What a good layout doesn't fix

A good layout makes the right context reachable, but it can't make that context correct. Stale docs are worse than missing ones, because an agent follows them with total confidence. So I treat instruction files and specs like code: they're reviewed in pull requests, and updating them is part of the definition of done.
