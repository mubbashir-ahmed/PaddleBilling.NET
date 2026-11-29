using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a product entity when creating products.</summary>
public sealed class ProductCreate
{
    /// <summary>Unique Paddle ID for this product, prefixed with pro_.</summary>
    public string? Id { get; set; }

    /// <summary>Name of this product.</summary>
    public string? Name { get; set; }

    /// <summary>Short description for this product.</summary>
    public string? Description { get; set; }

    /// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard. If omitted, defaults to standard.</summary>
    public CatalogType? Type { get; set; }

    /// <summary>Tax category for this product. Used for charging the correct rate of tax. Selected tax category must be enabled on your Paddle account.</summary>
    public TaxCategory? TaxCategory { get; set; }

    /// <summary>Image for this product. Included in the checkout and on some customer documents.</summary>
    public JsonElement? ImageUrl { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }
}
