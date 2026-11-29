using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>ScheduledChangeActionQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ScheduledChangeActionQuery>))]
public enum ScheduledChangeActionQuery
{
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
