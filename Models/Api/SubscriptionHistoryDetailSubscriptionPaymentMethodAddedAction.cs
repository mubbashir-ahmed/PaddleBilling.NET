using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionPaymentMethodAddedAction>))]
public enum SubscriptionHistoryDetailSubscriptionPaymentMethodAddedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A payment method was added to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_added")]
    SubscriptionPaymentMethodAdded,
}
