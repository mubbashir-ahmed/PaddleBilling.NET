using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a discount entity when updating discounts.</summary>
public sealed class DiscountUpdate
{
    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Id { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DiscountStatus>? Status { get; set; }

    /// <summary>Short description for this discount for your reference. Not shown to customers.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Description { get; set; }

    /// <summary>Whether this discount can be redeemed by customers at checkout (true) or not (false).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? EnabledForCheckout { get; set; }

    /// <summary>Unique code that customers can use to apply this discount at checkout. Use letters and numbers only, up to 32 characters. Not case-sensitive.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Code { get; set; }

    /// <summary>Type of discount. Determines how this discount impacts the checkout or transaction total.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DiscountType>? Type { get; set; }

    /// <summary>Discount mode. Standard discounts are considered part of your catalog and are shown in the Paddle dashboard.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DiscountMode>? Mode { get; set; }

    /// <summary>Amount to discount by. For percentage discounts, must be an amount between 0.01 and 100. For flat and flat_per_seat discounts, amount in the lowest denomination for a currency.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Amount { get; set; }

    /// <summary>Supported three-letter ISO 4217 currency code.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CurrencyCode>? CurrencyCode { get; set; }

    /// <summary>Whether this discount applies for multiple subscription billing periods (true) or not (false).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? Recur { get; set; }

    /// <summary>Number of subscription billing periods that this discount recurs for. Requires recur. null if this discount recurs forever. Subscription renewals, midcycle changes, and one-time charges billed to a subscription aren't considered a redemption. times_used is not incremented in these cases.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<int>? MaximumRecurringIntervals { get; set; }

    /// <summary>Maximum number of times this discount can be redeemed. This is an overall limit for this discount, rather than a per-customer limit. null if this discount can be redeemed an unlimited amount of times. Paddle counts a usage as a redemption on a checkout, transaction, or the initial application against a subscription. Transactions created for subscription renewals, midcycle changes, and one-time charges aren't considered a redemption. Paddle checks this limit when a discount is applied to a check…</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<int>? UsageLimit { get; set; }

    /// <summary>Product or price IDs that this discount is for. When including a product ID, all prices for that product can be discounted. null if this discount applies to all products and prices.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<IReadOnlyList<string>>? RestrictTo { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DateTimeOffset>? ExpiresAt { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? CustomData { get; set; }

    /// <summary>How many times this discount has been redeemed. Automatically incremented by Paddle. Paddle counts a usage as a redemption on a checkout, transaction, or subscription. Transactions created for subscription renewals, midcycle changes, and one-time charges aren't considered a redemption. Incremented when a transaction completes, rather than when a discount is applied to a checkout. See usage_limit for how this affects enforcement of the limit.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<int>? TimesUsed { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DateTimeOffset>? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DateTimeOffset>? UpdatedAt { get; set; }

    /// <summary>Unique Paddle ID for this discount group, prefixed with dsg_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? DiscountGroupId { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<ImportMeta>? ImportMeta { get; set; }
}
