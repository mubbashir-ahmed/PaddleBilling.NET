using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ICustomerPortalsClient"/>
public sealed class CustomerPortalsClient : ApiClientBase, ICustomerPortalsClient
{
    /// <summary>Initializes a new instance of the <see cref="CustomerPortalsClient"/> class.</summary>
    public CustomerPortalsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CustomerPortalSession>> CreateSessionAsync(string customerId, CustomerPortalSessionCreate body, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateCustomerPortalSession;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));

        return PostAsync<CustomerPortalSession>(path, body, null, cancellationToken);
    }
}
