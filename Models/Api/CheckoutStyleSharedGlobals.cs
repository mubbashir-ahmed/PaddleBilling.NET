namespace PaddleBilling.NET.Models;

/// <summary>Font, maximum width, and padding for the whole checkout.</summary>
public sealed class CheckoutStyleSharedGlobals
{
    /// <summary>Font family for all checkout text. Default: Lato, Helvetica Neue, HelveticaNeue, Helvetica, Arial, sans-serif. One of: Lato, Helvetica Neue, HelveticaNeue, Helvetica, Arial, sans-serif; Arial, Helvetica Neue, HelveticaNeue, Helvetica, sans-serif; Helvetica Neue, HelveticaNeue, Helvetica, Arial, sans-serif; Verdana, Helvetica Neue, HelveticaNeue, Helvetica, Arial, sans-serif; Lucida Grande, Lucida Sans Unicode, Helvetica Neue, HelveticaNeue, Helvetica, Arial, sans-serif; Georgia, serif; Times New Roman, TimesNewRoman, Times, serif.</summary>
    public string? FontFamily { get; set; }

    /// <summary>Maximum width of the checkout container. Default: 643px.</summary>
    public string? MaxWidth { get; set; }

    /// <summary>Whether the checkout container has side padding. Default: true.</summary>
    public bool? UseContainerPadding { get; set; }
}
