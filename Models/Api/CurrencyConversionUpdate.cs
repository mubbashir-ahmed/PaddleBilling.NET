using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Conversion settings to change for one currency.</summary>
public sealed class CurrencyConversionUpdate
{
    /// <summary>Whether Paddle automatically converts prices into this currency for a customer whose local currency it is. It doesn't control which currencies you can price in, and it isn't a charge permission.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? Enabled { get; set; }
}
