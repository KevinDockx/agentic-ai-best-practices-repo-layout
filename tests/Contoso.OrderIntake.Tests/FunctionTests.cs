using System.Text;
using System.Text.Json;
using Contoso.OrderIntake.Core;
using Contoso.OrderIntake.Functions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.OrderIntake.Tests;

public class FunctionTests
{
    private static HttpRequest Request(object body)
    {
        var context = new DefaultHttpContext();
        var json = JsonSerializer.Serialize(body, OrderJson.Options);
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        context.Request.ContentType = "application/json";
        return context.Request;
    }

    [Fact]
    [Trait("AC", "OI-AC-05")]
    public async Task Valid_order_returns_202_and_is_queued()
    {
        var queue = new FakeOrderQueue();
        var function = new ReceiveOrder(queue, TestData.Time);

        var result = await function.RunAsync(
            Request(TestData.Order()),
            "acme-installers",
            default);

        Assert.IsType<AcceptedResult>(result);
        Assert.Single(queue.Sent);
    }

    [Fact]
    [Trait("AC", "OI-AC-01")]
    public async Task Invalid_order_returns_400_problem_details()
    {
        var queue = new FakeOrderQueue();
        var function = new ReceiveOrder(queue, TestData.Time);
        var order = TestData.Order() with { Lines = [] };

        var result = await function.RunAsync(
            Request(order),
            "acme-installers",
            default);

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        var problem = Assert.IsType<ValidationProblemDetails>(bad.Value);
        Assert.Contains("lines", problem.Errors.Keys);
        Assert.Empty(queue.Sent);
    }

    [Fact]
    [Trait("AC", "OI-AC-01")]
    public async Task Route_partner_must_match_the_order_partner()
    {
        var function = new ReceiveOrder(new FakeOrderQueue(), TestData.Time);

        var result = await function.RunAsync(
            Request(TestData.Order()),
            "someone-else",
            default);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
