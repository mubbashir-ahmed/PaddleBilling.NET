using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this subscription item. Set automatically by Paddle.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ItemSubscriptionStatus>))]
public enum ItemSubscriptionStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>This item is active. It is not in trial and Paddle bills for it.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>This item is not active. Set when the related subscription is paused.</summary>
    [JsonStringEnumMemberName("inactive")]
    Inactive,

    /// <summary>This item is in trial. Paddle has not billed for it.</summary>
    [JsonStringEnumMemberName("trialing")]
    Trialing,
}
