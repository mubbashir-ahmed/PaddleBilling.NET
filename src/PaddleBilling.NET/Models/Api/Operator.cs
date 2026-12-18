using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Operator to use when filtering.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<Operator>))]
public enum Operator
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Less than.</summary>
    [JsonStringEnumMemberName("lt")]
    Lt,

    /// <summary>Greater than or equal to.</summary>
    [JsonStringEnumMemberName("gte")]
    Gte,
}
