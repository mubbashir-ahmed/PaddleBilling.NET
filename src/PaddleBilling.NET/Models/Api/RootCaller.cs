namespace PaddleBilling.NET.Models;

/// <summary>Information about the caller making this request.</summary>
public sealed class RootCaller
{
    /// <summary>Authentication method used for this request. null when the request doesn't have valid credentials.</summary>
    public RootAuthType? AuthType { get; set; }

    /// <summary>Account that the caller is authenticated against. null when the request doesn't have valid credentials.</summary>
    public RootCallerAccount? Account { get; set; }

    /// <summary>Names of the permissions granted to the caller, for example transaction.read. Empty when the request doesn't have valid credentials.</summary>
    public IReadOnlyList<string>? Permissions { get; set; }
}
