using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the tax settings for your account when updating them.</summary>
public sealed class TaxSettingsUpdate
{
    /// <summary>Default setting of how tax is calculated for prices. Used when prices have a tax_mode of account_setting.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<DefaultTaxMode>? DefaultTaxMode { get; set; }
}
