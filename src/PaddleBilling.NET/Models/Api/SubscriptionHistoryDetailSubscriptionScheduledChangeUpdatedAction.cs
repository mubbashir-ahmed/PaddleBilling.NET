using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionScheduledChangeUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionScheduledChangeUpdatedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A scheduled change on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_scheduled_change_updated")]
    SubscriptionScheduledChangeUpdated,
}
