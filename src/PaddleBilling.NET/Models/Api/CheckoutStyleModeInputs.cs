namespace PaddleBilling.NET.Models;

/// <summary>Styling of the checkout input fields.</summary>
public sealed class CheckoutStyleModeInputs
{
    /// <summary>Background color of the text and select inputs.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Border color of the text and select inputs.</summary>
    public string? BorderColor { get; set; }

    /// <summary>Styling of checkboxes.</summary>
    public CheckoutStyleModeInputsCheckbox? Checkbox { get; set; }

    /// <summary>Text color of the text and select inputs, focused or not.</summary>
    public string? Color { get; set; }

    /// <summary>Styling of text fields.</summary>
    public CheckoutStyleModeInputsText? Text { get; set; }
}
