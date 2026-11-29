using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a price entity when creating prices.</summary>
public sealed class PriceCreate
{
    /// <summary>Unique Paddle ID for this price, prefixed with pri_.</summary>
    public string? Id { get; set; }

    /// <summary>Internal description for this price, not shown to customers. Typically notes for your team.</summary>
    public string? Description { get; set; }

    /// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard. If omitted, defaults to standard.</summary>
    public CatalogType? Type { get; set; }

    /// <summary>Name of this price, shown to customers at checkout and on invoices. Typically describes how often the related product bills.</summary>
    public string? Name { get; set; }

    /// <summary>Paddle ID for the product that this price is for, prefixed with pro_.</summary>
    public string? ProductId { get; set; }

    /// <summary>How often this price should be charged. null if price is non-recurring (one-time). If omitted, defaults to null.</summary>
    public Duration? BillingCycle { get; set; }

    /// <summary>Trial period for the product related to this price. The billing cycle begins once the trial period is over. null for no trial period. Requires billing_cycle. If omitted, defaults to null.</summary>
    public PriceTrialDurationCreate? TrialPeriod { get; set; }

    /// <summary>How tax is calculated for this price. If omitted, defaults to account_setting.</summary>
    public TaxMode? TaxMode { get; set; }

    /// <summary>Base price. This price applies to all customers, except for customers located in countries where you have unit_price_overrides.</summary>
    public Money? UnitPrice { get; set; }

    /// <summary>List of unit price overrides. Use to override the base price with a custom price and currency for a country or group of countries.</summary>
    public IReadOnlyList<PriceCreateUnitPriceOverridesItem>? UnitPriceOverrides { get; set; }

    /// <summary>Limits on how many times the related product can be purchased at this price. Useful for discount campaigns. If omitted, defaults to 1-100.</summary>
    public PriceQuantity? Quantity { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }
}
