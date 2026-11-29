using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this subscription item. Set automatically by Paddle.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ItemSubscriptionStatus>))]
public enum ItemSubscriptionStatus
{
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
