using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a one-time charge for a subscription.</summary>
public sealed class SubscriptionCharge
{
    /// <summary>When one-time charges should be billed.</summary>
    public required EffectiveFrom EffectiveFrom { get; set; }

    /// <summary>List of one-time charges to bill for. Only prices where the billing_cycle is null may be added. You can charge for items that you've added to your catalog by passing the Paddle ID of an existing price entity, or you can charge for non-catalog items by passing a price object. Non-catalog items can be for existing products, or you can pass a product object as part of your price to charge for a non-catalog product.</summary>
    public required IReadOnlyList<SubscriptionChargeItem> Items { get; set; }

    /// <summary>How Paddle should handle changes made to a subscription or its items if the payment fails during update. If omitted, defaults to prevent_change.</summary>
    public SubscriptionOnPaymentFailure? OnPaymentFailure { get; set; }
}
