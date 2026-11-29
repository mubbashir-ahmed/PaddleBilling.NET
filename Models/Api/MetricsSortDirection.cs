using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Sort direction for a metric ordering.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<MetricsSortDirection>))]
public enum MetricsSortDirection
{
    /// <summary>Ascending order.</summary>
    [JsonStringEnumMemberName("asc")]
    Asc,

    /// <summary>Descending order.</summary>
    [JsonStringEnumMemberName("desc")]
    Desc,
}
