# Plan: order amendments

For [the order amendments proposal](../../functional/proposedspecs/order-amendments/proposal.md).
Blocked until the proposal is `validated`; the open questions may change this plan. Delete this file
in the pull request that promotes the proposal.

## Approach

1. **Core.** Add `Amend` to `OrderType` and an optional amendment number to `PartnerOrder`. Extend
   `BatchCsvParser` for the agreed batch format. `ErpOrderMapper` maps `Amend` to the ERP action for
   amendments (to confirm with the ERP team).
2. **Keys.** Include the amendment number in `OrderQueueKeys.MessageId`; the session id stays the
   same, so amendments are ordered after the original order
   ([ADR 0002](../adr/0002-sessions-for-per-order-ordering.md)). Existing message ids for `New` and
   `Cancel` must not change.
3. **Events.** Add `Contoso.OrderIntake.OrderAmended` to `OrderEventTypes` with a data record.
   `OrderForwarder` publishes it on ERP acceptance of an amendment.
4. **Callbacks.** `PartnerNotifier` handles `OrderAmended` with status `Amended`. Add the event type
   to the `notify-partner` subscription filter in `infra/main.bicep`.
5. **Tests.** One or more tests per proposed AC (OI-AC-09 to OI-AC-12) and an updated OI-AC-05 test.
6. **Docs.** Merge `delta.md` into `docs/functional/specs/order-intake.md`, update the architecture
   overview and the partner communication guideline, delete the proposal folder and this plan.

Follow the [add-integration-flow skill](../../../.github/skills/add-integration-flow/SKILL.md) for the
order of work.

## Risks

- Changing the message id format during a deployment: messages queued before the change keep their
  old ids. Harmless for duplicates older than 10 minutes; deploy when the queue is empty to be safe.
- If amendments arrive for orders the ERP already shipped, the ERP rejects them; the reason must read
  well for partners.
