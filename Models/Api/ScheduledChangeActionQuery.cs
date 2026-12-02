using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.ListSubscriptionsQuery.ScheduledChangeAction"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ScheduledChangeActionQuery>))]
public enum ScheduledChangeActionQuery
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Return subscriptions with a scheduled change to cancel.</summary>
    [JsonStringEnumMemberName("cancel")]
    Cancel,

    /// <summary>Return subscriptions with a scheduled change to pause.</summary>
    [JsonStringEnumMemberName("pause")]
    Pause,

    /// <summary>Return subscriptions with a scheduled change to resume. Only returned for paused subscriptions.</summary>
    [JsonStringEnumMemberName("resume")]
    Resume,

    /// <summary>Return subscriptions that do not have a scheduled change.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}
