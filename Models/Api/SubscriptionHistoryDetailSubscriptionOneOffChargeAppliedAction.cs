using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionOneOffChargeAppliedAction>))]
public enum SubscriptionHistoryDetailSubscriptionOneOffChargeAppliedAction
{
    /// <summary>A one-time charge was applied to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_one_off_charge_applied")]
    SubscriptionOneOffChargeApplied,
}
