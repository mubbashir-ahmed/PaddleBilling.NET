using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Time granularity for the datapoints.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<MetricsInterval>))]
public enum MetricsInterval
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    [JsonStringEnumMemberName("day")]
    Day,
}
