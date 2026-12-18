namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="BusinessUpdate.Contacts"/>.</summary>
public sealed class BusinessUpdateContactsItem
{
    /// <summary>Full name of this contact.</summary>
    public string? Name { get; set; }

    /// <summary>Email address for this contact.</summary>
    public required string Email { get; set; }
}
