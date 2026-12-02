using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing pricing preview endpoints. Each method names the operation and path it sends.</summary>
public interface IPricingPreviewClient : IApiClient
{
    /// <summary>Preview prices. <c>POST /pricing-preview</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<TransactionPricingPreviewResponse>> PreviewPricesAsync(TransactionPricingPreviewRequest body, CancellationToken cancellationToken = default);
}
