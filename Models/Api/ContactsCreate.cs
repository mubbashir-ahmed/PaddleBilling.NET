namespace PaddleBilling.NET.Models;

/// <summary>ContactsCreate.</summary>
public sealed class ContactsCreate
{
    /// <summary>Full name of this contact.</summary>
    public string? Name { get; set; }

    /// <summary>Email address for this contact.</summary>
    public string? Email { get; set; }
}
