using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.ListClientTokensQuery.Status"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ClientTokensStatusQuery>))]
public enum ClientTokensStatusQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    [JsonStringEnumMemberName("active")]
    Active,

    [JsonStringEnumMemberName("revoked")]
    Revoked,
}
