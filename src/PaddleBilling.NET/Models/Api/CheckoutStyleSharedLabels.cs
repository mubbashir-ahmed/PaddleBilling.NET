namespace PaddleBilling.NET.Models;

/// <summary>Shared styling of the checkout field labels.</summary>
public sealed class CheckoutStyleSharedLabels
{
    /// <summary>Field label text size. Default: 15px.</summary>
    public string? FontSize { get; set; }

    /// <summary>Field label weight. Default: normal.</summary>
    public CheckoutStyleLabelFontWeight? FontWeight { get; set; }

    /// <summary>Position of field labels. On mobile, labels always show at the top left. Default: left.</summary>
    public CheckoutStyleLabelPosition? Position { get; set; }

    /// <summary>Whether field labels are shown. Default: true.</summary>
    public bool? Visible { get; set; }
}
