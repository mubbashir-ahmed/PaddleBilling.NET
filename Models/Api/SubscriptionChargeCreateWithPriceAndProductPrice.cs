using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Price object for a non-catalog item to charge for. Include a product object to create a non-catalog product for this non-catalog price.</summary>
public sealed class SubscriptionChargeCreateWithPriceAndProductPrice
{
    /// <summary>Internal description for this price, not shown to customers. Typically notes for your team.</summary>
    public required string Description { get; set; }

    /// <summary>Name of this price, shown to customers at checkout and on invoices. Typically describes how often the related product bills.</summary>
    public string? Name { get; set; }

    /// <summary>How tax is calculated for this price.</summary>
    public TaxMode? TaxMode { get; set; }

    /// <summary>Base price. This price applies to all customers, except for customers located in countries where you have unit_price_overrides.</summary>
    public required Money UnitPrice { get; set; }

    /// <summary>List of unit price overrides. Use to override the base price with a custom price and currency for a country or group of countries.</summary>
    public IReadOnlyList<SubscriptionChargeCreateWithPriceAndProductPriceUnitPriceOverridesItem>? UnitPriceOverrides { get; set; }

    /// <summary>Limits on how many times the related product can be purchased at this price. Useful for discount campaigns. If omitted, defaults to 1-100.</summary>
    public PriceQuantity? Quantity { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Product object for a non-catalog item to charge for.</summary>
    public required TransactionSubscriptionProductCreate Product { get; set; }
}
