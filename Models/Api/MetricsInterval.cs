using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Time granularity for the datapoints.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<MetricsInterval>))]
public enum MetricsInterval
{
    [JsonStringEnumMemberName("day")]
    Day,
}
