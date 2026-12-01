namespace Contoso.OrderIntake.Core;

public record ErpOrderLine(
    string ItemCode,
    int Qty);

public record ErpOrder(
    string ExternalReference,
    string Action,
    string DeliveryCountry,
    string DeliveryPostalCode,
    IReadOnlyList<ErpOrderLine> Lines);

public record ErpResponse(
    int StatusCode,
    string? ErpOrderNumber,
    string? Message);

public interface IErpClient
{
    Task<ErpResponse> SubmitAsync(
        ErpOrder order,
        CancellationToken cancellationToken);
}

public class ErpTransientException(string message) : Exception(message);
