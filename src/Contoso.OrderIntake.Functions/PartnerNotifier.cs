using System.Net.Http.Json;
using Azure.Messaging;
using Contoso.OrderIntake.Core;
using Microsoft.Extensions.Configuration;

namespace Contoso.OrderIntake.Functions;

public record PartnerCallback(
    string EventType,
    string PartnerId,
    string PartnerOrderRef,
    string Status,
    string? ErpOrderNumber,
    string? Reason);

public class PartnerNotifier(
    HttpClient http,
    IConfiguration configuration)
{
    public async Task NotifyAsync(
        CloudEvent cloudEvent,
        CancellationToken cancellationToken)
    {
        var callback = ToCallback(cloudEvent);
        var url = configuration[$"PartnerCallbacks:{callback.PartnerId}"]
            ?? throw new InvalidOperationException(
                $"No callback URL for partner '{callback.PartnerId}'.");

        var response = await http.PostAsJsonAsync(
            url,
            callback,
            OrderJson.Options,
            cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static PartnerCallback ToCallback(CloudEvent cloudEvent)
    {
        var data = cloudEvent.Data!;
        switch (cloudEvent.Type)
        {
            case OrderEventTypes.Accepted:
                var accepted = data.ToObjectFromJson<OrderAcceptedData>(OrderJson.Options)!;
                return new PartnerCallback(
                    cloudEvent.Type,
                    accepted.PartnerId,
                    accepted.PartnerOrderRef,
                    "Accepted",
                    accepted.ErpOrderNumber,
                    null);
            case OrderEventTypes.Rejected:
                var rejected = data.ToObjectFromJson<OrderRejectedData>(OrderJson.Options)!;
                return new PartnerCallback(
                    cloudEvent.Type,
                    rejected.PartnerId,
                    rejected.PartnerOrderRef,
                    "Rejected",
                    null,
                    rejected.Reason);
            default:
                throw new InvalidOperationException(
                    $"Unsupported event type '{cloudEvent.Type}'.");
        }
    }
}
