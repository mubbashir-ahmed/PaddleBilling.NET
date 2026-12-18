namespace PaddleBilling.NET.Models;

/// <summary>Represents the tax settings for your account.</summary>
public sealed class TaxSettings
{
    /// <summary>Default setting of how tax is calculated for prices. Used when prices have a tax_mode of account_setting.</summary>
    public DefaultTaxMode? DefaultTaxMode { get; set; }
}
