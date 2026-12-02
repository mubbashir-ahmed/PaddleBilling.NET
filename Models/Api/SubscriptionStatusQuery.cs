using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.ListSubscriptionsQuery.Status"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionStatusQuery>))]
public enum SubscriptionStatusQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Return subscriptions where the status is active. Returned subscriptions are active and Paddle is billing for them.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Return subscriptions where the status is canceled. Returned subscriptions are canceled.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,

    /// <summary>Return subscriptions where the status is past_due. Returned subscriptions have an overdue payment.</summary>
    [JsonStringEnumMemberName("past_due")]
    PastDue,

    /// <summary>Return subscriptions where the status is paused. Returned subscriptions are paused.</summary>
    [JsonStringEnumMemberName("paused")]
    Paused,

    /// <summary>Return subscriptions where the status is trialing. Returned subscriptions are in trial.</summary>
    [JsonStringEnumMemberName("trialing")]
    Trialing,
}
