using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionBillingDetailsUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionBillingDetailsUpdatedAction
{
    /// <summary>The billing details for the subscription's invoices were changed.</summary>
    [JsonStringEnumMemberName("subscription_billing_details_updated")]
    SubscriptionBillingDetailsUpdated,
}
