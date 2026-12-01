# Spec structure and checks

There's a lot of talk about the "right" format for specs: which headings, which template, which framework. After trying quite a few of them, my take is that the model doesn't care much. A decent model reads a well-written paragraph just as well as a perfectly templated document. If you give it clear rules in plain language, it'll follow them about as well either way.

So why does [docs/functional/specs/order-intake.md](../docs/functional/specs/order-intake.md) follow a fixed format? Because structure is for your deterministic checks. Scripts can't read between the lines. They need something to grab onto, and the stricter the format, the more a script can check.

## The format

Every spec follows [_template.md](../docs/functional/specs/_template.md):

- Front matter with an `id` (the prefix for its acceptance criteria, `OI` for order intake), a `status` (`draft`, `validated` or `implemented`) and an `owner`.
- Fixed sections in a fixed order: `Purpose`, `Flow`, `Acceptance criteria`, `Out of scope`, `Open questions`. A spec can add its own sections in between (order intake has `Channels`), but the fixed ones are always there.
- An acceptance criterion is defined in one way only: a list item that starts with its ID, like `- OI-AC-03: The delivery country must be...`. Every other place an ID shows up is a reference.

That last rule looks pedantic, but the duplicate and reference checks depend on it. "Defined here" and "mentioned here" are different things, and a script can only tell them apart if the format says so.

Proposals follow the same idea. `proposal.md` has a `status`, an `owner` and a `workItem` link. `delta.md` names the spec it changes and has `Added`, `Modified` and `Removed` sections, in that order.

## What check-specs.ps1 actually checks

Have a look at [scripts/check-specs.ps1](../scripts/check-specs.ps1). It's plain PowerShell, no AI involved. An agent wrote it in a few minutes, and I reviewed it like any other code. For every spec in `docs/functional/specs/`, it checks that:

- the front matter is complete and the status is valid;
- the fixed sections are there, in the right order;
- every item in `Acceptance criteria` is a proper definition, with the spec's own prefix;
- no ID is defined twice, in this spec or in another one;
- every ID that's mentioned somewhere also exists;
- a spec with status `validated` or `implemented` has no items left under `Open questions`.

For every proposal, it checks that the delta points to an existing spec, that added criteria use new IDs, and that modified or removed criteria actually exist. Every failure comes with a file and a line number, like `order-intake.md:51 duplicate criterion OI-AC-03`.

Then it scans every C# file under `tests/` for `Trait("AC", "...")` attributes, and compares both lists:

- Every acceptance criterion in a spec needs at least one test tagged with its ID.
- Every ID used in a test needs to exist in a spec.

That second rule is easy to overlook, but I find it really useful. When someone renumbers or removes an acceptance criterion, the tests that pointed to it fail the check instead of silently referring to something that no longer exists.

In the tests, it looks like this (from [BatchTests.cs](../tests/Contoso.OrderIntake.Tests/BatchTests.cs)):

```csharp
[Fact]
[Trait("AC", "OI-AC-04")]
public void Rows_are_grouped_into_one_order_per_reference()
```

The rule that tests carry that trait lives in [.github/instructions/tests.instructions.md](../.github/instructions/tests.instructions.md), and the rules for spec structure live in [.github/instructions/specs.instructions.md](../.github/instructions/specs.instructions.md). So when an agent writes a test or edits a spec, it gets told about the format. When it forgets anyway (and sometimes it does), the check catches it.

## Why this matters more with agents

An agent that can run a check can correct itself. [AGENTS.md](../AGENTS.md) lists `scripts/run-checks.ps1` as the command to run, and that script runs the build, the tests, `check-specs.ps1`, and the Bicep build. If the agent added a new acceptance criterion to a spec but forgot the test, it sees the failure and fixes it in the same session. I don't have to spot it in review.

The same script runs in [CI](../.github/workflows/ci.yml), so a pull request with a missing test can't sneak through when someone skips the local run. The developer, the agent, and the pipeline all run the same checks, so there's no "works on my machine" discussion about what passing means.

That's the general pattern I'd recommend. Every time you write a rule in prose and notice it gets broken, ask whether a small script could check it. Not everything can be checked, but more than you'd expect can. And don't be afraid to let the agent write the script for you, by the way. Just review it like any other code.

## What the check doesn't tell you

Be careful not to read too much into a green run. `check-specs.ps1` proves that a test with the right trait exists. It doesn't prove the test checks what the acceptance criterion says. A test tagged `OI-AC-07` that asserts `true == true` passes just fine. Whether the tests are any good is still something a reviewer has to judge, human or agent. The [code review page](04-code-review-with-agents.md) goes into that.

It's also lenient on proposals. A draft proposal can have open questions, and its new acceptance criteria don't need tests yet. That's on purpose: a proposal describes something that isn't built yet. The check only makes sure it's well formed, so promoting it into the spec later is a mechanical step.

## Don't commit to the spec framework of the week

There are plenty of spec-driven development frameworks and toolkits out there, and new ones show up every month. Some of them are good. But I'd be careful about restructuring your whole repository around one of them. They come with their own folder layout, their own templates, and sometimes their own commands, and the chance that the one you pick today is still the one everybody uses in two years is not that high.

What I've done here is pick a small, strict format that I own: front matter, five fixed sections, and one way to define an acceptance criterion. That's it. It's plain Markdown, any tool can read it, and if a framework comes along that I really like, migrating a handful of specs with that structure is an afternoon of work.

I also didn't switch to Gherkin or a YAML spec format. Those parse even better, but they're harder for analysts to write, and they're one more choice you're stuck with. For specs like these, strict Markdown plus a script gets you most of that benefit.

If you do want to use a framework, I'd still keep your checks independent of it. The checks are what catch a missing test or a renumbered criterion, and they keep doing that if you drop the framework later. The template is mostly a convenience for whoever writes the spec.

## A few practical tips

- Start new specs from `_template.md`. The specification agent does that for you.
- Keep the ID prefix short and per spec. `OI` is order intake; a future spec for returns might use `RT`.
- Never reuse an ID. If a criterion is removed, its number stays retired, so old commits and pull requests keep making sense.
- Keep `Open questions` as a section even when it's empty. It's a visible reminder that questions belong there and not in a chat thread.
- Run the check locally before you push. It takes a second.
