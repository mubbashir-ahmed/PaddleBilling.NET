using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IPricingPreviewClient"/>
public sealed class PricingPreviewClient : ApiClientBase, IPricingPreviewClient
{
    /// <summary>Initializes a new instance of the <see cref="PricingPreviewClient"/> class.</summary>
    public PricingPreviewClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<TransactionPricingPreviewResponse>> PreviewPricesAsync(TransactionPricingPreviewRequest body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.PreviewPrices;
        return PostAsync<TransactionPricingPreviewResponse>(path, body, null, cancellationToken);
    }
}
