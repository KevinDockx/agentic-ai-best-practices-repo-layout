# Staying current

Everything in this repository was checked against the documentation in December 2026. By the time you read this, some of it will have changed. That's not a disclaimer I add for the sake of it: while I was preparing this session, the default environment for the Copilot cloud agent moved from GitHub Actions to a cloud sandbox on paid plans. That happened at the end of October 2026, a few weeks before I wrote [the page on GitHub and Azure](05-agents-on-github-and-azure.md). If I'd written it from memory, it would have been wrong.

So this last page is about keeping up, and about building a repository that doesn't fall apart every time a tool changes.

## Checking claims against the documentation

My rule of thumb: don't rely on what you (or the model) remember about how a tool works. Models are trained on data that's months old by the time you use them, and agent tooling changes faster than that. Ask a model which files Copilot code review reads, and you may well get an answer that was correct a year ago. Which files are read where (`AGENTS.md` by code review on github.com, but not by code review in the IDE, for example) is exactly the kind of detail that shifts.

When something matters, go to the official documentation and check the date. And when you write it down in your repository, note when you checked it. A claim with a date is something you can decide to recheck. A claim without one just quietly goes stale.

## Official sources

These are the ones I actually read, or at least skim:

- **GitHub Changelog** (github.blog/changelog). Copilot features, cloud agent changes, code review changes, Actions updates. If something changed about how Copilot reads your instruction files, it shows up here first.
- **VS Code release notes** (code.visualstudio.com/updates). VS Code ships monthly, and agent mode, custom agents, skills, and tool approvals show up in the notes regularly.
- **Azure updates** (azure.microsoft.com/updates). Retirements and new features for the services this repo uses: Functions, Service Bus, Event Grid. The Functions in-process model reaching end of support in November 2026 is the kind of thing you'd find here.

I don't read every entry. I scan the titles once a week and only open what touches something I use.

## Newsletters

For the broader picture, three newsletters work well for me:

- **The Rundown AI**: short, daily, and a quick way to see what's been released across vendors.
- **TLDR AI**: similar idea, a bit more technical, with links to papers and repositories.
- **The Pragmatic Engineer** by Gergely Orosz: less about the news of the day, more about how engineering teams actually work with these tools.

I kinda like combining fast sources with a slow one. The fast ones tell you something changed. The slow one helps you figure out whether it matters.

## Building a repository that survives change

You can't keep up with everything. Nobody can, and I'm not going to pretend I do. What you can do is make your repository less sensitive to change:

- **Keep the knowledge in plain Markdown.** Specs, ADRs, glossary, runbooks: none of that depends on a specific tool. If the file conventions for instructions change, you move a handful of small files around. The content stays.
- **Keep instruction files small.** A three-line instruction that points to a doc is cheap to update. A 400-line instruction file with everything copied into it is not.
- **Let checks carry the hard rules.** [scripts/check-specs.ps1](../scripts/check-specs.ps1) works the same no matter which agent, model, or IDE you use. Prose instructions get interpreted differently by different tools. Scripts don't.
- **Don't build on the framework of the week.** I wrote about this in [the page on spec structure](03-spec-structure-and-checks.md), and it applies to agent tooling in general.
- **Review your AI files now and then.** Put a recurring reminder somewhere, once a quarter or so, to read [AGENTS.md](../AGENTS.md), the instruction files, and the agent definitions with fresh eyes. You'll find rules that no longer apply, and maybe features you can now use that didn't exist when you wrote them.
- **Pin and review community customizations.** Skills and agents from collections such as Awesome Copilot aren't verified for your project. Read them before adding them, adapt them to your rules, keep the source and commit in [the third-party notice](../THIRD-PARTY-NOTICES.md), and review upstream changes before updating.

## A last word

I'm not going to pretend this repository has all the answers. It's how I work today, on real projects. Some of what's in here will look dated in a year, and I'd be surprised if it didn't. The ideas underneath (knowledge next to the code, one home per rule, checks over prose, and an agent identity you'd be comfortable explaining to a security officer) have held up pretty well so far, though.

If you try any of this on your own project, I'd love to hear what worked and what didn't.
