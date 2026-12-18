using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a discount group entity when updating discount groups.</summary>
public sealed class DiscountGroupUpdate
{
    /// <summary>Whether this entity can be used in Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<Status>? Status { get; set; }

    /// <summary>Name of this discount group, typically something short and memorable for categorization. Not shown to customers.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Name { get; set; }
}
