using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing adjustments endpoints. Each method names the operation and path it sends.</summary>
public interface IAdjustmentsClient : IApiClient
{
    /// <summary>List adjustments. <c>GET /adjustments</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Adjustment>> ListAsync(ListAdjustmentsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create an adjustment. <c>POST /adjustments</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Adjustment>> CreateAsync(AdjustmentCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a PDF credit note for an adjustment. <c>GET /adjustments/{adjustment_id}/credit-note</c>.</summary>
    /// <param name="adjustmentId">Paddle ID of the adjustment entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="adjustmentId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="adjustmentId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<DownloadUrl>> GetCreditNoteAsync(string adjustmentId, GetAdjustmentCreditNoteQuery? query = null, CancellationToken cancellationToken = default);
}
