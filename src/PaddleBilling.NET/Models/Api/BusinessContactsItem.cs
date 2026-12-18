namespace PaddleBilling.NET.Models;

/// <summary>A contact for a business.</summary>
public sealed class BusinessContactsItem
{
    /// <summary>Full name of this contact.</summary>
    public string? Name { get; set; }

    /// <summary>Email address for this contact.</summary>
    public string? Email { get; set; }
}
