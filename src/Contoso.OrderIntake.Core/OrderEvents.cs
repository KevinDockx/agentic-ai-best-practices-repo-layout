namespace Contoso.OrderIntake.Core;

public static class OrderEventTypes
{
    public const string Accepted = "Contoso.OrderIntake.OrderAccepted";
    public const string Rejected = "Contoso.OrderIntake.OrderRejected";
}

public record OrderAcceptedData(
    string PartnerId,
    string PartnerOrderRef,
    string ErpOrderNumber);

public record OrderRejectedData(
    string PartnerId,
    string PartnerOrderRef,
    string Reason);
