using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IApiRootClient"/>
public sealed class ApiRootClient : ApiClientBase, IApiRootClient
{
    /// <summary>Initializes a new instance of the <see cref="ApiRootClient"/> class.</summary>
    public ApiRootClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<RootContext>> GetAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetApiRoot;
        return GetAsync<RootContext>(path, null, cancellationToken);
    }
}
