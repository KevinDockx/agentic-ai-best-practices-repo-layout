# Delta: order-intake

Against [order-intake.md](../../specs/order-intake.md). Part of the
[order intake clarifications proposal](proposal.md). OI-AC-09 to OI-AC-12 are taken by the
[order amendments proposal](../order-amendments/delta.md).

## Added

- OI-AC-13 (proposed): When the ERP is still unavailable after the last attempt, the order is
  rejected with a reason the partner can act on, the partner gets a callback and support is alerted.
- OI-AC-14 (proposed): A batch file that can't be read as a whole, for example because columns are
  missing or unknown, is rejected entirely. No order in it is passed on, and the partner is told
  that the file was rejected and why.
- OI-AC-15 (proposed): A cancellation only needs partnerId and partnerOrderRef. Cancelling an order
  that's unknown, already rejected or already cancelled is refused with a reason that says which of
  these applies, and nothing is passed on to the ERP.

## Modified

- OI-AC-01
  - Before: The requested delivery date is today or later, where today is the current date in UTC.
  - After: Depends on the answers about the time zone and same-day delivery. Also lists the
    required address fields.
- OI-AC-05
  - Before: An order or cancellation that's received again within 10 minutes is handled only once.
  - After: An order or cancellation with a partnerOrderRef that was already received is never
    passed on to the ERP twice, however long after the first one it arrives.
- Flow
  - Before: An order the ERP can't process after five attempts, and a callback that can't be
    delivered within 24 hours, are set aside for support without telling the partner.
  - After: Follows OI-AC-13 and the answer about callback attempts.

## Removed

None.
