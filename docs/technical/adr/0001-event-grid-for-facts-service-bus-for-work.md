---
status: accepted
date: 2026-11-02
---

# ADR 0001: Event Grid for facts, Service Bus for work

## Context

Order intake receives orders from two channels, has to get each one into the ERP exactly once and in
order, and has to tell partners (and later other Contoso systems) what happened. Some messages are
work that must be done; others announce that something happened.

## Decision

- **Service Bus carries work**: messages that must be processed, in order, and never lost. Partner
  orders go on the `orders` queue. A consumer that fails leaves the message for a retry and, in the
  end, the dead-letter queue.
- **Event Grid carries facts**: something happened, and any number of subscribers may react.
  `OrderAccepted` and `OrderRejected` go on the order events topic. Batch file uploads arrive as
  `BlobCreated` on a storage system topic.

## Alternatives considered

- **Service Bus only** (a topic for outcomes with a subscription per consumer). Rejected: every new
  consumer needs a subscription in our namespace and code that pulls from it. Event Grid pushes to
  functions and webhooks, filters by event type and handles fan-out without us managing consumers.
  Blob uploads only come out of Storage as Event Grid events anyway.
- **Event Grid only** (orders as events straight to `ForwardOrder`). Rejected: no sessions, so no
  ordering per partner order; no duplicate detection; retries end after a fixed schedule (24 hours by
  default) instead of being held until someone fixes the cause. An order is work and can't be lost.

## Consequences

- Two messaging services to run, secure and monitor.
- A fact never carries work that must succeed. If a reaction must happen, its handler retries or
  dead-letters on its own side (callbacks dead-letter to `eventgrid-deadletter`).
- New consumers of outcomes subscribe to the topic without changes to order intake.
