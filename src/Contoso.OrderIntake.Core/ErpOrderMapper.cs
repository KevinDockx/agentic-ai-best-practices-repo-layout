namespace Contoso.OrderIntake.Core;

public static class ErpOrderMapper
{
    private static readonly Dictionary<string, string> CountryCodes = new()
    {
        ["BE"] = "BEL",
        ["NL"] = "NLD",
        ["LU"] = "LUX",
        ["FR"] = "FRA"
    };

    public static ErpOrder Map(PartnerOrder order)
    {
        return new ErpOrder(
            OrderQueueKeys.SessionId(order),
            order.Type == OrderType.Cancel ? "CANCEL" : "CREATE",
            CountryCodes[order.DeliveryAddress.Country],
            order.DeliveryAddress.PostalCode,
            order.Lines
                .Select(l => new ErpOrderLine(l.Sku, l.Quantity))
                .ToList());
    }
}
