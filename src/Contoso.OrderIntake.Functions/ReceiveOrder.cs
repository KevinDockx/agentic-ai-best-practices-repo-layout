using System.Text.Json;
using Contoso.OrderIntake.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace Contoso.OrderIntake.Functions;

public class ReceiveOrder(
    IOrderQueue queue,
    TimeProvider time)
{
    [Function("ReceiveOrder")]
    public async Task<IActionResult> RunAsync(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "partners/{partnerId}/orders")]
        HttpRequest request,
        string partnerId,
        CancellationToken cancellationToken)
    {
        var order = await ReadOrderAsync(request, cancellationToken);
        if (order is null)
        {
            return Problem(new Dictionary<string, string[]>
            {
                ["body"] = ["Request body must be a valid PartnerOrder."]
            });
        }

        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var errors = OrderValidator.Validate(order, today).ToList();
        if (order.PartnerId != partnerId)
        {
            errors.Add(new("partnerId", "Partner id must match the route."));
        }

        if (errors.Count > 0)
        {
            return Problem(errors
                .GroupBy(e => e.Field)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray()));
        }

        await queue.EnqueueAsync(order, cancellationToken);
        return new AcceptedResult();
    }

    private static async Task<PartnerOrder?> ReadOrderAsync(
        HttpRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return await request.ReadFromJsonAsync<PartnerOrder>(
                OrderJson.Options,
                cancellationToken);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static BadRequestObjectResult Problem(Dictionary<string, string[]> errors) =>
        new(new ValidationProblemDetails(errors));
}
