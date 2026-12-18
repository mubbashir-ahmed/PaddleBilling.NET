using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the balance currency settings for your account when updating them.</summary>
public sealed class BalanceCurrencyUpdate
{
    /// <summary>Currency that you'd like your Paddle balance to be held in and paid out from. If more than one currency is in enabled, it must be one of them.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<BalanceCurrencyCode>? Preferred { get; set; }
}
