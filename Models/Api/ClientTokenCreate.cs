namespace PaddleBilling.NET.Models;

/// <summary>Represents a client-side token entity.</summary>
public sealed class ClientTokenCreate
{
    /// <summary>Short name of this client-side token. Typically unique and human-identifiable.</summary>
    public required string Name { get; set; }

    /// <summary>Short description of this client-side token. Typically gives details about what the token is used for and where it's used.</summary>
    public string? Description { get; set; }
}
