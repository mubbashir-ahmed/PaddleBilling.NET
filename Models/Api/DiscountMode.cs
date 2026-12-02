using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Discount mode. Standard discounts are considered part of your catalog and are shown in the Paddle dashboard.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<DiscountMode>))]
public enum DiscountMode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Standard discount. Can be considered part of your catalog and reused across transactions and subscriptions easily.</summary>
    [JsonStringEnumMemberName("standard")]
    Standard,

    /// <summary>Non-catalog discount. Can be created via the API, or by Paddle for checkout recovery discounts. Not returned when listing or shown in the Paddle dashboard.</summary>
    [JsonStringEnumMemberName("custom")]
    Custom,
}
