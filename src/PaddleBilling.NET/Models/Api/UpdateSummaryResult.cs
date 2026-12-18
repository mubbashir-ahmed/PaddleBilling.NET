namespace PaddleBilling.NET.Models;

/// <summary>Details of the result of credits and charges. Where the total of any credit adjustments is greater than the total charge, the result is a prorated credit; otherwise, the result is a prorated charge.</summary>
public sealed class UpdateSummaryResult
{
    /// <summary>Whether the subscription change results in a prorated credit or a charge.</summary>
    public UpdateSummaryResultAction? Action { get; set; }

    /// <summary>Amount representing the result of this update, either a charge or a credit.</summary>
    public string? Amount { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for the transaction or adjustment.</summary>
    public CurrencyCode? CurrencyCode { get; set; }
}
