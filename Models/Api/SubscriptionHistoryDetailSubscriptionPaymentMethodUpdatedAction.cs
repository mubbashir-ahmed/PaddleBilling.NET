using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionPaymentMethodUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionPaymentMethodUpdatedAction
{
    /// <summary>The payment method on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_updated")]
    SubscriptionPaymentMethodUpdated,
}
