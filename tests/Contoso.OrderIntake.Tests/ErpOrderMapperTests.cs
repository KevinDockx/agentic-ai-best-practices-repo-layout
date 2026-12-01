using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Tests;

public class ErpOrderMapperTests
{
    [Theory]
    [InlineData("BE", "BEL")]
    [InlineData("NL", "NLD")]
    [InlineData("LU", "LUX")]
    [InlineData("FR", "FRA")]
    [Trait("AC", "OI-AC-06")]
    public void Country_is_mapped_to_alpha3(string country, string expected)
    {
        var erpOrder = ErpOrderMapper.Map(TestData.Order(country));

        Assert.Equal(expected, erpOrder.DeliveryCountry);
    }

    [Fact]
    [Trait("AC", "OI-AC-06")]
    public void Lines_and_reference_are_mapped()
    {
        var erpOrder = ErpOrderMapper.Map(TestData.Order());

        Assert.Equal("acme-installers:PO-1001", erpOrder.ExternalReference);
        Assert.Equal(new ErpOrderLine("PIPE-15", 4), Assert.Single(erpOrder.Lines));
    }

    [Theory]
    [InlineData(OrderType.New, "CREATE")]
    [InlineData(OrderType.Cancel, "CANCEL")]
    [Trait("AC", "OI-AC-06")]
    public void Order_type_is_mapped_to_action(OrderType type, string action) =>
        Assert.Equal(action, ErpOrderMapper.Map(TestData.Order(type: type)).Action);
}
