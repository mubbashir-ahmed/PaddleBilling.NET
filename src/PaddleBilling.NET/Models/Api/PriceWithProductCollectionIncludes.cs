using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a price entity with included entities, including product collections.</summary>
public sealed class PriceWithProductCollectionIncludes
{
    /// <summary>Unique Paddle ID for this price, prefixed with pri_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID for the product that this price is for, prefixed with pro_.</summary>
    public string? ProductId { get; set; }

    /// <summary>Internal description for this price, not shown to customers. Typically notes for your team.</summary>
    public string? Description { get; set; }

    /// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard.</summary>
    public CatalogType? Type { get; set; }

    /// <summary>Name of this price, shown to customers at checkout and on invoices. Typically describes how often the related product bills.</summary>
    public string? Name { get; set; }

    /// <summary>How often this price should be charged. null if price is non-recurring (one-time).</summary>
    public Duration? BillingCycle { get; set; }

    /// <summary>Trial period for the product related to this price. The billing cycle begins once the trial period is over. null for no trial period. Requires billing_cycle.</summary>
    public PriceTrialDuration? TrialPeriod { get; set; }

    /// <summary>How tax is calculated for this price.</summary>
    public TaxMode? TaxMode { get; set; }

    /// <summary>Base price. This price applies to all customers, except for customers located in countries where you have unit_price_overrides.</summary>
    public Money? UnitPrice { get; set; }

    /// <summary>List of unit price overrides. Use to override the base price with a custom price and currency for a country or group of countries.</summary>
    public IReadOnlyList<PriceWithProductCollectionIncludesUnitPriceOverridesItem>? UnitPriceOverrides { get; set; }

    /// <summary>Limits on how many times the related product can be purchased at this price. Useful for discount campaigns.</summary>
    public PriceQuantity? Quantity { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Related product for this price. Returned when the include parameter is used with the product value.</summary>
    public Product? Product { get; set; }
}
