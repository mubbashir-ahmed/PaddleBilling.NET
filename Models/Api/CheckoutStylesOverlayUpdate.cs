using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the overlay checkout style settings for your account when updating them.</summary>
public sealed class CheckoutStylesOverlayUpdate
{
    /// <summary>Brand color for overlay checkout, as a six-digit hex code including the leading #. Pass null to clear the brand color and fall back to the default checkout color.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? PrimaryCheckoutColor { get; set; }
}
