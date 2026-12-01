using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Functions;

public interface IOrderQueue
{
    Task EnqueueAsync(
        PartnerOrder order,
        CancellationToken cancellationToken);
}

public class ServiceBusOrderQueue(ServiceBusClient client) : IOrderQueue
{
    public const string QueueName = "orders";

    public async Task EnqueueAsync(
        PartnerOrder order,
        CancellationToken cancellationToken)
    {
        await using var sender = client.CreateSender(QueueName);
        var message = new ServiceBusMessage(
            JsonSerializer.Serialize(order, OrderJson.Options))
        {
            ContentType = "application/json",
            SessionId = OrderQueueKeys.SessionId(order),
            MessageId = OrderQueueKeys.MessageId(order)
        };

        await sender.SendMessageAsync(message, cancellationToken);
    }
}
