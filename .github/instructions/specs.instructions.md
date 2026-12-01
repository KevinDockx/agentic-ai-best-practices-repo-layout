---
applyTo: "docs/functional/**"
---
- Business language only. No class, endpoint, queue or table names.
- Terms follow the [glossary](../../docs/functional/domain/glossary.md).
- Every `.md` file in `docs/functional/specs/` (the index too) needs front matter with `status`
  (`draft`, `validated` or `implemented`) and `owner`, plus a `## Acceptance criteria` heading.
- AC IDs: `<PREFIX>-AC-<nn>`, for example `OI-AC-03`. Never renumber or reuse an ID; a new criterion
  gets the next free number.
- `## Open questions` must be empty when status is `validated` or `implemented`.
- Every AC ID in `specs/` needs a test with `[Trait("AC", "<id>")]`, and every traited ID must exist
  in a spec. `scripts/check-specs.ps1` enforces all of the above.
- Proposals: one folder per change in `proposedspecs/` with `proposal.md` (status, owner, work item)
  and a `delta.md` with `## Added`, `## Modified`, `## Removed` against the current spec. Mark new
  AC IDs `(proposed)`. Promote the delta into `specs/` and delete the folder in the same pull request
  as the code.
