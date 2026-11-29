namespace PaddleBilling.NET.Models;

/// <summary>Authenticated customer portal deep links that aren't associated with a specific entity.</summary>
public sealed class CustomerPortalSessionUrlsGeneral
{
    /// <summary>Link to the overview page in the customer portal.</summary>
    public string? Overview { get; set; }
}
