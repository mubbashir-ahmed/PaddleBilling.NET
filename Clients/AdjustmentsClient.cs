using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IAdjustmentsClient"/>
public sealed class AdjustmentsClient : ApiClientBase, IAdjustmentsClient
{
    /// <summary>Initializes a new instance of the <see cref="AdjustmentsClient"/> class.</summary>
    public AdjustmentsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<Adjustment>> ListAsync(ListAdjustmentsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListAdjustments;
        return GetListAsync<Adjustment>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Adjustment>> CreateAsync(AdjustmentCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateAdjustment;
        return PostAsync<Adjustment>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<AdjustmentCreditNotePdf>> GetCreditNoteAsync(string adjustmentId, GetAdjustmentCreditNoteQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (adjustmentId is null) throw new ArgumentNullException(nameof(adjustmentId));

        var path = ApiEndpoints.GetAdjustmentCreditNote;
        path = path.Replace("{adjustment_id}", Uri.EscapeDataString(adjustmentId));

        return GetAsync<AdjustmentCreditNotePdf>(path, query, cancellationToken);
    }
}
