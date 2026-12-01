# Functional documentation

What the system does and why, in business language. Owned by analysts and the product owner;
changes are routed to them through `.github/CODEOWNERS`.

| Folder | Put here | Not here |
|---|---|---|
| [domain/](domain/) | [Glossary](domain/glossary.md), [business rules](domain/business-rules.md) | Class or enum names. That's code. |
| [guidelines/](guidelines/) | Rules that hold for many features, like [partner communication](guidelines/partner-communication.md) | How the API formats errors. That's `docs/technical/`. |
| [specs/](specs/README.md) | Current behavior, one spec per feature | Work items, sprint scope |
| [proposedspecs/](proposedspecs/) | One folder per proposed change: `proposal.md` (with work item) and `delta.md` | Anything already built |

Format rules and checks: [specs instructions](../../.github/instructions/specs.instructions.md).
Technical counterpart: [docs/technical](../technical/README.md).
