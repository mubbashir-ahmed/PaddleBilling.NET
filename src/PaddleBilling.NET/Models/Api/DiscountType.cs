using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of discount. Determines how this discount impacts the checkout or transaction total.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<DiscountType>))]
public enum DiscountType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Discounts a checkout or transaction by a flat amount, for example -$100. Requires currency_code.</summary>
    [JsonStringEnumMemberName("flat")]
    Flat,

    /// <summary>Discounts a checkout or transaction by a flat amount per unit, for example -$100 per user. Requires currency_code.</summary>
    [JsonStringEnumMemberName("flat_per_seat")]
    FlatPerSeat,

    /// <summary>Discounts a checkout or transaction by a percentage of the total, for example -10%. Maximum 100%.</summary>
    [JsonStringEnumMemberName("percentage")]
    Percentage,
}
