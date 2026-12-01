using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Functions;

public class OrderForwarder(
    IErpClient erp,
    IOrderEvents events)
{
    public async Task ForwardAsync(
        PartnerOrder order,
        CancellationToken cancellationToken)
    {
        var erpOrder = ErpOrderMapper.Map(order);
        var response = await erp.SubmitAsync(erpOrder, cancellationToken);

        switch (response.StatusCode)
        {
            case >= 200 and < 300:
                await events.AcceptedAsync(
                    order,
                    response.ErpOrderNumber ?? "",
                    cancellationToken);
                break;
            case >= 400 and < 500:
                await events.RejectedAsync(
                    order,
                    response.Message ?? "Rejected by ERP.",
                    cancellationToken);
                break;
            default:
                throw new ErpTransientException(
                    $"ERP returned {response.StatusCode}.");
        }
    }
}
