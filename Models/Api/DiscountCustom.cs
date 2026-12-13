using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a discount entity for a custom, non-catalog discount.</summary>
public sealed class DiscountCustom
{
    /// <summary>Short description for this discount for your reference. Not shown to customers.</summary>
    public required string Description { get; set; }

    /// <summary>Type of discount. Determines how this discount impacts the checkout or transaction total.</summary>
    public required DiscountType Type { get; set; }

    /// <summary>Amount to discount by. For percentage discounts, must be an amount between 0.01 and 100. For flat and flat_per_seat discounts, amount in the lowest denomination for a currency.</summary>
    public required string Amount { get; set; }

    /// <summary>Whether this discount applies for multiple subscription billing periods (true) or not (false). If omitted, defaults to false.</summary>
    public bool? Recur { get; set; }

    /// <summary>Number of subscription billing periods that this discount recurs for. Requires recur. null if this discount recurs forever. Subscription renewals, midcycle changes, and one-time charges billed to a subscription aren't considered a redemption. times_used is not incremented in these cases.</summary>
    public int? MaximumRecurringIntervals { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Product or price IDs that this discount is for. When including a product ID, all prices for that product can be discounted. null if this discount applies to all products and prices.</summary>
    public IReadOnlyList<string>? RestrictTo { get; set; }
}
