using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>ClientTokensStatusQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ClientTokensStatusQuery>))]
public enum ClientTokensStatusQuery
{
    [JsonStringEnumMemberName("active")]
    Active,

    [JsonStringEnumMemberName("revoked")]
    Revoked,
}
