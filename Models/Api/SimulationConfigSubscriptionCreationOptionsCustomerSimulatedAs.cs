using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How the customer is simulated in a subscription creation simulation.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigSubscriptionCreationOptionsCustomerSimulatedAs>))]
public enum SimulationConfigSubscriptionCreationOptionsCustomerSimulatedAs
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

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
