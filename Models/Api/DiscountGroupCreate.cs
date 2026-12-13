namespace PaddleBilling.NET.Models;

/// <summary>Represents a discount group entity when creating discount groups.</summary>
public sealed class DiscountGroupCreate
{
    /// <summary>Name of this discount group, typically something short and memorable for categorization. Not shown to customers.</summary>
    public required string Name { get; set; }
}
