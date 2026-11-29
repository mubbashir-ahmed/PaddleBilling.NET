namespace PaddleBilling.NET.Models;

/// <summary>GetInvoicePdfResponse.</summary>
public sealed class GetInvoicePdfResponse
{
    /// <summary>Information about this response.</summary>
    public Meta? Meta { get; set; }

    /// <summary>data</summary>
    public GetInvoicePdf? Data { get; set; }
}
