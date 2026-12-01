using System.Globalization;

namespace Contoso.OrderIntake.Core;

// Columns: partnerOrderRef,type,sku,quantity,street,city,postalCode,country,requestedDeliveryDate
public static class BatchCsvParser
{
    public static IReadOnlyList<PartnerOrder> Parse(
        string partnerId,
        TextReader reader)
    {
        var rows = new List<string[]>();
        _ = reader.ReadLine();
        while (reader.ReadLine() is { } line)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                rows.Add(line.Split(',')
                    .Select(c => c.Trim())
                    .Concat(Enumerable.Repeat("", 9))
                    .ToArray());
            }
        }

        return rows
            .GroupBy(r => r[0])
            .Select(g => ToOrder(partnerId, g.Key, g.ToList()))
            .ToList();
    }

    private static PartnerOrder ToOrder(
        string partnerId,
        string orderRef,
        List<string[]> rows)
    {
        var first = rows[0];
        var type = Enum.TryParse<OrderType>(first[1], true, out var t) ? t : OrderType.New;
        var date = DateOnly.TryParse(first[8], CultureInfo.InvariantCulture, out var d)
            ? d
            : DateOnly.MinValue;

        return new PartnerOrder(
            partnerId,
            orderRef,
            type,
            rows.Select(ToLine).ToList(),
            new Address(first[4], first[5], first[6], first[7]),
            date);
    }

    private static OrderLine ToLine(string[] row) =>
        new(row[2], int.TryParse(row[3], out var qty) ? qty : 0);
}
