using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents an error.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ErrorResponseType>))]
public enum ErrorResponseType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Typically means there's a problem with the request that you made.</summary>
    [JsonStringEnumMemberName("request_error")]
    RequestError,

    /// <summary>Typically means there's a problem with the Paddle API.</summary>
    [JsonStringEnumMemberName("api_error")]
    ApiError,
}
