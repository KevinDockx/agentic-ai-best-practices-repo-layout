---
status: draft
owner: Functional analyst
workItem: https://github.com/KevinDockx/agentic-ai-best-practices-repo-layout/issues/3
---

# Proposal: order intake clarifications

Work item: [#3](https://github.com/KevinDockx/agentic-ai-best-practices-repo-layout/issues/3)
Changes: [Partner order intake](../../specs/order-intake.md), see [delta](delta.md).

## Why

A review of the order intake spec found rules that were never decided. The current system does
something in each of these cases, but nobody chose that behavior on purpose, and some of it conflicts
with the business rules: an order that the ERP can't process after five attempts gets no callback
(BR-06, BR-07), and an order that's resent after more than 10 minutes reaches the ERP twice (BR-03).
An agent working on order intake would otherwise fill these gaps with its own guesses.

## Scope

- What happens when the ERP stays unavailable, and when a callback can't be delivered.
- How a whole batch file that can't be read is rejected.
- Which cancellations are valid and what a cancellation has to contain.
- When a resent partner order reference is a duplicate.
- Required address fields, the time zone for "today", and size limits.

## Out of scope

- How partners prove who they are on the order API. That's a security decision, tracked in
  [#4](https://github.com/KevinDockx/agentic-ai-best-practices-repo-layout/issues/4).
- Order amendments, which have their own [proposal](../order-amendments/proposal.md).

## Open questions

- Is "today" judged in Belgian time for all partners, also those in FR, NL and LU? Is a same-day
  delivery date allowed?
- Which address fields are required? Today only the country is checked. Do they differ per country,
  for example a box number in Belgium?
- What's the maximum number of lines per order, and the maximum size of a batch file? What happens
  to an order or file that's too large?
- Can a partner reuse a partner order reference after the earlier order was rejected or cancelled?
- How is a partner told that a whole batch file was rejected: one callback per file, or another
  channel?
- How long do we keep trying when the ERP is unavailable, which reason does the partner get when we
  give up, and who at support is alerted?
- How long do we keep trying a callback that can't be delivered? Must partners accept receiving the
  same callback more than once?
- Does the ERP refuse a cancellation for an order it already shipped, and with which reason?
