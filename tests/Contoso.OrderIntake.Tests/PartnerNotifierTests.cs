using System.Text.Json;
using Azure.Messaging;
using Contoso.OrderIntake.Core;
using Contoso.OrderIntake.Functions;
using Microsoft.Extensions.Configuration;

namespace Contoso.OrderIntake.Tests;

public class PartnerNotifierTests
{
    private static (PartnerNotifier Notifier, StubHandler Handler) Create()
    {
        var handler = new StubHandler();
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PartnerCallbacks:acme-installers"] = "https://partner.example/callbacks"
            })
            .Build();

        return (new PartnerNotifier(new HttpClient(handler), config), handler);
    }

    private static CloudEvent Event(string type, object data) =>
        new(
            "/contoso/order-intake",
            type,
            BinaryData.FromObjectAsJson(data, OrderJson.Options),
            "application/json");

    [Fact]
    [Trait("AC", "OI-AC-08")]
    public async Task Accepted_order_triggers_a_callback()
    {
        var (notifier, handler) = Create();
        var data = new OrderAcceptedData("acme-installers", "PO-1001", "ERP-42");

        await notifier.NotifyAsync(Event(OrderEventTypes.Accepted, data), default);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("https://partner.example/callbacks", request.Url?.ToString());
        var body = JsonDocument.Parse(request.Body).RootElement;
        Assert.Equal("Accepted", body.GetProperty("status").GetString());
        Assert.Equal("ERP-42", body.GetProperty("erpOrderNumber").GetString());
    }

    [Fact]
    [Trait("AC", "OI-AC-08")]
    public async Task Rejected_order_triggers_a_callback_with_the_reason()
    {
        var (notifier, handler) = Create();
        var data = new OrderRejectedData("acme-installers", "PO-1001", "Item is discontinued.");

        await notifier.NotifyAsync(Event(OrderEventTypes.Rejected, data), default);

        var request = Assert.Single(handler.Requests);
        var body = JsonDocument.Parse(request.Body).RootElement;
        Assert.Equal("Rejected", body.GetProperty("status").GetString());
        Assert.Equal("Item is discontinued.", body.GetProperty("reason").GetString());
    }
}
