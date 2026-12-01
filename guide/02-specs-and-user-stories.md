# Specs and user stories

Every time I talk about specs in the repository, someone asks: "Aren't those just user stories?" They're not, and the difference decides where things go.

## How specs and stories differ

A spec describes a feature as it exists: a capability of the product that's around as long as the product is. [docs/functional/specs/order-intake.md](../docs/functional/specs/order-intake.md) describes partner order intake. It has acceptance criteria like OI-AC-05 (messages for the same partner order are processed in order, duplicates are ignored) and OI-AC-08 (the partner gets a callback for every accepted or rejected order). Those rules hold today, and they'll still hold next year unless someone changes them.

A user story describes a change to one or more of those features, and it gets closed once it's delivered. So stories and specs don't map one to one. Three stories can change the same spec over a year, and one story can touch two specs. If you named spec files after stories or projects, nobody would know where to find the current rules a year later.

The way I put it: **the tracker manages the work, the repository describes the system and what we've agreed to build.**

## What goes where

The tracker (GitHub Issues here, but Jira or Azure DevOps work the same way) keeps everything operational: priority, assignment, status, estimates, discussion about the change, and links to pull requests. That stuff gets moved around a board and closed. It doesn't belong in a Markdown file.

The repository keeps everything that describes behavior: current specs in `docs/functional/specs/`, proposed changes in `docs/functional/proposedspecs/`, plus the glossary, business rules, and technical docs. An agent can read those without any tracker integration, and they're versioned with the code they describe.

Have a look at the [order amendments proposal](../docs/functional/proposedspecs/order-amendments/proposal.md). It carries a status (`draft`), an owner, and a link to work item #2. The work item tracks the work. The proposal, and its [delta against order-intake.md](../docs/functional/proposedspecs/order-amendments/delta.md), describe what should change: what's modified, what's added, with new acceptance criteria marked as proposed. When a developer implements it, the same pull request merges that delta into `specs/order-intake.md` and deletes the proposal folder. Code and spec change together, so `specs/` keeps describing what's actually built.

The proposal can have open questions, by the way. That's fine for a draft; it's a work in progress. By the time it's validated, those questions should be answered. The spec check doesn't look at proposals, but it does fail when a validated or implemented spec in `specs/` still has open questions. More on that in [the next page](03-spec-structure-and-checks.md).

The [specification agent](../.github/agents/specification.agent.md) helps analysts write and update these proposals. It knows the folder layout, the front matter, and the delta format, so the analyst can focus on the business rules instead of the Markdown.

## One work item per proposal is often enough

Here's where I'll be a bit opinionated. For years, the standard advice was to split work into small user stories: each one independently valuable, each one estimable, each one small enough to finish in a few days. That made sense when a developer implemented every story by hand, and when small stories were the only way to keep pull requests reviewable and progress visible.

With an agent doing a big part of the implementation, I've found that splitting a proposal into many stories usually isn't worth it anymore. The agent implements the whole order amendments proposal in one go, against one delta, with one set of acceptance criteria. Splitting it into eight stories means eight cards to estimate, eight times the ceremony, and eight partial deltas that need to stay consistent with each other. That's overhead that used to buy you something, and now it mostly doesn't.

So in most cases I create one work item per proposal. The work item links to the proposal folder, the proposal links back to the work item, and that's it.

## Where that advice stops working

I don't want to oversell this. There are good reasons to split anyway:

- **Review size.** If a proposal produces a pull request that nobody can reasonably review, split the implementation, even if the spec change stays one proposal. A reviewer who skims 3,000 lines isn't reviewing.
- **Release planning.** If part of a proposal has to ship before the rest, those are separate pieces of work.
- **Reporting.** Some organizations measure progress in stories. You may not be able to change that, and that's OK.
- **Large or vague proposals.** If the analyst can't describe the whole change in one delta, it's probably more than one proposal.

And not every work item needs a proposal at all. A small bug with a clear expected result can live on the work item and in the test that proves the fix. If the fix changes behavior that a spec describes, update that spec in the same pull request. That's the rule that keeps `specs/` trustworthy.

## Why I think it's worth it

If your team is used to writing everything into the tracker, this split feels like extra work at first. In my experience, it's the opposite: the content was always going to be written down somewhere, and putting it in the repository means the agent, the reviewer, and the next developer can all find it without asking anyone.
