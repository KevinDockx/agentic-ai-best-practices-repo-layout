using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Contoso.OrderIntake.Core;
using Microsoft.Azure.Functions.Worker;

namespace Contoso.OrderIntake.Functions;

public class ForwardOrder(OrderForwarder forwarder)
{
    [Function("ForwardOrder")]
    public async Task RunAsync(
        [ServiceBusTrigger(
            "orders",
            Connection = "ServiceBus",
            IsSessionsEnabled = true)]
        ServiceBusReceivedMessage message,
        CancellationToken cancellationToken)
    {
        var order = message.Body.ToObjectFromJson<PartnerOrder>(OrderJson.Options)
            ?? throw new InvalidOperationException("Message body is not a PartnerOrder.");

        await forwarder.ForwardAsync(order, cancellationToken);
    }
}
