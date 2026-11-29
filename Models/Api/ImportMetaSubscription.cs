namespace PaddleBilling.NET.Models;

/// <summary>Import information for the subscription entity. null if this entity is not imported.</summary>
public sealed class ImportMetaSubscription
{
    /// <summary>Reference or identifier for this entity from the provider where it was imported from.</summary>
    public string? ExternalId { get; set; }

    /// <summary>Name of the platform or provider where this entity was imported from.</summary>
    public string? ImportedFrom { get; set; }
}
