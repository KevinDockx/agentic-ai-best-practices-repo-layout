using Azure.Messaging;
using Microsoft.Azure.Functions.Worker;

namespace Contoso.OrderIntake.Functions;

public class NotifyPartner(PartnerNotifier notifier)
{
    [Function("NotifyPartner")]
    public Task RunAsync(
        [EventGridTrigger] CloudEvent cloudEvent,
        CancellationToken cancellationToken) =>
        notifier.NotifyAsync(cloudEvent, cancellationToken);
}
