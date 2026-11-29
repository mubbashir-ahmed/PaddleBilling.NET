namespace PaddleBilling.NET.Models;

/// <summary>Represents a customer portal session.</summary>
public sealed class CustomerPortalSession
{
    /// <summary>Unique Paddle ID for this customer portal session entity, prefixed with cpls_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID of the customer that this customer portal sessions is for, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Authenticated customer portal deep links. For security, the token appended to each link is temporary. You shouldn't store these links.</summary>
    public CustomerPortalSessionUrls? Urls { get; set; }

    /// <summary>RFC 3339 datetime string of when this customer portal session was created.</summary>
    public DateTimeOffset? CreatedAt { get; set; }
}
