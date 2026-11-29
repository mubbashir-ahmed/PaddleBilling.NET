using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a client-side token entity.</summary>
public sealed class ClientTokenUpdate
{
    /// <summary>Status of this client-side token.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<ClientTokenStatus>? Status { get; set; }
}
