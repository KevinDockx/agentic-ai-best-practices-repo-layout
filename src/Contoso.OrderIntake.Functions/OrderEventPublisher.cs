using Azure.Messaging;
using Azure.Messaging.EventGrid;
using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Functions;

public interface IOrderEvents
{
    Task AcceptedAsync(
        PartnerOrder order,
        string erpOrderNumber,
        CancellationToken cancellationToken);

    Task RejectedAsync(
        PartnerOrder order,
        string reason,
        CancellationToken cancellationToken);
}

public class EventGridOrderEvents(EventGridPublisherClient publisher) : IOrderEvents
{
    private const string Source = "/contoso/order-intake";

    public Task AcceptedAsync(
        PartnerOrder order,
        string erpOrderNumber,
        CancellationToken cancellationToken) =>
        SendAsync(
            order,
            OrderEventTypes.Accepted,
            new OrderAcceptedData(order.PartnerId, order.PartnerOrderRef, erpOrderNumber),
            cancellationToken);

    public Task RejectedAsync(
        PartnerOrder order,
        string reason,
        CancellationToken cancellationToken) =>
        SendAsync(
            order,
            OrderEventTypes.Rejected,
            new OrderRejectedData(order.PartnerId, order.PartnerOrderRef, reason),
            cancellationToken);

    private async Task SendAsync(
        PartnerOrder order,
        string type,
        object data,
        CancellationToken cancellationToken)
    {
        var cloudEvent = new CloudEvent(
            Source,
            type,
            BinaryData.FromObjectAsJson(data, OrderJson.Options),
            "application/json")
        {
            Subject = $"partners/{order.PartnerId}/orders/{order.PartnerOrderRef}"
        };

        await publisher.SendEventAsync(cloudEvent, cancellationToken);
    }
}
