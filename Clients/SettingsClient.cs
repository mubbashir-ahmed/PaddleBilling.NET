using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ISettingsClient"/>
public sealed class SettingsClient : ApiClientBase, ISettingsClient
{
    /// <summary>Initializes a new instance of the <see cref="SettingsClient"/> class.</summary>
    public SettingsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<BalanceCurrency>> GetBalanceCurrencyAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetBalanceCurrency;
        return GetAsync<BalanceCurrency>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<BalanceCurrency>> UpdateBalanceCurrencyAsync(BalanceCurrencyUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateBalanceCurrency;
        return PatchAsync<BalanceCurrency>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutFeatures>> GetCheckoutFeaturesAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetCheckoutFeatures;
        return GetAsync<CheckoutFeatures>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutFeatures>> UpdateCheckoutFeaturesAsync(CheckoutFeaturesUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateCheckoutFeatures;
        return PatchAsync<CheckoutFeatures>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutPaymentMethodSettings>> GetCheckoutPaymentMethodSettingsAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetCheckoutPaymentMethodSettings;
        return GetAsync<CheckoutPaymentMethodSettings>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutPaymentMethodSettings>> UpdateCheckoutPaymentMethodSettingsAsync(CheckoutPaymentMethodSettingsUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateCheckoutPaymentMethodSettings;
        return PatchAsync<CheckoutPaymentMethodSettings>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutRecovery>> GetCheckoutRecoveryAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetCheckoutRecovery;
        return GetAsync<CheckoutRecovery>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutRecovery>> UpdateCheckoutRecoveryAsync(CheckoutRecoveryUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateCheckoutRecovery;
        return PatchAsync<CheckoutRecovery>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutStylesOverlay>> GetCheckoutStylesOverlayAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetCheckoutStylesOverlay;
        return GetAsync<CheckoutStylesOverlay>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutStylesOverlay>> UpdateCheckoutStylesOverlayAsync(CheckoutStylesOverlayUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateCheckoutStylesOverlay;
        return PatchAsync<CheckoutStylesOverlay>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutUrl>> GetCheckoutUrlAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetCheckoutUrl;
        return GetAsync<CheckoutUrl>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutUrl>> UpdateCheckoutUrlAsync(CheckoutUrlUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateCheckoutUrl;
        return PatchAsync<CheckoutUrl>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<IReadOnlyDictionary<string, CurrencyConversion>>> GetCurrencyConversionsAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetCurrencyConversions;
        return GetAsync<IReadOnlyDictionary<string, CurrencyConversion>>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<IReadOnlyDictionary<string, CurrencyConversion>>> UpdateCurrencyConversionsAsync(IReadOnlyDictionary<string, CurrencyConversionUpdate> body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateCurrencyConversions;
        return PatchAsync<IReadOnlyDictionary<string, CurrencyConversion>>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<StatementDescriptorSettings>> GetStatementDescriptorSettingsAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetStatementDescriptorSettings;
        return GetAsync<StatementDescriptorSettings>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<StatementDescriptorSettings>> UpdateStatementDescriptorSettingsAsync(StatementDescriptorSettingsUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateStatementDescriptorSettings;
        return PatchAsync<StatementDescriptorSettings>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<TaxSettings>> GetTaxSettingsAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetTaxSettings;
        return GetAsync<TaxSettings>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<TaxSettings>> UpdateTaxSettingsAsync(TaxSettingsUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateTaxSettings;
        return PatchAsync<TaxSettings>(path, body, null, cancellationToken);
    }
}
