---
applyTo: "docs/functional/**"
---
- Business language only. No class, endpoint, queue or table names.
- Terms follow the [glossary](../../docs/functional/domain/glossary.md).
- Copy [_template.md](../../docs/functional/specs/_template.md) for a new spec. The index
  `README.md` and files starting with `_` are not specs and have no front matter.
- Spec front matter: `id` (2 to 4 uppercase letters, unique), `status` (`draft`, `validated` or
  `implemented`) and `owner`. One H1 title.
- Required H2 sections in this order: `Purpose`, `Flow`, `Acceptance criteria`, `Out of scope`,
  `Open questions`. Other H2 sections are allowed between them.
- Acceptance criteria: every top-level list item in that section is `- <id>-AC-<nn>: text` (for
  example `OI-AC-03`) with the spec's own `id`. Indent continuation lines. Never renumber or reuse
  an ID; a new criterion gets the next free number. Mentioning an ID elsewhere is a reference and
  the ID must exist.
- `## Open questions` has no list items when status is `validated` or `implemented`.
- Every defined AC ID needs a test with `[Trait("AC", "<id>")]`, and every traited ID must be
  defined in a spec.
- Proposals: one folder per change in `proposedspecs/`. `proposal.md` has front matter `status`
  (`draft` or `validated`), `owner` and `workItem` (URL); no open questions when validated.
  `delta.md` starts with `# Delta: <spec-name>` and has `## Added`, `## Modified`, `## Removed`, in
  that order. Added: `- <id>-AC-<nn> (proposed): text` with the next free number. Modified: an
  existing AC ID or section name of the spec. Removed: existing AC IDs. Promote the delta into
  `specs/` and delete the folder in the same pull request as the code.
- `scripts/check-specs.ps1` enforces all of the above.
