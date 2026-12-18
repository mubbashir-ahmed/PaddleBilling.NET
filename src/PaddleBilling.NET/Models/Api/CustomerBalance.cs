namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="CreditBalance.Balance"/>.</summary>
public sealed class CustomerBalance
{
    /// <summary>Total amount of credit available to use.</summary>
    public string? Available { get; set; }

    /// <summary>Total amount of credit temporarily reserved for billed transactions.</summary>
    public string? Reserved { get; set; }

    /// <summary>Total amount of credit used.</summary>
    public string? Used { get; set; }
}
