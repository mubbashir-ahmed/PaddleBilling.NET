namespace PaddleBilling.NET.Models;

/// <summary>Shared styling of the checkout input fields.</summary>
public sealed class CheckoutStyleSharedInputs
{
    /// <summary>Corner radius of the text and select inputs. Default: 4px.</summary>
    public string? BorderRadius { get; set; }

    /// <summary>Border width of the text and select inputs. Default: 1px.</summary>
    public string? BorderWidth { get; set; }

    /// <summary>Whether the text and select inputs have a box shadow. Default: true.</summary>
    public bool? BoxShadow { get; set; }

    /// <summary>Shared styling of checkboxes.</summary>
    public CheckoutStyleSharedInputsCheckbox? Checkbox { get; set; }

    /// <summary>Text size of the text and select inputs. Default: 14px.</summary>
    public string? FontSize { get; set; }

    /// <summary>Height of the text and select inputs. Default: 40px.</summary>
    public string? Height { get; set; }
}
