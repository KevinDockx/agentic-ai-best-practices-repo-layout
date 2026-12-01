# Business rules

Rules that hold across features. Feature specs apply them in their acceptance criteria.

- **BR-01 Delivery area.** Contoso delivers to Belgium (BE), the Netherlands (NL), Luxembourg (LU)
  and France (FR) only.
- **BR-02 Partners only.** Only registered partners can place orders. A partner can only place and
  see its own orders.
- **BR-03 One reference, one order.** A partner order reference identifies one order per partner.
  Sending the same order twice must not lead to two ERP orders.
- **BR-04 Order of events.** What a partner sends about one partner order (the order, then its
  cancellation) is handled in the order it was sent.
- **BR-05 The ERP decides.** Stock, prices and whether an order is feasible are the ERP's call.
  Intake only checks that an order is complete and within the delivery area.
- **BR-06 Never lose an order.** An order that passed the intake checks ends in an acceptance or a
  rejection. A temporary ERP problem delays an order; it never drops it.
- **BR-07 Always answer.** Every partner order gets an outcome the partner can act on. See
  [partner communication](../guidelines/partner-communication.md).
- **BR-08 Personal data.** Delivery addresses can identify a person. They're used to deliver the
  order and aren't shown to anyone who doesn't need them.
