using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>DurationInterval.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DurationInterval>))]
public enum DurationInterval
{
    [JsonStringEnumMemberName("day")]
    Day,

    [JsonStringEnumMemberName("week")]
    Week,

    [JsonStringEnumMemberName("month")]
    Month,

    [JsonStringEnumMemberName("year")]
    Year,
}
