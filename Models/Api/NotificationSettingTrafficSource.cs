using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether Paddle should deliver real platform events, simulation events or both to this notification destination.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<NotificationSettingTrafficSource>))]
public enum NotificationSettingTrafficSource
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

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
