using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether Paddle should deliver real platform events, simulation events or both to this notification destination.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<NotificationSettingTrafficSource>))]
public enum NotificationSettingTrafficSource
{
    /// <summary>Deliver real platform events to this notification destination.</summary>
    [JsonStringEnumMemberName("platform")]
    Platform,

    /// <summary>Deliver simulation events to this notification destination.</summary>
    [JsonStringEnumMemberName("simulation")]
    Simulation,

    /// <summary>Deliver platform and simulation events to this notification destination.</summary>
    [JsonStringEnumMemberName("all")]
    All,
}
