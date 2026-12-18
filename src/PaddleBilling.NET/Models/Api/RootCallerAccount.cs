namespace PaddleBilling.NET.Models;

/// <summary>Account that the caller is authenticated against. null when the request doesn't have valid credentials.</summary>
public sealed class RootCallerAccount
{
    /// <summary>Unique Paddle ID for this account, prefixed with slr_.</summary>
    public string? Id { get; set; }

    /// <summary>Name of this account.</summary>
    public string? Name { get; set; }
}
