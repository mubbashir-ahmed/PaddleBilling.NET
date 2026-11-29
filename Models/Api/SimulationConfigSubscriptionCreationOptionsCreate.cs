namespace PaddleBilling.NET.Models;

/// <summary>Options to configure subscription creation simulations.</summary>
public sealed class SimulationConfigSubscriptionCreationOptionsCreate
{
    /// <summary>Determines which webhooks are sent based on whether a new or existing customer subscribes, and how their details are entered if they're an existing customer. If omitted, defaults to new.</summary>
    public SimulationConfigSubscriptionCreationOptionsCustomerSimulatedAs? CustomerSimulatedAs { get; set; }

    /// <summary>Determines which webhooks are sent based on whether a new, existing, or no business was provided. If omitted, defaults to not_provided.</summary>
    public SimulationConfigSubscriptionCreationOptionsBusinessSimulatedAs? BusinessSimulatedAs { get; set; }

    /// <summary>Determines which webhooks are sent based on whether a discount is used and how it's entered. If omitted, defaults to not_provided.</summary>
    public SimulationConfigSubscriptionCreationOptionsDiscountSimulatedAs? DiscountSimulatedAs { get; set; }
}
