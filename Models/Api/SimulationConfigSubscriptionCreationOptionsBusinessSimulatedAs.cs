using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigSubscriptionCreationOptionsBusinessSimulatedAs.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigSubscriptionCreationOptionsBusinessSimulatedAs>))]
public enum SimulationConfigSubscriptionCreationOptionsBusinessSimulatedAs
{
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
