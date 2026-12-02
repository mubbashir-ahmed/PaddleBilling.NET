using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How the discount is simulated in a subscription creation simulation.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigSubscriptionCreationOptionsDiscountSimulatedAs>))]
public enum SimulationConfigSubscriptionCreationOptionsDiscountSimulatedAs
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates as if no discount is entered.</summary>
    [JsonStringEnumMemberName("not_provided")]
    NotProvided,

    /// <summary>Simulates as if a discount is prefilled at checkout by passing it to Paddle.js. Requires entities.discount_id.</summary>
    [JsonStringEnumMemberName("prefilled")]
    Prefilled,

    /// <summary>Simulates as if a customer entered a discount at checkout. Requires entities.discount_id.</summary>
    [JsonStringEnumMemberName("entered_by_customer")]
    EnteredByCustomer,
}
