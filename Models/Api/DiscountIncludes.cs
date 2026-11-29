using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a discount entity with included entities.</summary>
public sealed class DiscountIncludes
{
    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    public string? Id { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public DiscountStatus? Status { get; set; }

    /// <summary>Short description for this discount for your reference. Not shown to customers.</summary>
    public string? Description { get; set; }

    /// <summary>Whether this discount can be redeemed by customers at checkout (true) or not (false).</summary>
    public bool? EnabledForCheckout { get; set; }

    /// <summary>Unique code that customers can use to apply this discount at checkout. Use letters and numbers only, up to 32 characters. Not case-sensitive.</summary>
    public string? Code { get; set; }

    /// <summary>Type of discount. Determines how this discount impacts the checkout or transaction total.</summary>
    public DiscountType? Type { get; set; }

    /// <summary>Discount mode. Standard discounts are considered part of your catalog and are shown in the Paddle dashboard.</summary>
    public DiscountMode? Mode { get; set; }

    /// <summary>Amount to discount by. For percentage discounts, must be an amount between 0.01 and 100. For flat and flat_per_seat discounts, amount in the lowest denomination for a currency.</summary>
    public string? Amount { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>Whether this discount applies for multiple subscription billing periods (true) or not (false).</summary>
    public bool? Recur { get; set; }

    /// <summary>Number of subscription billing periods that this discount recurs for. Requires recur. null if this discount recurs forever. Subscription renewals, midcycle changes, and one-time charges billed to a subscription aren't considered a redemption. times_used is not incremented in these cases.</summary>
    public int? MaximumRecurringIntervals { get; set; }

    /// <summary>Maximum number of times this discount can be redeemed. This is an overall limit for this discount, rather than a per-customer limit. null if this discount can be redeemed an unlimited amount of times. Paddle counts a usage as a redemption on a checkout, transaction, or the initial application against a subscription. Transactions created for subscription renewals, midcycle changes, and one-time charges aren't considered a redemption. Paddle checks this limit when a discount is applied to a check…</summary>
    public int? UsageLimit { get; set; }

    /// <summary>Product or price IDs that this discount is for. When including a product ID, all prices for that product can be discounted. null if this discount applies to all products and prices.</summary>
    public IReadOnlyList<string>? RestrictTo { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>How many times this discount has been redeemed. Automatically incremented by Paddle. Paddle counts a usage as a redemption on a checkout, transaction, or subscription. Transactions created for subscription renewals, midcycle changes, and one-time charges aren't considered a redemption. Incremented when a transaction completes, rather than when a discount is applied to a checkout. See usage_limit for how this affects enforcement of the limit.</summary>
    public int? TimesUsed { get; set; }

    /// <summary>Unique Paddle ID for this discount group, prefixed with dsg_.</summary>
    public string? DiscountGroupId { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }

    /// <summary>Discount group for this discount. Returned when the include parameter is used with the discount_group value and the discount has a discount_group_id.</summary>
    public DiscountGroup? DiscountGroup { get; set; }
}
