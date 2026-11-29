using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>The operation that triggered the failed payment attempt.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryPaymentAttemptedOperation>))]
public enum SubscriptionHistoryPaymentAttemptedOperation
{
    /// <summary>An update to the subscription — for example, an item add, remove, quantity change, or billing date move.</summary>
    [JsonStringEnumMemberName("subscription_update")]
    SubscriptionUpdate,

    /// <summary>A one-off charge applied to the subscription.</summary>
    [JsonStringEnumMemberName("subscription_one_off_charge")]
    SubscriptionOneOffCharge,

    /// <summary>An activation of a trialing subscription.</summary>
    [JsonStringEnumMemberName("subscription_activate")]
    SubscriptionActivate,
}
