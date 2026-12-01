using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Tests;

public static class TestData
{
    public static readonly DateOnly Today = new(2026, 12, 1);
    public static readonly FixedTime Time = new(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));

    public static PartnerOrder Order(
        string country = "BE",
        string sku = "PIPE-15",
        string orderRef = "PO-1001",
        OrderType type = OrderType.New) =>
        new(
            "acme-installers",
            orderRef,
            type,
            [new OrderLine(sku, 4)],
            new Address("Rue de la Loi 1", "Brussels", "1000", country),
            Today.AddDays(3));
}
