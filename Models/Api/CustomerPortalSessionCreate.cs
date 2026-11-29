namespace PaddleBilling.NET.Models;

/// <summary>Represents a customer portal session creation request.</summary>
public sealed class CustomerPortalSessionCreate
{
    /// <summary>List of subscriptions to create authenticated customer portal deep links for.</summary>
    public IReadOnlyList<string>? SubscriptionIds { get; set; }
}
