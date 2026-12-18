using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How the business is simulated in a subscription creation simulation.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigSubscriptionCreationOptionsBusinessSimulatedAs>))]
public enum SimulationConfigSubscriptionCreationOptionsBusinessSimulatedAs
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates as if no business is provided.</summary>
    [JsonStringEnumMemberName("not_provided")]
    NotProvided,

    /// <summary>Simulates as if a customer enters their business details at checkout and Paddle creates a new business.</summary>
    [JsonStringEnumMemberName("new")]
    New,

    /// <summary>Simulates as if an existing business is prefilled at checkout by passing it to Paddle.js.</summary>
    [JsonStringEnumMemberName("existing_details_prefilled")]
    ExistingDetailsPrefilled,
}
