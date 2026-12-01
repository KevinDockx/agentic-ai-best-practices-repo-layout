# Agents on GitHub and Azure

An agent that can read your code is one thing. An agent that can run `az` against your subscriptions, or push to your repository, is something else entirely.

## Tool approvals vs. the identity the agent runs under

Let's start with the thing I see misunderstood most often. Your agent tool asks for approval before it runs a command, and you can allow or deny specific tools and commands. That's useful, but it only controls what the tool lets the agent do. It says nothing about what that command can do once it runs.

Once the agent can run `az`, the identity it runs under is the boundary. If you're logged in with an account that has Contributor on production, the agent has Contributor on production. It doesn't matter that you only "allowed" `az monitor` commands; one approval click on the wrong command, or one allow rule that's broader than you thought, and it runs with everything your account can do.

So instead of asking which commands you approved, ask what the identity this agent runs under can actually do.

## My own setup

My account has no standing access to the subscriptions. Everything goes through Privileged Identity Management (PIM): I have eligible roles, and I activate them when I need them, time-bound, per subscription. There's one subscription per environment: dev, tst, acc, and prd. And my account can't activate prd roles by itself. Someone else has to approve that.

On dev, tst, and acc, I let the agent work freely. It investigates with the Azure CLI and KQL, it follows the [investigate-azure-issue skill](../.github/skills/investigate-azure-issue/SKILL.md), and it uses the queries in its `queries/` folder to find failed function invocations, exceptions, dead-letter counts, Event Grid delivery failures, or to trace a single order by its partner order reference.

On prd, the agent doesn't get access. It writes the KQL, and I run it. That's exactly what the [Azure investigator agent](../.github/agents/azure-investigator.agent.md) is told to do: read-only investigation on dev, tst, and acc, and on prd, only produce queries for a human. Read access on prd isn't harmless either. Logs contain personal data (partner orders include delivery addresses, and they end up in traces and exceptions), and anything the agent reads goes into its context and to the model. I'd rather look at that data myself and decide what's relevant.

The [allowed-commands.md](../.github/skills/investigate-azure-issue/allowed-commands.md) list in the skill names the read-only commands the agent may use. Be careful though: that list is guidance. It reduces the chance of a mutating command, but only the roles on the identity can actually prevent one.

The full model, with which identity gets which role in which environment, is in [docs/technical/operations/access-model.md](../docs/technical/operations/access-model.md).

## Pick roles for what the agent needs to see

Azure RBAC separates the control plane (managing resources) from the data plane (the data inside them), and that matters a lot here.

For investigation, Reader, Monitoring Reader, and Log Analytics Reader cover most of what an agent needs: resource configuration, metrics, and logs. That's how the dead-letter count query works: it reads a metric, not the messages.

Peeking at the messages in a dead-letter queue is a different story. None of those reader roles can do that. You need Azure Service Bus Data Receiver (or Owner). And Data Receiver can also receive messages, which removes them from the queue. So the role that lets the agent look at a dead-lettered order also lets it take that order off the queue. Keep that in mind when you decide who gets that role, and on which environment. The [dead-letter runbook](../docs/technical/operations/dead-letter-runbook.md) describes how dead-lettered orders are handled.

PIM activation itself happens in the portal or through the ARM REST API. There's no native `az` command for it, which I don't mind: it keeps activation a deliberate human step.

## GitHub has its own boundaries

The Copilot cloud agent works on a branch and opens a pull request. It can't mark its own pull request ready for review, can't approve it, and can't merge it. By default, workflows on its pull requests don't run until someone clicks "Approve and run workflows". Combine that with branch protection on `main` (required reviews, required checks from [ci.yml](../.github/workflows/ci.yml)) and an agent's change can't reach `main` without a human.

The cloud agent runs in a cloud sandbox by default on paid plans, or on GitHub Actions, or in a custom environment. [.github/workflows/copilot-setup-steps.yml](../.github/workflows/copilot-setup-steps.yml) only applies to Actions-based sessions: it installs .NET 10 and restores packages, with `contents: read` and actions pinned to a commit SHA. Its internet access goes through a firewall that's restrictive by default. You can open it up, but every domain you add is one more place your code can be sent.

For deployments, use OIDC between GitHub Actions and Azure. There are no long-lived secrets to leak. You still store the client, tenant, and subscription IDs, but those are identifiers, not secrets. The workflow needs `id-token: write`, and the federated credential decides which branch or environment can get a token. Don't give that identity more than the deployment needs, and don't let the agent's sessions use it.

## Putting it together

Decide per environment what the agent may do, give it an identity that can do exactly that, and keep production a human step. Tool approvals, instructions, and skills are useful on top of that, but they can't replace it.
