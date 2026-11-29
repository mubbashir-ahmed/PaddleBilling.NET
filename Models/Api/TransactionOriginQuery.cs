using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>TransactionOriginQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<TransactionOriginQuery>))]
public enum TransactionOriginQuery
{
    /// <summary>Return transactions where the origin is api. Returned transactions were created by the Paddle API.</summary>
    [JsonStringEnumMemberName("api")]
    Api,

    /// <summary>Return transactions where the origin is subscription_charge. Returned transactions were created automatically by Paddle as a result of a one-time charge for a subscription.</summary>
    [JsonStringEnumMemberName("subscription_charge")]
    SubscriptionCharge,

    /// <summary>Return transactions where the origin is subscription_payment_method_change. Returned transactions were created automatically as part of updating a payment method. May be a zero value transaction.</summary>
    [JsonStringEnumMemberName("subscription_payment_method_change")]
    SubscriptionPaymentMethodChange,

    /// <summary>Return transactions where the origin is subscription_recurring. Returned transactions were created automatically by Paddle as a result of a subscription renewal.</summary>
    [JsonStringEnumMemberName("subscription_recurring")]
    SubscriptionRecurring,

    /// <summary>Return transactions where the origin is subscription_update. Returned transactions were created automatically by Paddle as a result of an update to a subscription.</summary>
    [JsonStringEnumMemberName("subscription_update")]
    SubscriptionUpdate,

    /// <summary>Return transactions where the origin is subscription_import. Returned transactions that were created automatically by Paddle as a result of a subscription import.</summary>
    [JsonStringEnumMemberName("subscription_import")]
    SubscriptionImport,

    /// <summary>Return transactions where the origin is web. Returned transactions were created automatically by Paddle.js for a checkout.</summary>
    [JsonStringEnumMemberName("web")]
    Web,
}
