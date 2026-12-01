using System.Text.Json.Serialization;

namespace Contoso.OrderIntake.Core;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OrderType
{
    New,
    Cancel
}

public record Address(
    string Street,
    string City,
    string PostalCode,
    string Country);

public record OrderLine(
    string Sku,
    int Quantity);

public record PartnerOrder(
    string PartnerId,
    string PartnerOrderRef,
    OrderType Type,
    IReadOnlyList<OrderLine> Lines,
    Address DeliveryAddress,
    DateOnly RequestedDeliveryDate);
