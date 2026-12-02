using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How a transaction was created.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<TransactionOrigin>))]
public enum TransactionOrigin
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Transaction created via the Paddle API.</summary>
    [JsonStringEnumMemberName("api")]
    Api,

    /// <summary>Transaction created automatically by Paddle as a result of a one-time charge for a subscription.</summary>
    [JsonStringEnumMemberName("subscription_charge")]
    SubscriptionCharge,

    /// <summary>Transaction created automatically as part of updating a payment method. May be a zero value transaction.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_change")]
    SubscriptionPaymentMethodChange,

    /// <summary>Transaction created automatically by Paddle as a result of a subscription renewal.</summary>
    [JsonStringEnumMemberName("subscription_recurring")]
    SubscriptionRecurring,

    /// <summary>Transaction created automatically by Paddle as a result of an update to a subscription.</summary>
    [JsonStringEnumMemberName("subscription_update")]
    SubscriptionUpdate,

    /// <summary>Transaction created automatically by Paddle.js for a checkout.</summary>
    [JsonStringEnumMemberName("web")]
    Web,
}
