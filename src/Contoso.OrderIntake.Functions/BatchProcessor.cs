using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Functions;

public record BatchResult(
    int Queued,
    int Rejected);

public class BatchProcessor(
    IOrderQueue queue,
    IOrderEvents events,
    TimeProvider time)
{
    public async Task<BatchResult> ProcessAsync(
        string partnerId,
        TextReader reader,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var queued = 0;
        var rejected = 0;

        foreach (var order in BatchCsvParser.Parse(partnerId, reader))
        {
            var errors = OrderValidator.Validate(order, today);
            if (errors.Count == 0)
            {
                await queue.EnqueueAsync(order, cancellationToken);
                queued++;
                continue;
            }

            var reason = string.Join(" ", errors.Select(e => e.Message));
            await events.RejectedAsync(order, reason, cancellationToken);
            rejected++;
        }

        return new BatchResult(queued, rejected);
    }
}
