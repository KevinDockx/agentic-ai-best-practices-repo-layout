---
status: draft
owner: Functional analyst
workItem: https://github.com/KevinDockx/agentic-ai-best-practices-repo-layout/issues/2
---

# Proposal: order amendments

Work item: [#2](https://github.com/KevinDockx/agentic-ai-best-practices-repo-layout/issues/2)
Changes: [Partner order intake](../../specs/order-intake.md), see [delta](delta.md).

## Why

Partners can only cancel an order and send a new one. Installers often need to change a quantity or
move the delivery date after they ordered. Cancel and reorder loses their place in the ERP's
planning and produces a new ERP order number, which confuses their bookkeeping. Partners ask for a
way to amend an order they already sent.

## Scope

- A partner can amend an order it sent earlier, through the order API and through a batch file.
- An amendment replaces the order lines, the delivery address and the requested delivery date.
- The ERP decides whether the amendment is possible. The partner gets a callback either way.

## Out of scope

- Amending an order that was cancelled or rejected.
- Partial amendments (changing one line and keeping the rest as is).

## Open questions

- Until when can a partner amend an order? A fixed number of working days before the requested
  delivery date, or whenever the ERP still allows it?
- Can a partner amend the same order more than once? If so, how does the partner number its
  amendments so a resent amendment isn't processed twice?
- Does a rejected amendment leave the original order unchanged, or does the ERP cancel it?
- Do batch file partners need a new column, or a separate file type, for amendments?
