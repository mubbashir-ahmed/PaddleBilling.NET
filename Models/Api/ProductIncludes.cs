using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a product entity with included entities.</summary>
public sealed class ProductIncludes
{
    /// <summary>Unique Paddle ID for this product, prefixed with pro_.</summary>
    public string? Id { get; set; }

    /// <summary>Name of this product.</summary>
    public string? Name { get; set; }

    /// <summary>Short description for this product.</summary>
    public string? Description { get; set; }

    /// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard.</summary>
    public CatalogType? Type { get; set; }

    /// <summary>Tax category for this product. Used for charging the correct rate of tax. Selected tax category must be enabled on your Paddle account.</summary>
    public TaxCategory? TaxCategory { get; set; }

    /// <summary>Image for this product. Included in the checkout and on some customer documents.</summary>
    public JsonElement? ImageUrl { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Prices for this product. Returned when the include parameter is used with the prices value.</summary>
    public IReadOnlyList<ProductIncludesPricesItem>? Prices { get; set; }
}
