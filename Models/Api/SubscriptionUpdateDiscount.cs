namespace PaddleBilling.NET.Models;

/// <summary>Details of the discount applied to this subscription. Include to add a discount to a subscription. null to remove a discount.</summary>
public sealed class SubscriptionUpdateDiscount
{
    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    public required string Id { get; set; }

    /// <summary>When this discount should take effect from.</summary>
    public required EffectiveFrom EffectiveFrom { get; set; }
}
