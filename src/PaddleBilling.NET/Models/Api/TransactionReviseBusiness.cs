namespace PaddleBilling.NET.Models;

/// <summary>Revised business information for this transaction.</summary>
public sealed class TransactionReviseBusiness
{
    /// <summary>Revised name of the business for this transaction.</summary>
    public string? Name { get; set; }

    /// <summary>Revised tax or VAT number for this transaction. You can't remove a valid tax or VAT number, only replace it with another valid one. Paddle automatically creates an adjustment to refund any tax where applicable.</summary>
    public string? TaxIdentifier { get; set; }
}
