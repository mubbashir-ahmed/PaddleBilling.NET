using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of discount. Determines how this discount impacts the checkout or transaction total.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DiscountType>))]
public enum DiscountType
{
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
