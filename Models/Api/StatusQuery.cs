using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether this entity can be used in Paddle.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<StatusQuery>))]
public enum StatusQuery
{
    /// <summary>Return entities where the status is active. Returned entities can be used in Paddle and are returned when listing entities.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Return entities where the status is archived. Returned entities can't be used for billing and aren't returned when listing entities.</summary>
    [JsonStringEnumMemberName("archived")]
    Archived,
}
