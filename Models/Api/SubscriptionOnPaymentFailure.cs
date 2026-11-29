using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How Paddle should handle changes made to a subscription or its items if the payment fails during update. If omitted, defaults to prevent_change.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionOnPaymentFailure>))]
public enum SubscriptionOnPaymentFailure
{
    /// <summary>In case of payment failure, prevent the change to the subscription from applying.</summary>
    [JsonStringEnumMemberName("prevent_change")]
    PreventChange,

    /// <summary>In case of payment failure, apply the change and update the subscription.</summary>
    [JsonStringEnumMemberName("apply_change")]
    ApplyChange,
}
