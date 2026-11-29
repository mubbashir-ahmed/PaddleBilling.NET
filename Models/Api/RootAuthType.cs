using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Authentication method used for this request. null when the request doesn't have valid credentials.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<RootAuthType>))]
public enum RootAuthType
{
    /// <summary>Authenticated with an API key.</summary>
    [JsonStringEnumMemberName("api_key")]
    ApiKey,

    /// <summary>Authenticated with an OAuth access token, like the one a live Paddle MCP server connection uses.</summary>
    [JsonStringEnumMemberName("oauth")]
    Oauth,

    /// <summary>Authenticated with a client-side token, used by Paddle.js.</summary>
    [JsonStringEnumMemberName("client_token")]
    ClientToken,

    /// <summary>Authenticated with a Paddle dashboard session.</summary>
    [JsonStringEnumMemberName("session")]
    Session,
}
