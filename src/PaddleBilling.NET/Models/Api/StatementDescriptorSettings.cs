namespace PaddleBilling.NET.Models;

/// <summary>Represents the statement descriptor settings for your account.</summary>
public sealed class StatementDescriptorSettings
{
    /// <summary>Name that appears on the customer's bank or card statement. 2-10 characters. May contain uppercase letters, digits, spaces, and dots; must contain at least one letter; dots can't be the first or last character.</summary>
    public string? Name { get; set; }

    /// <summary>What a customer sees on their statement. Set automatically by Paddle based on name. Which value applies depends on how the customer pays, which isn't something you choose.</summary>
    public StatementDescriptorPreview? Preview { get; set; }
}
