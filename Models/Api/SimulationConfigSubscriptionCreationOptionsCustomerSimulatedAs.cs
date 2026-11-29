using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigSubscriptionCreationOptionsCustomerSimulatedAs.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigSubscriptionCreationOptionsCustomerSimulatedAs>))]
public enum SimulationConfigSubscriptionCreationOptionsCustomerSimulatedAs
{
    /// <summary>Simulates as if a new customer enters their details at checkout and Paddle creates a new customer.</summary>
    [JsonStringEnumMemberName("new")]
    New,

    /// <summary>Simulates as if an existing customer enters their details at checkout. Paddle matches it to an existing customer based on the email supplied and creates a new address for that customer.</summary>
    [JsonStringEnumMemberName("existing_email_matched")]
    ExistingEmailMatched,

    /// <summary>Simulates as if existing customer details are prefilled at checkout by passing them to Paddle.js.</summary>
    [JsonStringEnumMemberName("existing_details_prefilled")]
    ExistingDetailsPrefilled,
}
