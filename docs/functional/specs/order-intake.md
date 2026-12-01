---
id: OI
status: implemented
owner: Functional analyst
---

# Partner order intake

## Purpose

Partners (installers, DIY chains, webshops) send orders to Contoso Technical Supplies. Order intake
checks each order, passes valid orders to the ERP and tells the partner whether the order was
accepted or rejected. Terms follow the [glossary](../domain/glossary.md); cross-feature rules are in
[business rules](../domain/business-rules.md).

## Channels

- **Order API.** A partner sends one partner order at a time and hears right away whether it's well
  formed. If it isn't, the response lists every problem and nothing is passed on.
- **Batch file.** A partner uploads a CSV file with one or more orders, one row per order line. The
  partner gets no immediate answer; every order in the file leads to a callback.

Example messages: `samples/order.json` and `samples/batch.csv`.

## Flow

1. The order is checked against the acceptance criteria below.
2. A valid order is passed on to the ERP. Messages about the same partner order are handled in the
   order they were received.
3. The ERP accepts the order and returns an ERP order number, or rejects it with a reason. When the
   ERP is temporarily unavailable, Contoso keeps trying.
4. The outcome is announced and the partner gets a callback. Wording follows
   [partner communication](../guidelines/partner-communication.md).

A partner can also cancel an order it sent before. A cancellation follows the same flow.

## Acceptance criteria

- OI-AC-01: An order requires partnerId, partnerOrderRef, at least one line, a delivery address and a
  requested delivery date that is not in the past.
- OI-AC-02: Each line has a SKU and a quantity greater than 0.
- OI-AC-03: The delivery country must be BE, NL, LU or FR. Country codes are accepted case-insensitively.
- OI-AC-04: Each batch file order becomes one queue message. Invalid orders in a batch are rejected
  individually without blocking the rest.
- OI-AC-05: Messages for the same partner order are processed in order (session id =
  partnerId:partnerOrderRef) and duplicates are ignored (message id).
- OI-AC-06: ERP acceptance publishes OrderAccepted.
- OI-AC-07: ERP business rejection publishes OrderRejected with the ERP reason. Transient ERP errors are
  retried.
- OI-AC-08: The partner gets a callback for every accepted or rejected order.

## Out of scope

- Changing an order after it was sent. See the
  [order amendments proposal](../proposedspecs/order-amendments/proposal.md).
- Stock and pricing: the ERP decides those and reports problems as a rejection reason.
- Partner onboarding and registration of callback addresses.

## Open questions
