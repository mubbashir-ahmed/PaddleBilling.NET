using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Scheduled change action to filter by.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionScheduledChangeActionFilter>))]
public enum SubscriptionScheduledChangeActionFilter
{
    /// <summary>Include subscriptions with a scheduled change to cancel.</summary>
    [JsonStringEnumMemberName("cancel")]
    Cancel,

    /// <summary>Include subscriptions with a scheduled change to pause.</summary>
    [JsonStringEnumMemberName("pause")]
    Pause,

    /// <summary>Include subscriptions with a scheduled change to resume. Only applies to paused subscriptions.</summary>
    [JsonStringEnumMemberName("resume")]
    Resume,

    /// <summary>Include subscriptions that don't have a scheduled change.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}
