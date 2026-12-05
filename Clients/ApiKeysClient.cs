using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IApiKeysClient"/>
public sealed class ApiKeysClient : ApiClientBase, IApiKeysClient
{
    /// <summary>Initializes a new instance of the <see cref="ApiKeysClient"/> class.</summary>
    public ApiKeysClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<ApiKey>> ListAsync(ListApiKeysQuery? query = null, CancellationToken cancellationToken = default)
        => GetListAsync<ApiKey>(ApiEndpoints.ListApiKeys, query, cancellationToken);

    /// <inheritdoc />
    public Task<PaddleBillingResponse<ApiKey>> GetAsync(string apiKeyId, CancellationToken cancellationToken = default)
    {
        if (apiKeyId is null) throw new ArgumentNullException(nameof(apiKeyId));

        var path = ApiEndpoints.GetApiKey.Replace("{api_key_id}", Uri.EscapeDataString(apiKeyId));
        return GetAsync<ApiKey>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<ApiKeyRotation>> CreateRotationAsync(string apiKeyId, ApiKeyRotationCreate body, CancellationToken cancellationToken = default)
    {
        if (apiKeyId is null) throw new ArgumentNullException(nameof(apiKeyId));
        if (body is null) throw new ArgumentNullException(nameof(body));
        if (body.GracePeriodSeconds is null)
        {
            throw new ArgumentException(
                $"{nameof(ApiKeyRotationCreate.GracePeriodSeconds)} is required. Set 0 to stop the old secret working as soon as the new one is used.",
                nameof(body));
        }

        var path = ApiEndpoints.CreateApiKeyRotation.Replace("{api_key_id}", Uri.EscapeDataString(apiKeyId));
        return PostAsync<ApiKeyRotation>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<ApiKeyRotation>> ListRotationsAsync(string apiKeyId, ListApiKeyRotationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (apiKeyId is null) throw new ArgumentNullException(nameof(apiKeyId));

        var path = ApiEndpoints.ListApiKeyRotations.Replace("{api_key_id}", Uri.EscapeDataString(apiKeyId));
        return GetListAsync<ApiKeyRotation>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<ApiKeyRotation>> GetRotationAsync(string apiKeyId, string rotationId, CancellationToken cancellationToken = default)
    {
        if (apiKeyId is null) throw new ArgumentNullException(nameof(apiKeyId));
        if (rotationId is null) throw new ArgumentNullException(nameof(rotationId));

        var path = ApiEndpoints.GetApiKeyRotation
            .Replace("{api_key_id}", Uri.EscapeDataString(apiKeyId))
            .Replace("{rotation_id}", Uri.EscapeDataString(rotationId));
        return GetAsync<ApiKeyRotation>(path, null, cancellationToken);
    }
}
