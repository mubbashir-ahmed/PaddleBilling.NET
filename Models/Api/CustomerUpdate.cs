using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a customer entity when updating customers.</summary>
public sealed class CustomerUpdate
{
    /// <summary>Full name.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Name { get; set; }

    /// <summary>Email address for this customer.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Email { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<Status>? Status { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? CustomData { get; set; }

    /// <summary>Valid IETF BCP 47 short form locale tag.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Locale { get; set; }
}
