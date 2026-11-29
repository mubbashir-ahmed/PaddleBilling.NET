using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents an error.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ErrorResponseType>))]
public enum ErrorResponseType
{
    /// <summary>Typically means there's a problem with the request that you made.</summary>
    [JsonStringEnumMemberName("request_error")]
    RequestError,

    /// <summary>Typically means there's a problem with the Paddle API.</summary>
    [JsonStringEnumMemberName("api_error")]
    ApiError,
}
