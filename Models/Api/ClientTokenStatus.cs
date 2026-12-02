using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this client-side token.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ClientTokenStatus>))]
public enum ClientTokenStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Client-side token is active. The token can be used to authenticate Paddle.js.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Client-side token is revoked. The token can't be used to authenticate Paddle.js.</summary>
    [JsonStringEnumMemberName("revoked")]
    Revoked,
}
