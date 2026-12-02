using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Scenario for a simulation.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationScenarioEventsType>))]
public enum SimulationScenarioEventsType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates all events sent when a subscription is created.</summary>
    [JsonStringEnumMemberName("subscription_creation")]
    SubscriptionCreation,

    /// <summary>Simulates all events sent when a subscription is renewed.</summary>
    [JsonStringEnumMemberName("subscription_renewal")]
    SubscriptionRenewal,

    /// <summary>Simulates all events sent when a subscription is paused.</summary>
    [JsonStringEnumMemberName("subscription_pause")]
    SubscriptionPause,

    /// <summary>Simulates all events sent when a subscription is resumed.</summary>
    [JsonStringEnumMemberName("subscription_resume")]
    SubscriptionResume,

    /// <summary>Simulates all events sent when a subscription is canceled.</summary>
    [JsonStringEnumMemberName("subscription_cancellation")]
    SubscriptionCancellation,
}
