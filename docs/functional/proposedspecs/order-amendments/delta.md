# Delta: order-intake

Against [order-intake.md](../../specs/order-intake.md). Part of the
[order amendments proposal](proposal.md).

## Added

- OI-AC-09 (proposed): A partner can send an amendment for an order it sent earlier. An amendment
  meets the same requirements as an order (OI-AC-01 to OI-AC-03) and replaces the order lines, the
  delivery address and the requested delivery date.
- OI-AC-10 (proposed): ERP acceptance of an amendment publishes OrderAmended with the unchanged ERP
  order number.
- OI-AC-11 (proposed): ERP rejection of an amendment publishes OrderRejected with the ERP reason.
  What happens to the original order is an open question in the proposal.
- OI-AC-12 (proposed): The partner gets a callback for every accepted or rejected amendment.

## Modified

- OI-AC-05
  - Before: Messages about the same partner order (the order and its cancellation) are handled in
    the order they were received. An order or cancellation that's received again within 10 minutes
    is handled only once.
  - After: Messages about the same partner order (the order, its amendments and its cancellation)
    are handled in the order they were received. An order, amendment or cancellation that's
    received again within 10 minutes is handled only once. Each amendment counts as a separate
    message, so a second amendment isn't ignored as a duplicate of the first.
- Out of scope
  - Before: Changing an order after it was sent.
  - After: Partial amendments, and amending a cancelled or rejected order.

## Removed

None.
