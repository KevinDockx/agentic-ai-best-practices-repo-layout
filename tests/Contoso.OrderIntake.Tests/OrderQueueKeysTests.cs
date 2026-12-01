using Contoso.OrderIntake.Core;

namespace Contoso.OrderIntake.Tests;

public class OrderQueueKeysTests
{
    [Fact]
    [Trait("AC", "OI-AC-05")]
    public void Session_id_groups_messages_per_partner_order()
    {
        var created = TestData.Order(type: OrderType.New);
        var cancelled = TestData.Order(type: OrderType.Cancel);

        Assert.Equal("acme-installers:PO-1001", OrderQueueKeys.SessionId(created));
        Assert.Equal(OrderQueueKeys.SessionId(created), OrderQueueKeys.SessionId(cancelled));
    }

    [Fact]
    [Trait("AC", "OI-AC-05")]
    public void Message_id_is_stable_for_duplicates_and_differs_per_type()
    {
        var first = OrderQueueKeys.MessageId(TestData.Order());
        var duplicate = OrderQueueKeys.MessageId(TestData.Order());
        var cancel = OrderQueueKeys.MessageId(TestData.Order(type: OrderType.Cancel));

        Assert.Equal(first, duplicate);
        Assert.NotEqual(first, cancel);
    }
}
