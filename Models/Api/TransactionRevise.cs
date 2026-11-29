namespace PaddleBilling.NET.Models;

/// <summary>Represents a customer information revision for a transaction.</summary>
public sealed class TransactionRevise
{
    /// <summary>Revised customer information for this transaction.</summary>
    public TransactionReviseCustomer? Customer { get; set; }

    /// <summary>Revised business information for this transaction.</summary>
    public TransactionReviseBusiness? Business { get; set; }

    /// <summary>Revised address information for this transaction.</summary>
    public TransactionReviseAddress? Address { get; set; }
}
