using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportFilterBalanceName>))]
public enum ReportFilterBalanceName
{
    /// <summary>Filter by balance change updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("updated_at")]
    UpdatedAt,
}
