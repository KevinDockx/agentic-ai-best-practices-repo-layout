namespace Contoso.OrderIntake.Functions;

public static class BlobSubject
{
    private const string Prefix = "/blobServices/default/containers/partner-batches/blobs/";

    public static string? PartnerId(string subject)
    {
        if (!subject.StartsWith(Prefix, StringComparison.Ordinal))
        {
            return null;
        }

        var parts = subject[Prefix.Length..].Split('/');
        return parts.Length == 2 && parts[1].EndsWith(".csv", StringComparison.OrdinalIgnoreCase)
            ? parts[0]
            : null;
    }
}
