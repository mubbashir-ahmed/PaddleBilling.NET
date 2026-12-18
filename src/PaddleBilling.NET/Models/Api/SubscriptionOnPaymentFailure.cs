using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How Paddle should handle changes made to a subscription or its items if the payment fails during update. If omitted, defaults to prevent_change.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionOnPaymentFailure>))]
public enum SubscriptionOnPaymentFailure
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>In case of payment failure, prevent the change to the subscription from applying.</summary>
    [JsonStringEnumMemberName("prevent_change")]
    PreventChange,

    /// <summary>In case of payment failure, apply the change and update the subscription.</summary>
    [JsonStringEnumMemberName("apply_change")]
    ApplyChange,
}
