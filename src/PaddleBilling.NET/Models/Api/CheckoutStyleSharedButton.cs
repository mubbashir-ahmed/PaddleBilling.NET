namespace PaddleBilling.NET.Models;

/// <summary>Shared styling of the primary or secondary checkout button.</summary>
public sealed class CheckoutStyleSharedButton
{
    /// <summary>Button corner radius.</summary>
    public string? BorderRadius { get; set; }

    /// <summary>Button border width. Set to 0 to turn the border off.</summary>
    public string? BorderWidth { get; set; }

    /// <summary>Button text size.</summary>
    public string? FontSize { get; set; }

    /// <summary>Button height.</summary>
    public string? Height { get; set; }
}
