using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionBillingDateUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBillingDateUpdatedAction
{
    /// <summary>The date the subscription next renews was changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_date_updated")]
    SubscriptionBillingDateUpdated,
}
