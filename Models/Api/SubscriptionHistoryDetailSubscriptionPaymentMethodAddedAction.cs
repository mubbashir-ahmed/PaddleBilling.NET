using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionPaymentMethodAddedAction>))]
public enum SubscriptionHistoryDetailSubscriptionPaymentMethodAddedAction
{
    /// <summary>A payment method was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_added")]
    SubscriptionPaymentMethodAdded,
}
