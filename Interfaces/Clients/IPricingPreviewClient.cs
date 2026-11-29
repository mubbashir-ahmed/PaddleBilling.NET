using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Previews calculations for one or more prices. Typically used for building pricing pages. You can provide location information when previewing prices. You must provide this if you want Paddle to calculate tax or automatically localize prices. You can provide one of: * customer_ip_address: Paddle fetches location using the IP address to calculate totals. * address: Paddle uses the country and ZIP code (where supplied) to calculate totals. * customer_id, address_id, business_id: Paddle uses existi…</summary>
public interface IPricingPreviewClient : IApiClient
{
    /// <summary>Preview prices. <c>POST /pricing-preview</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<TransactionPricingPreviewResponse>> PreviewPricesAsync(TransactionPricingPreviewRequest body, CancellationToken cancellationToken = default);
}
