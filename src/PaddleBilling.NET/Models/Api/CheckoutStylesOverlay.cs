namespace PaddleBilling.NET.Models;

/// <summary>Represents the overlay checkout style settings for your account.</summary>
public sealed class CheckoutStylesOverlay
{
    /// <summary>Brand color for overlay checkout, as a six-digit hex code including the leading #. null when no brand color is set, in which case the default checkout color applies.</summary>
    public string? PrimaryCheckoutColor { get; set; }
}
