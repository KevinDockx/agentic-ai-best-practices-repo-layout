---
status: accepted
date: 2026-11-02
---

# ADR 0002: Service Bus sessions for per-order ordering

## Context

A partner can send an order and then a cancellation for it, through either channel. If the
cancellation reaches the ERP first, the ERP has nothing to cancel and then creates the order anyway.
Partners also resend messages when they're unsure whether we received them.

## Decision

- The `orders` queue requires sessions. The session id is `partnerId:partnerOrderRef`
  (`OrderQueueKeys.SessionId`), so all messages about one partner order are handled one at a time,
  in the order they were queued.
- Duplicate detection is on with a 10 minute window. The message id is
  `partnerId:partnerOrderRef:type` (`OrderQueueKeys.MessageId`), so a resent order or cancellation
  within the window is dropped.
- `ForwardOrder` uses a session trigger; up to 8 sessions are processed in parallel (`host.json`).

## Alternatives considered

- **No sessions, ordering by sequence number in the consumer.** Rejected: needs state and locking
  that Service Bus already provides.
- **One session per partner.** Rejected: one slow or failing order would hold up every other order
  of that partner.
- **Idempotency store instead of duplicate detection.** Rejected for now: extra storage and code,
  while partners resend within minutes. Revisit when amendments allow more than one message per
  type.

## Consequences

- Service Bus Standard or higher is required. Sessions and duplicate detection can only be set when
  the queue is created; changing them means recreating the queue.
- A message that keeps failing blocks the rest of its session until it's dead-lettered after 5
  deliveries. Later messages for that order are then processed without it; see the
  [dead-letter runbook](../operations/dead-letter-runbook.md) before resubmitting.
- Duplicates resent after the 10 minute window are not caught by Service Bus.
