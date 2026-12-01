# Guide

This folder explains why the repository looks the way it does. It's written for people. Agents working on the project are told to ignore it (see [AGENTS.md](../AGENTS.md)), because it describes the repository instead of the system, and an agent that reads it as project context would only get confused.

Each page stands on its own, but they do build on each other a bit, so reading them in order makes sense if you have the time.

1. [Repository layout](01-repository-layout.md): where things live, how context reaches an agent, and why every rule gets one home.
2. [Specs and user stories](02-specs-and-user-stories.md): what goes in the tracker, what goes in the repository, and why I stopped splitting proposals into lots of small stories.
3. [Spec structure and checks](03-spec-structure-and-checks.md): why the structure of a spec matters more to your scripts than to the model.
4. [Code review with agents](04-code-review-with-agents.md): an agent as first reviewer, a security agent as second, and where humans still come in.
5. [Agents on GitHub and Azure](05-agents-on-github-and-azure.md): tool approvals, identities, PIM, and what the agent can do once it runs `az`.
6. [Staying current](06-staying-current.md): how I try to keep up with tools that change every few weeks.

The pages point to real files in this repository wherever they can. If a link doesn't match what you find in the file, the file wins: that's the whole point of keeping knowledge next to the code.
