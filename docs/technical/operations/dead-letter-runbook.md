# Dead-letter runbook

Two places where order intake parks messages it couldn't handle. Investigation (steps 1 and 2) can
be done by the [azure-investigator agent](../../../.github/agents/azure-investigator.agent.md);
peeking and resubmitting are human steps. Roles: [access model](access-model.md).

## Service Bus: `orders` dead-letter queue

A message lands here after 5 failed deliveries (`MaxDeliveryCountExceeded`) or when it expires. The
partner hasn't had a callback for that order yet.

1. **Count.** `az servicebus queue show -g <rg> --namespace-name <sb> -n orders --query countDetails`,
   or [dead-letter-count.kql](../../../.github/skills/investigate-azure-issue/queries/dead-letter-count.kql)
   for the trend.
2. **Find the cause.** Run
   [exceptions-by-operation.kql](../../../.github/skills/investigate-azure-issue/queries/exceptions-by-operation.kql)
   and look at `ForwardOrder`. `ErpTransientException` means the ERP was down for longer than the
   retries; anything else is a bug or bad data. Use
   [trace-order.kql](../../../.github/skills/investigate-azure-issue/queries/trace-order.kql) for one
   order.
3. **Peek.** Service Bus Explorer in the portal, dead-letter tab (Azure Service Bus Data Receiver).
   Check `DeadLetterReason`, the session id (`partnerId:partnerOrderRef`) and the order type. The body
   contains a delivery address: don't copy it out.
4. **Fix the cause first.** A bug gets a fix, tests and a deployment. Resubmitting before that only
   dead-letters the message again.
5. **Check ordering.** Later messages for the same session were processed without the dead-lettered
   one. If a cancellation for that order already went through, don't resubmit the original order;
   tell the partner instead.
6. **Resubmit.** Service Bus Explorer, re-send the selected messages (Data Receiver and Data Sender).
   The message keeps its message id, so a resend within 10 minutes of the original is dropped as a
   duplicate.
7. **Verify.** The order shows `ForwardOrder` success in `trace-order.kql` and the partner got a
   callback.

## Event Grid: `eventgrid-deadletter` container

On the host storage account. Event Grid writes a blob per undeliverable event after its retries
(24 hours or 30 attempts by default).

- **`process-batch-file` dead letters**: a batch file was never processed. Find the blob name in the
  dead-lettered event, check `ProcessBatchFile` failures, fix the cause, then upload the file again
  under a new name. Remove orders that were already processed from it first: after 10 minutes,
  duplicate detection doesn't catch them.
- **`notify-partner` dead letters**: the partner didn't get a callback, usually because their endpoint
  was down or no `PartnerCallbacks__<partnerId>` setting exists. The order itself is fine. There's no
  replay tool yet: fix the cause and send the partner the outcome through their account manager.

Reading these blobs needs Storage Blob Data Reader on the host storage account.
