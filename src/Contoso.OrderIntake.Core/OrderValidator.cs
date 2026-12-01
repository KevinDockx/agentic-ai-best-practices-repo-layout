namespace Contoso.OrderIntake.Core;

public record ValidationError(
    string Field,
    string Message);

public static class OrderValidator
{
    private static readonly HashSet<string> Countries =
        new(["BE", "NL", "LU", "FR"], StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyList<ValidationError> Validate(
        PartnerOrder order,
        DateOnly today)
    {
        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(order.PartnerId))
        {
            errors.Add(new("partnerId", "Partner id is required."));
        }

        if (string.IsNullOrWhiteSpace(order.PartnerOrderRef))
        {
            errors.Add(new("partnerOrderRef", "Partner order reference is required."));
        }

        if (order.RequestedDeliveryDate < today)
        {
            errors.Add(new("requestedDeliveryDate", "Delivery date is in the past."));
        }

        ValidateLines(order, errors);
        ValidateAddress(order, errors);
        return errors;
    }

    private static void ValidateLines(
        PartnerOrder order,
        List<ValidationError> errors)
    {
        if (order.Lines is null || order.Lines.Count == 0)
        {
            errors.Add(new("lines", "At least one order line is required."));
            return;
        }

        for (var i = 0; i < order.Lines.Count; i++)
        {
            var line = order.Lines[i];
            if (string.IsNullOrWhiteSpace(line.Sku))
            {
                errors.Add(new($"lines[{i}].sku", "SKU is required."));
            }

            if (line.Quantity <= 0)
            {
                errors.Add(new($"lines[{i}].quantity", "Quantity must be greater than 0."));
            }
        }
    }

    private static void ValidateAddress(
        PartnerOrder order,
        List<ValidationError> errors)
    {
        if (order.DeliveryAddress is null)
        {
            errors.Add(new("deliveryAddress", "Delivery address is required."));
            return;
        }

        if (!Countries.Contains(order.DeliveryAddress.Country ?? ""))
        {
            errors.Add(new(
                "deliveryAddress.country",
                "Country must be BE, NL, LU or FR."));
        }
    }
}
