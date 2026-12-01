using Azure.Identity;
using Azure.Storage.Blobs;

namespace Contoso.OrderIntake.Functions;

public interface IBatchStore
{
    Task<TextReader> OpenAsync(
        Uri blobUrl,
        CancellationToken cancellationToken);
}

public class BlobBatchStore(DefaultAzureCredential credential) : IBatchStore
{
    public async Task<TextReader> OpenAsync(
        Uri blobUrl,
        CancellationToken cancellationToken)
    {
        var blob = new BlobClient(blobUrl, credential);
        var stream = await blob.OpenReadAsync(cancellationToken: cancellationToken);
        return new StreamReader(stream);
    }
}
