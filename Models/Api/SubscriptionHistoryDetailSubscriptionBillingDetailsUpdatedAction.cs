using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionBillingDetailsUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBillingDetailsUpdatedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The billing details for the subscription's invoices were changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_details_updated")]
    SubscriptionBillingDetailsUpdated,
}
