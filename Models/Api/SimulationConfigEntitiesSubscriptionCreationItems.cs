using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration resources for subscription creation simulations with items</summary>
public sealed class SimulationConfigEntitiesSubscriptionCreationItems
{
    /// <summary>Unique Paddle ID for this customer entity, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Unique Paddle ID for this address entity, prefixed with add_.</summary>
    public string? AddressId { get; set; }

    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    public string? BusinessId { get; set; }

    /// <summary>Unique Paddle ID for this payment method entity, prefixed with paymtd_.</summary>
    public string? PaymentMethodId { get; set; }

    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    public string? DiscountId { get; set; }

    /// <summary>Items to include on the simulated subscription. Only existing products and prices can be simulated. Non-catalog items aren't supported. At least one recurring price must be provided.</summary>
    public IReadOnlyList<SimulationConfigEntitiesSubscriptionCreationItemsItemsItem>? Items { get; set; }

    /// <summary>Paddle ID of an existing transaction. Simulates passing a transaction ID to Paddle.js.</summary>
    public JsonElement? TransactionId { get; set; }
}
