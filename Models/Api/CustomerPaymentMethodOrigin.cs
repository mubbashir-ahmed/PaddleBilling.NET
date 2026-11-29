using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Describes how this payment method was saved.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CustomerPaymentMethodOrigin>))]
public enum CustomerPaymentMethodOrigin
{
    /// <summary>The customer chose to save the payment method when making a one-off purchase.</summary>
    [JsonStringEnumMemberName("saved_during_purchase")]
    SavedDuringPurchase,

    /// <summary>The payment method automatically saved when the customer purchased a subscription. Deprecated - payment methods are no longer automatically saved.</summary>
    [JsonStringEnumMemberName("subscription")]
    Subscription,

    /// <summary>The customer chose to save the payment method when purchasing a subscription.</summary>
    [JsonStringEnumMemberName("subscription_saved_during_purchase")]
    SubscriptionSavedDuringPurchase,
}
