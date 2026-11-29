using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionCustomerUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionCustomerUpdatedAction
{
    /// <summary>The customer the subscription belongs to was changed.</summary>
    [JsonStringEnumMemberName("subscription_customer_updated")]
    SubscriptionCustomerUpdated,
}
