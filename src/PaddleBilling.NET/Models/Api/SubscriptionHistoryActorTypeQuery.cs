using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.ListSubscriptionHistoryQuery.ActorType"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryActorTypeQuery>))]
public enum SubscriptionHistoryActorTypeQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Return history entries where the actor type is customer. The action was performed by a customer.</summary>
    [JsonStringEnumMemberName("customer")]
    Customer,

    /// <summary>Return history entries where the actor type is user. The action was performed by a Paddle user account.</summary>
    [JsonStringEnumMemberName("user")]
    User,

    /// <summary>Return history entries where the actor type is api_key. The action was performed by an API key.</summary>
    [JsonStringEnumMemberName("api_key")]
    ApiKey,

    /// <summary>Return history entries where the actor type is paddle_staff. The action was performed by a member of the Paddle team.</summary>
    [JsonStringEnumMemberName("paddle_staff")]
    PaddleStaff,

    /// <summary>Return history entries where the actor type is publisher. The action was performed by a publisher (app) acting on behalf of a user or seller.</summary>
    [JsonStringEnumMemberName("publisher")]
    Publisher,

    /// <summary>Return history entries where the actor type is system. The action was performed by an internal system process.</summary>
    [JsonStringEnumMemberName("system")]
    System,
}
