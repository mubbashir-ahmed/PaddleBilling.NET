using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Operator to use when filtering.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Operator>))]
public enum Operator
{
    /// <summary>Less than.</summary>
    [JsonStringEnumMemberName("lt")]
    Lt,

    /// <summary>Greater than or equal to.</summary>
    [JsonStringEnumMemberName("gte")]
    Gte,
}
