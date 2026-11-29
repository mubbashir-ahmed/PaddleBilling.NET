using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this client-side token.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ClientTokenStatus>))]
public enum ClientTokenStatus
{
    /// <summary>Client-side token is active. The token can be used to authenticate Paddle.js.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Client-side token is revoked. The token can't be used to authenticate Paddle.js.</summary>
    [JsonStringEnumMemberName("revoked")]
    Revoked,
}
