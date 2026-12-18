using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing API keys endpoints. Each method names the operation and path it sends.</summary>
public interface IApiKeysClient
{
    /// <summary>List API keys. <c>GET /api-keys</c>. Keys are returned obfuscated.</summary>
    /// <param name="query">Optional query parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<ApiKey>> ListAsync(ListApiKeysQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get an API key. <c>GET /api-keys/{api_key_id}</c>. An API key can always get itself, even without the <c>api_key.read</c> permission.</summary>
    /// <param name="apiKeyId">Paddle ID of the API key, prefixed with <c>apikey_</c>.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="apiKeyId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="apiKeyId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<ApiKey>> GetAsync(string apiKeyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create an API key rotation. <c>POST /api-keys/{api_key_id}/rotations</c>. Paddle issues a new secret in
    /// <see cref="ApiKeyRotation.NewKey"/>, returned only in this response. A key can only rotate itself, so authenticate
    /// with the rotatable key you are rotating.
    /// </summary>
    /// <param name="apiKeyId">Paddle ID of the API key, prefixed with <c>apikey_</c>.</param>
    /// <param name="body">The rotation.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="apiKeyId"/> or <paramref name="body"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="apiKeyId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="ApiKeyRotationCreate.GracePeriodSeconds"/> is outside 0 to 86400.</exception>
    Task<PaddleBillingResponse<ApiKeyRotation>> CreateRotationAsync(string apiKeyId, ApiKeyRotationCreate body, CancellationToken cancellationToken = default);

    /// <summary>List rotations for an API key. <c>GET /api-keys/{api_key_id}/rotations</c>. A key can only list its own rotations.</summary>
    /// <param name="apiKeyId">Paddle ID of the API key, prefixed with <c>apikey_</c>.</param>
    /// <param name="query">Optional query parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="apiKeyId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="apiKeyId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingListResponse<ApiKeyRotation>> ListRotationsAsync(string apiKeyId, ListApiKeyRotationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a rotation for an API key. <c>GET /api-keys/{api_key_id}/rotations/{rotation_id}</c>. A key can only get its own rotations.</summary>
    /// <param name="apiKeyId">Paddle ID of the API key, prefixed with <c>apikey_</c>.</param>
    /// <param name="rotationId">Paddle ID of the rotation, prefixed with <c>apkrot_</c>.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="apiKeyId"/> or <paramref name="rotationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="apiKeyId"/> or <paramref name="rotationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<ApiKeyRotation>> GetRotationAsync(string apiKeyId, string rotationId, CancellationToken cancellationToken = default);
}
