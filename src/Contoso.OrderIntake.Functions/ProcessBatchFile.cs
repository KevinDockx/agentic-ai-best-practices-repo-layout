using Azure.Messaging.EventGrid;
using Azure.Messaging.EventGrid.SystemEvents;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Contoso.OrderIntake.Functions;

public class ProcessBatchFile(
    BatchProcessor processor,
    IBatchStore store,
    ILogger<ProcessBatchFile> logger)
{
    [Function("ProcessBatchFile")]
    public async Task RunAsync(
        [EventGridTrigger] EventGridEvent gridEvent,
        CancellationToken cancellationToken)
    {
        var partnerId = BlobSubject.PartnerId(gridEvent.Subject);
        if (partnerId is null)
        {
            logger.LogWarning("Ignoring blob event {Subject}.", gridEvent.Subject);
            return;
        }

        var created = gridEvent.Data?.ToObjectFromJson<StorageBlobCreatedEventData>()
            ?? throw new InvalidOperationException("Event has no blob data.");
        using var reader = await store.OpenAsync(
            new Uri(created.Url),
            cancellationToken);
        var result = await processor.ProcessAsync(
            partnerId,
            reader,
            cancellationToken);

        logger.LogInformation(
            "Batch for {PartnerId}: {Queued} queued, {Rejected} rejected.",
            partnerId,
            result.Queued,
            result.Rejected);
    }
}
