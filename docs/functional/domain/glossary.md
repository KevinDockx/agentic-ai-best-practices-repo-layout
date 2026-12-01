# Glossary

| Term | Meaning |
|---|---|
| Partner | A business customer that orders from Contoso: an installer, a DIY chain or a webshop, in Belgium, the Netherlands, Luxembourg or France. Identified by a partner id, for example `acme-installers`. |
| Partner order | One order as the partner sees it, identified by the partner id plus the partner's own reference (partner order reference). |
| Partner order reference | The partner's own reference for an order, for example `PO-2026-0412`. Unique per partner. |
| Order type | What the partner asks for: a new order or the cancellation of an earlier one. |
| Order line | One item on an order: a SKU and a quantity. |
| SKU | Stock keeping unit: Contoso's code for one sellable item, for example `HTG-RAD-600x1000`. |
| Delivery address | Street, city, postal code and country where the goods go. Personal data when the recipient is a person. |
| Requested delivery date | The day the partner wants the goods delivered. |
| Batch file | A CSV file a partner uploads with one or more partner orders, one row per order line. |
| Order API | The channel where a partner sends one partner order at a time and gets an immediate answer about its format. |
| ERP | Contoso's enterprise resource planning system. It owns stock, prices and the actual order. |
| ERP order | The order as it exists in the ERP, identified by an ERP order number. |
| Acceptance | The ERP took the order. The partner gets the ERP order number. |
| Rejection | The order won't be processed, either because it failed the intake checks or because the ERP refused it. Always comes with a reason. |
| Transient error | The ERP couldn't answer right now (for example, it's down). Not a rejection: Contoso tries again. |
| Callback | The message Contoso sends to the partner's registered address with the outcome of a partner order. |
| Outcome | Accepted or rejected. Every partner order ends with exactly one outcome per order type. |
