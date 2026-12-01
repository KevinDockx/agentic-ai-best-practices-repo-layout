using Contoso.OrderIntake.Core;
using Contoso.OrderIntake.Functions;

namespace Contoso.OrderIntake.Tests;

public class BatchTests
{
    private const string Header =
        "ref,type,sku,qty,street,city,postalCode,country,deliveryDate\n";

    private static string Row(
        string orderRef,
        string sku,
        string country = "BE",
        string date = "2026-12-10") =>
        $"{orderRef},New,{sku},2,Main St 1,Antwerp,2000,{country},{date}\n";

    [Fact]
    [Trait("AC", "OI-AC-04")]
    public void Rows_are_grouped_into_one_order_per_reference()
    {
        var csv = Header + Row("A", "S1") + Row("A", "S2") + Row("B", "S3");

        var orders = BatchCsvParser.Parse("acme", new StringReader(csv));

        Assert.Equal(2, orders.Count);
        Assert.Equal(2, orders.Single(o => o.PartnerOrderRef == "A").Lines.Count);
    }

    [Fact]
    [Trait("AC", "OI-AC-04")]
    public async Task Each_valid_order_becomes_one_queue_message()
    {
        var queue = new FakeOrderQueue();
        var processor = new BatchProcessor(queue, new FakeOrderEvents(), TestData.Time);
        var csv = Header + Row("A", "S1") + Row("A", "S2") + Row("B", "S3");

        var result = await processor.ProcessAsync("acme", new StringReader(csv), default);

        Assert.Equal(new BatchResult(2, 0), result);
        Assert.Equal(["A", "B"], queue.Sent.Select(o => o.PartnerOrderRef));
    }

    [Fact]
    [Trait("AC", "OI-AC-04")]
    public async Task Invalid_orders_are_rejected_without_blocking_the_rest()
    {
        var queue = new FakeOrderQueue();
        var events = new FakeOrderEvents();
        var processor = new BatchProcessor(queue, events, TestData.Time);
        var csv = Header + Row("A", "S1") + Row("B", "S2", country: "DE") + Row("C", "S3");

        var result = await processor.ProcessAsync("acme", new StringReader(csv), default);

        Assert.Equal(new BatchResult(2, 1), result);
        Assert.Equal(["A", "C"], queue.Sent.Select(o => o.PartnerOrderRef));
        var rejected = Assert.Single(events.Published);
        Assert.Equal(OrderEventTypes.Rejected, rejected.Type);
        Assert.Equal("B", rejected.Order.PartnerOrderRef);
    }

    [Fact]
    [Trait("AC", "OI-AC-04")]
    public void Partner_id_is_taken_from_the_blob_path()
    {
        const string subject =
            "/blobServices/default/containers/partner-batches/blobs/acme/orders.csv";

        Assert.Equal("acme", BlobSubject.PartnerId(subject));
        Assert.Null(BlobSubject.PartnerId(subject.Replace(".csv", ".txt")));
    }
}
