using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>The type of actor that performed this action.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ActorType>))]
public enum ActorType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Action was performed by a customer.</summary>
    [JsonStringEnumMemberName("customer")]
    Customer,

    /// <summary>Action was performed by a Paddle user account.</summary>
    [JsonStringEnumMemberName("user")]
    User,

    /// <summary>Action was performed by an API key.</summary>
    [JsonStringEnumMemberName("api_key")]
    ApiKey,

    /// <summary>Action was performed by a member of the Paddle team.</summary>
    [JsonStringEnumMemberName("paddle_staff")]
    PaddleStaff,

    /// <summary>Action was performed by a publisher (app) acting on behalf of a user or seller.</summary>
    [JsonStringEnumMemberName("publisher")]
    Publisher,

    /// <summary>Action was performed by an internal system process.</summary>
    [JsonStringEnumMemberName("system")]
    System,
}
