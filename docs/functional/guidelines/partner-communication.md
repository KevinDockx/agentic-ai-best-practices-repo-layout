# Partner communication

How Contoso talks to partners about their orders. Applies to every feature that sends a partner a
response, a rejection reason or a callback.

## Rejection reasons

- Tell the partner what to fix, in one short sentence per problem: "Quantity must be greater than 0."
- Name the field the way the partner sent it (`partnerOrderRef`, `lines[1].quantity`), so their
  developers can find it.
- List every problem at once. Don't make a partner fix one thing, resend and discover the next.
- English, plain words, no jargon. No internal details: no system names, error codes, stack traces
  or queue names.
- When the ERP rejects an order, pass on the ERP's reason as is (for example "Item is
  discontinued."). Don't guess a better one.

## Immediate responses (order API)

- Accepted for processing: the partner hears that the order was received, not that it was accepted.
  The outcome always comes by callback.
- Not well formed: the response lists every problem by field. Nothing is passed on, so there's no
  callback for that order.

## Callbacks

- One callback per outcome, for every partner order that passed the intake checks or was rejected
  from a batch file.
- A callback always carries the partner id, the partner order reference and the status
  (`Accepted` or `Rejected`). An acceptance carries the ERP order number, a rejection the reason.
- Callbacks go only to the address registered for that partner.
- A callback never contains the delivery address or other personal data.

How the system produces these messages: [codebase overview](../../technical/codebase/overview.md).
