using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionPaymentMethodRemovedAction>))]
public enum SubscriptionHistoryDetailSubscriptionPaymentMethodRemovedAction
{
    /// <summary>A payment method was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_removed")]
    SubscriptionPaymentMethodRemoved,
}
