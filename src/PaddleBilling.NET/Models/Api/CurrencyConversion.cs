namespace PaddleBilling.NET.Models;

/// <summary>Conversion settings for one currency.</summary>
public sealed class CurrencyConversion
{
    /// <summary>Whether Paddle automatically converts prices into this currency for a customer whose local currency it is. It doesn't control which currencies you can price in, and it isn't a charge permission.</summary>
    public bool? Enabled { get; set; }
}
