using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a product entity when updating products.</summary>
public sealed class ProductUpdate
{
    /// <summary>Name of this product.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Name { get; set; }

    /// <summary>Short description for this product.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Description { get; set; }

    /// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CatalogType>? Type { get; set; }

    /// <summary>Tax category for this product. Used for charging the correct rate of tax. Selected tax category must be enabled on your Paddle account.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<TaxCategory>? TaxCategory { get; set; }

    /// <summary>Image for this product. Included in the checkout and on some customer documents.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? ImageUrl { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? CustomData { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<Status>? Status { get; set; }
}
