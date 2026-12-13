namespace PaddleBilling.NET.Models;

/// <summary>Details for invoicing. Required if collection_mode is manual.</summary>
public sealed class BillingDetailsCreate
{
    /// <summary>Whether the related transaction may be paid using Paddle Checkout. If omitted when creating a transaction, defaults to false.</summary>
    public bool? EnableCheckout { get; set; }

    /// <summary>Customer purchase order number. Appears on invoice documents.</summary>
    public string? PurchaseOrderNumber { get; set; }

    /// <summary>Notes or other information to include on this invoice. Appears on invoice documents.</summary>
    public string? AdditionalInformation { get; set; }

    /// <summary>How long a customer has to pay this invoice once issued. The invoice is due at the end of its payment terms, and is marked as past_due 24 hours after its due date if unpaid.</summary>
    public required Duration PaymentTerms { get; set; }
}
