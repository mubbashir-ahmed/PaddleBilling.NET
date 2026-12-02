using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionBillingDateUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBillingDateUpdatedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The date the subscription next renews was changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_date_updated")]
    SubscriptionBillingDateUpdated,
}
