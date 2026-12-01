using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Functions;

public class FakeErpClient : IErpClient
{
    public Task<ErpResponse> SubmitAsync(
        ErpOrder order,
        CancellationToken cancellationToken)
    {
        var sku = order.Lines[0].ItemCode;
        ErpResponse response = sku switch
        {
            "DISCONTINUED" => new(422, null, "Item is discontinued."),
            "ERP-DOWN" => new(503, null, "ERP unavailable."),
            _ => new(201, $"ERP-{order.ExternalReference}", null)
        };

        return Task.FromResult(response);
    }
}
