using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigSubscriptionCreationOptionsDiscountSimulatedAs.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigSubscriptionCreationOptionsDiscountSimulatedAs>))]
public enum SimulationConfigSubscriptionCreationOptionsDiscountSimulatedAs
{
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
