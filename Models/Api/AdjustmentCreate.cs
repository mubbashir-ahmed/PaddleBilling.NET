namespace PaddleBilling.NET.Models;

/// <summary>Represents an adjustment entity when creating adjustments.</summary>
public sealed class AdjustmentCreate
{
    /// <summary>How this adjustment impacts the related transaction.</summary>
    public required AdjustmentAction Action { get; set; }

    /// <summary>Type of adjustment. Use full to adjust the grand total for the related transaction. Include an items array when creating a partial adjustment. If omitted, defaults to partial.</summary>
    public AdjustmentType? Type { get; set; }

    /// <summary>Whether the amounts to be adjusted are inclusive or exclusive of tax. If internal, adjusted amounts are considered to be inclusive of tax. If external, Paddle calculates the tax and adds it to the amounts provided. Only valid for adjustments where the type is partial. If omitted, defaults to internal.</summary>
    public AdjustmentTaxMode? TaxMode { get; set; }

    /// <summary>Paddle ID of the transaction that this adjustment is for, prefixed with txn_. Automatically-collected transactions must be completed; manually-collected transactions must have a status of billed or past_due You can't create an adjustment for a transaction that has a refund that's pending approval.</summary>
    public required string TransactionId { get; set; }

    /// <summary>Why this adjustment was created. Appears in the Paddle dashboard. Retained for recordkeeping purposes.</summary>
    public required string Reason { get; set; }

    /// <summary>List of transaction items to adjust. Required if type is not populated or set to partial.</summary>
    public IReadOnlyList<AdjustmentCreateItemsItem>? Items { get; set; }
}
