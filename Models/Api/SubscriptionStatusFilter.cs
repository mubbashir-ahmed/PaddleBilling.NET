using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Subscription status to filter by.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionStatusFilter>))]
public enum SubscriptionStatusFilter
{
    /// <summary>Include subscriptions that Paddle is billing for and that aren't past due.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Include subscriptions that are canceled.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,

    /// <summary>Include subscriptions that have an overdue payment.</summary>
    [JsonStringEnumMemberName("past_due")]
    PastDue,

    /// <summary>Include subscriptions that are paused.</summary>
    [JsonStringEnumMemberName("paused")]
    Paused,

    /// <summary>Include subscriptions that are in trial.</summary>
    [JsonStringEnumMemberName("trialing")]
    Trialing,
}
