# Code review with agents

In this repository, the first reviewer on a pull request is an agent. The second one is also an agent, but with a different job: security. Only after that does a human look at it. That sounds like a lot of trust in AI, so let me explain how it's set up and, more importantly, why it works here and where it doesn't.

## The first reviewer: general code review

The [code reviewer agent](../.github/agents/code-reviewer.agent.md) checks a change against [REVIEW.md](../REVIEW.md). That file is the checklist: does the change match the spec, do new acceptance criteria have tagged tests, does the code follow the conventions, is the spec updated in the same pull request, does it respect the decisions in the ADRs.

On github.com, Copilot code review also reads `REVIEW.md` by itself, together with [AGENTS.md](../AGENTS.md), [.github/copilot-instructions.md](../.github/copilot-instructions.md), and the scoped instruction files whose `applyTo` matches the changed files. So the same checklist is used whether you request a Copilot review on the pull request or run the custom agent locally. That's the "one home per rule" idea from [the layout page](01-repository-layout.md) again: the checklist lives in one file, and both reviewers point to it.

Keep in mind that code review inside your IDE doesn't read `AGENTS.md` or `REVIEW.md`. Those are picked up by code review on github.com. In VS Code, the custom agent is the way to get a review that uses the checklist, because the agent file tells it to read `REVIEW.md` explicitly. If you rely on IDE review alone, you'll get a review without the context this repo provides, and that's a very different review.

If an instruction file shouldn't influence code review (say, a long procedure only meant for the cloud agent), you can add `excludeAgent: "code-review"` to its front matter. It works the other way around too, with `"cloud-agent"`.

## The second reviewer: security

The [security reviewer agent](../.github/agents/security-reviewer.agent.md) has a narrower focus. It looks at things like:

- Authentication on HTTP triggers. [ReceiveOrder.cs](../src/Contoso.OrderIntake.Functions/ReceiveOrder.cs) uses `AuthorizationLevel.Function`, and a change to that is something I want to hear about.
- Role assignments in [infra/modules/roles.bicep](../infra/modules/roles.bicep). A function that suddenly gets Service Bus Data Owner instead of Sender and Receiver is a red flag.
- Connection strings or keys showing up anywhere. This system uses managed identity throughout, and both storage accounts in [infra/main.bicep](../infra/main.bicep) have `allowSharedKeyAccess: false`.
- Input validation, and what ends up in logs. Partner orders contain delivery addresses, which is personal data.

The rules behind that come from [docs/technical/quality/security.md](../docs/technical/quality/security.md). I split this into a separate agent on purpose. A general reviewer with a long checklist tends to spread its attention thin. A reviewer that only looks at security, with its own context, finds more.

## Why this works here

This setup works because of the context in this repository. The reviewer knows the acceptance criteria because they're in [docs/functional/specs/](../docs/functional/specs/README.md). It knows why Service Bus sessions are used because of [ADR 0002](../docs/technical/adr/0002-sessions-for-per-order-ordering.md). It knows which roles each component should have because the security doc lists them. It can check whether tests cover new criteria because the [spec check](03-spec-structure-and-checks.md) gives it something concrete to run.

Take that context away and you get a reviewer that comments on naming, suggests null checks, and misses the one change that breaks a business rule, because it has no idea what the business rule is. In that situation I wouldn't trust it. Not even with a model like Claude Fable. A better model gives you better generic comments, but it can't review against rules it has never seen. In my experience, missing context causes far more bad reviews than a weaker model does.

## Where humans still come in

Agent reviews don't replace a human reviewer. They change what the human spends time on. By the time I look at a pull request, the obvious things have been flagged and usually fixed: the missing test, the spec that wasn't updated, the formatting. That leaves me with the questions agents are bad at: is this the right change, does it fit where the system is going, does it make sense for the partners using it.

For security-sensitive code, a human always reviews, whatever the agents said. In this repository that means anything in `infra/`, anything touching authentication or authorization, anything under `.github/workflows/`, and changes to the agent and instruction files themselves. That last one is easy to forget: an instruction file that tells the reviewer to skip a check is just as dangerous as code that skips it. [.github/CODEOWNERS](../.github/CODEOWNERS) makes sure the right people get those pull requests.

## Limits of agent reviewers

A few things to keep in mind:

- Agent reviewers produce false positives. Some comments will be wrong, and reviewers (and the agent that fixes things) need to feel free to push back.
- They're not deterministic. Run the same review twice and you may get different comments. That's why the hard rules, like "every acceptance criterion has a test", are scripts and not review items.
- They only catch what they know to look for. If a rule isn't written down somewhere they read, they won't enforce it.
- Don't treat a clean agent review as an approval. Copilot code review leaves comments, it doesn't approve, and I'd keep it that way for any reviewer agent you set up.
