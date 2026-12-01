using System.Text.Json;

namespace Contoso.OrderIntake.Core;

public static class OrderJson
{
    public static JsonSerializerOptions Options { get; } =
        new(JsonSerializerDefaults.Web);
}
