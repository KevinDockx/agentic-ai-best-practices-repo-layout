---
id: OI
status: implemented
owner: Functional analyst
---

# Partner order intake

## Purpose

Partners (installers, DIY chains, webshops) send orders to Contoso Technical Supplies. Order intake
checks each order, passes valid orders to the ERP and tells the partner whether the order was
accepted or rejected. Partners can also cancel an order they sent before. Terms follow the
[glossary](../domain/glossary.md); cross-feature rules are in
[business rules](../domain/business-rules.md).

## Channels

- **Order API.** A partner sends one order or cancellation at a time and hears right away whether
  it's well formed. If it isn't, the response lists every problem, each with the field it concerns
  and a reason, and nothing is passed on. If it is, the response only confirms that it was
  received; acceptance or rejection follows later through the callback.
- **Batch file.** A partner uploads a CSV file with one or more orders, one row per order line. The
  partner gets no immediate answer; every order in the file leads to a callback.

Example messages: `samples/order.json` and `samples/batch.csv`.

## Flow

1. The order is checked against the acceptance criteria below.
2. A valid order is passed on to the ERP. Messages about the same partner order are handled in the
   order they were received.
3. The ERP accepts the order and returns an ERP order number, or rejects it with a reason. When the
   ERP is temporarily unavailable, Contoso tries again, up to five attempts in total. After that,
   the order is set aside for support and the partner doesn't get a callback until support has
   handled it.
4. The outcome is announced and the partner gets a callback. Wording follows
   [partner communication](../guidelines/partner-communication.md). A callback that can't be
   delivered is tried again for up to 24 hours and then set aside for support.

A cancellation goes through the same checks and the same flow as an order. The ERP accepts or
rejects it, and the partner gets a callback with the outcome.

## Acceptance criteria

- OI-AC-01: An order requires partnerId, partnerOrderRef, at least one line, a delivery address and a
  requested delivery date. The requested delivery date is today or later, where today is the current
  date in UTC. Through the order API, the partnerId in the order must match the partner it's sent for.
- OI-AC-02: Each line has a SKU and a whole-number quantity greater than 0. One invalid line makes the
  whole order invalid; an order is never partly accepted.
- OI-AC-03: The delivery country must be BE, NL, LU or FR. Country codes are accepted case-insensitively.
- OI-AC-04: Each order in a batch file is handled on its own. Rows with the same partnerOrderRef form
  one order, wherever they are in the file. An invalid order is rejected with its own callback
  without blocking the other orders. The partner is identified by where it uploaded the file, not by
  the file's content.
- OI-AC-05: Messages about the same partner order (the order and its cancellation) are handled in the
  order they were received. An order or cancellation that's received again within 10 minutes is
  handled only once.
- OI-AC-06: When the ERP accepts an order, OrderAccepted is published with the ERP order number.
- OI-AC-07: When the ERP rejects an order, OrderRejected is published with the ERP's reason. When the
  ERP is temporarily unavailable, the order is tried again.
- OI-AC-08: The partner gets a callback for every accepted or rejected order. An accepted order's
  callback includes the ERP order number; a rejected order's callback includes the reason.

## Out of scope

- Changing an order after it was sent. See the
  [order amendments proposal](../proposedspecs/order-amendments/proposal.md).
- Stock and pricing: the ERP decides those and reports problems as a rejection reason.
- Partner onboarding and registration of callback addresses.

## Open questions

Rules that haven't been decided yet are collected in the
[order intake clarifications proposal](../proposedspecs/order-intake-clarifications/proposal.md).
