using Contoso.OrderIntake.Core;
using Contoso.OrderIntake.Functions;

namespace Contoso.OrderIntake.Tests;

public class OrderForwarderTests
{
    private static async Task<FakeOrderEvents> ForwardAsync(ErpResponse response)
    {
        var events = new FakeOrderEvents();
        var forwarder = new OrderForwarder(new ScriptedErpClient(response), events);
        await forwarder.ForwardAsync(TestData.Order(), default);
        return events;
    }

    [Fact]
    [Trait("AC", "OI-AC-06")]
    public async Task Erp_acceptance_publishes_order_accepted()
    {
        var events = await ForwardAsync(new ErpResponse(201, "ERP-42", null));

        var published = Assert.Single(events.Published);
        Assert.Equal(OrderEventTypes.Accepted, published.Type);
        Assert.Equal("ERP-42", published.Detail);
    }

    [Fact]
    [Trait("AC", "OI-AC-07")]
    public async Task Erp_business_rejection_publishes_order_rejected_with_reason()
    {
        var events = await ForwardAsync(new ErpResponse(422, null, "Item is discontinued."));

        var published = Assert.Single(events.Published);
        Assert.Equal(OrderEventTypes.Rejected, published.Type);
        Assert.Equal("Item is discontinued.", published.Detail);
    }

    [Theory]
    [InlineData(500)]
    [InlineData(503)]
    [Trait("AC", "OI-AC-07")]
    public async Task Transient_erp_errors_throw_so_service_bus_retries(int status)
    {
        var events = new FakeOrderEvents();
        var forwarder = new OrderForwarder(
            new ScriptedErpClient(new ErpResponse(status, null, null)),
            events);

        await Assert.ThrowsAsync<ErpTransientException>(
            () => forwarder.ForwardAsync(TestData.Order(), default));
        Assert.Empty(events.Published);
    }

    [Fact]
    [Trait("AC", "OI-AC-06")]
    public async Task Order_is_sent_to_the_erp_in_erp_format()
    {
        var erp = new ScriptedErpClient(new ErpResponse(201, "ERP-1", null));
        var forwarder = new OrderForwarder(erp, new FakeOrderEvents());

        await forwarder.ForwardAsync(TestData.Order(country: "NL"), default);

        Assert.Equal("NLD", Assert.Single(erp.Received).DeliveryCountry);
    }
}
