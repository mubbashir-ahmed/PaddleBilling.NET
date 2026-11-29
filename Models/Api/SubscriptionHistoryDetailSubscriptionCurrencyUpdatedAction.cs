using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionCurrencyUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionCurrencyUpdatedAction
{
    /// <summary>The currency the subscription is billed in was changed.</summary>
    [JsonStringEnumMemberName("subscription_currency_updated")]
    SubscriptionCurrencyUpdated,
}
