using System.Text.Json;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Tests.Serialization;

public class SubscriptionHistoryDetailTests
{
    [Fact]
    public void Detail_reads_as_the_type_for_its_action()
    {
        var entry = JsonSerializer.Deserialize<SubscriptionHistory>(
            """{"id":"subhis_1","detail":{"action":"subscription_canceled","effective_from":"immediately"}}""",
            PaddleBillingJsonOptions.Default)!;

        var canceled = entry.Detail.Should().BeOfType<SubscriptionHistoryDetailSubscriptionCanceled>().Subject;
        canceled.Action.Should().Be(SubscriptionHistoryDetailSubscriptionCanceledAction.SubscriptionCanceled);
        canceled.EffectiveFrom.Should().Be(SubscriptionHistoryCanceledEffectiveFrom.Immediately);
    }

    [Fact]
    public void Unknown_actions_keep_the_raw_detail_and_write_it_back()
    {
        const string json = """{"action":"subscription_teleported","destination":"mars"}""";

        var detail = JsonSerializer.Deserialize<SubscriptionHistoryDetail>(json, PaddleBillingJsonOptions.Default);

        var unknown = detail.Should().BeOfType<UnknownSubscriptionHistoryDetail>().Subject;
        unknown.Action.Should().Be("subscription_teleported");
        unknown.Raw.GetProperty("destination").GetString().Should().Be("mars");
        JsonSerializer.Serialize<SubscriptionHistoryDetail>(unknown, PaddleBillingJsonOptions.Default).Should().Be(json);
    }

    [Fact]
    public void Known_details_write_their_own_shape()
    {
        SubscriptionHistoryDetail detail = new SubscriptionHistoryDetailSubscriptionCanceled
        {
            Action = SubscriptionHistoryDetailSubscriptionCanceledAction.SubscriptionCanceled,
            EffectiveFrom = SubscriptionHistoryCanceledEffectiveFrom.Immediately,
        };

        JsonSerializer.Serialize(detail, PaddleBillingJsonOptions.Default)
            .Should().Be("""{"action":"subscription_canceled","effective_from":"immediately"}""");
    }
}
