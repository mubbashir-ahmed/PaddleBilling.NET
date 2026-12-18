namespace PaddleBilling.NET.Models;

/// <summary>Represents the business identity of an account.</summary>
public sealed class AccountDetails
{
    /// <summary>Unique Paddle ID for this account, prefixed with slr_.</summary>
    public string? Id { get; set; }

    /// <summary>Numeric ID for this account. Include this value when contacting Paddle support. Use id to identify this account programmatically.</summary>
    public string? LegacyId { get; set; }

    /// <summary>Registered legal name of the business that operates this account. Shown at checkout. Only Paddle can change this, so contact Paddle support to update it.</summary>
    public string? LegalName { get; set; }

    /// <summary>Name shown to customers on invoices, receipts, and in the Paddle customer portal. Only Paddle can change this, so contact Paddle support to update it.</summary>
    public string? DisplayName { get; set; }

    /// <summary>Website for the product or service sold through this account. Only Paddle can change this, so contact Paddle support to update it.</summary>
    public string? Website { get; set; }

    /// <summary>Email address for this entity.</summary>
    public string? Email { get; set; }
}
