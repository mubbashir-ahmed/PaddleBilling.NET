using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a customer entity when creating customers.</summary>
public sealed class CustomerCreate
{
    /// <summary>Full name.</summary>
    public string? Name { get; set; }

    /// <summary>Email address for this customer.</summary>
    public required string Email { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Valid IETF BCP 47 short form locale tag. If omitted, defaults to en.</summary>
    public string? Locale { get; set; }
}
