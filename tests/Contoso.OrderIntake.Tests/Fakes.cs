using Contoso.OrderIntake.Core;
using Contoso.OrderIntake.Functions;

namespace Contoso.OrderIntake.Tests;

public class FakeOrderQueue : IOrderQueue
{
    public List<PartnerOrder> Sent { get; } = [];

    public Task EnqueueAsync(
        PartnerOrder order,
        CancellationToken cancellationToken)
    {
        Sent.Add(order);
        return Task.CompletedTask;
    }
}

public class FakeOrderEvents : IOrderEvents
{
    public List<(string Type, PartnerOrder Order, string Detail)> Published { get; } = [];

    public Task AcceptedAsync(
        PartnerOrder order,
        string erpOrderNumber,
        CancellationToken cancellationToken)
    {
        Published.Add((OrderEventTypes.Accepted, order, erpOrderNumber));
        return Task.CompletedTask;
    }

    public Task RejectedAsync(
        PartnerOrder order,
        string reason,
        CancellationToken cancellationToken)
    {
        Published.Add((OrderEventTypes.Rejected, order, reason));
        return Task.CompletedTask;
    }
}

public class ScriptedErpClient(ErpResponse response) : IErpClient
{
    public List<ErpOrder> Received { get; } = [];

    public Task<ErpResponse> SubmitAsync(
        ErpOrder order,
        CancellationToken cancellationToken)
    {
        Received.Add(order);
        return Task.FromResult(response);
    }
}

public class StubHandler : HttpMessageHandler
{
    public List<(Uri? Url, string Body)> Requests { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Requests.Add((request.RequestUri, await request.Content!.ReadAsStringAsync(cancellationToken)));
        return new HttpResponseMessage(System.Net.HttpStatusCode.OK);
    }
}

public class FixedTime(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
