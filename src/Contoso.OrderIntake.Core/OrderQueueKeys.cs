namespace Contoso.OrderIntake.Core;

public static class OrderQueueKeys
{
    public static string SessionId(PartnerOrder order) =>
        $"{order.PartnerId}:{order.PartnerOrderRef}";

    public static string MessageId(PartnerOrder order) =>
        $"{SessionId(order)}:{order.Type}";
}
