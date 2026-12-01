using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Tests;

public class OrderValidatorTests
{
    private static IReadOnlyList<ValidationError> Validate(PartnerOrder order) =>
        OrderValidator.Validate(order, TestData.Today);

    [Fact]
    [Trait("AC", "OI-AC-01")]
    public void Valid_order_has_no_errors() =>
        Assert.Empty(Validate(TestData.Order()));

    [Theory]
    [InlineData("", "PO-1", "partnerId")]
    [InlineData("acme", " ", "partnerOrderRef")]
    [Trait("AC", "OI-AC-01")]
    public void Missing_identifiers_are_reported(
        string partnerId,
        string orderRef,
        string field)
    {
        var order = TestData.Order() with { PartnerId = partnerId, PartnerOrderRef = orderRef };

        Assert.Contains(Validate(order), e => e.Field == field);
    }

    [Fact]
    [Trait("AC", "OI-AC-01")]
    public void Order_without_lines_is_rejected()
    {
        var order = TestData.Order() with { Lines = [] };

        Assert.Contains(Validate(order), e => e.Field == "lines");
    }

    [Fact]
    [Trait("AC", "OI-AC-01")]
    public void Order_without_address_is_rejected()
    {
        var order = TestData.Order() with { DeliveryAddress = null! };

        Assert.Contains(Validate(order), e => e.Field == "deliveryAddress");
    }

    [Fact]
    [Trait("AC", "OI-AC-01")]
    public void Past_delivery_date_is_rejected()
    {
        var order = TestData.Order() with { RequestedDeliveryDate = TestData.Today.AddDays(-1) };

        Assert.Contains(Validate(order), e => e.Field == "requestedDeliveryDate");
    }

    [Fact]
    [Trait("AC", "OI-AC-01")]
    public void Delivery_today_is_accepted()
    {
        var order = TestData.Order() with { RequestedDeliveryDate = TestData.Today };

        Assert.Empty(Validate(order));
    }

    [Fact]
    [Trait("AC", "OI-AC-02")]
    public void Line_without_sku_is_rejected()
    {
        var order = TestData.Order(sku: "");

        Assert.Contains(Validate(order), e => e.Field == "lines[0].sku");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [Trait("AC", "OI-AC-02")]
    public void Line_quantity_must_be_positive(int quantity)
    {
        var order = TestData.Order() with { Lines = [new OrderLine("PIPE-15", quantity)] };

        Assert.Contains(Validate(order), e => e.Field == "lines[0].quantity");
    }

    [Theory]
    [InlineData("BE")]
    [InlineData("NL")]
    [InlineData("LU")]
    [InlineData("FR")]
    [Trait("AC", "OI-AC-03")]
    public void Supported_countries_are_accepted(string country) =>
        Assert.Empty(Validate(TestData.Order(country)));

    [Theory]
    [InlineData("be")]
    [InlineData("nl")]
    [InlineData("lu")]
    [InlineData("fr")]
    [InlineData("Fr")]
    [Trait("AC", "OI-AC-03")]
    public void Country_codes_are_case_insensitive(string country) =>
        Assert.Empty(Validate(TestData.Order(country)));

    [Theory]
    [InlineData("DE")]
    [InlineData("")]
    [Trait("AC", "OI-AC-03")]
    public void Unsupported_countries_are_rejected(string country) =>
        Assert.Contains(Validate(TestData.Order(country)), e => e.Field == "deliveryAddress.country");
}
