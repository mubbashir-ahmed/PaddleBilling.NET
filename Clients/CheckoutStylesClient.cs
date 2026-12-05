using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ICheckoutStylesClient"/>
public sealed class CheckoutStylesClient : ApiClientBase, ICheckoutStylesClient
{
    /// <summary>Initializes a new instance of the <see cref="CheckoutStylesClient"/> class.</summary>
    public CheckoutStylesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutStyle>> GetAsync(CancellationToken cancellationToken = default) 
    {
        return GetAsync<CheckoutStyle>(ApiEndpoints.GetCheckoutStyle, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutStyle>> UpdateAsync(CheckoutStyle body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        return PatchAsync<CheckoutStyle>(ApiEndpoints.UpdateCheckoutStyle, body, null, cancellationToken);
    }
}
