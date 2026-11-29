using System.Text.Json;
using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns the balance currency settings for your account. Includes the currency that your Paddle balance is held in and paid out from (primary), the currency that you'd like it to be held in instead (preferred), and the currencies enabled for your account (enabled).</summary>
public interface ISettingsClient : IApiClient
{
    /// <summary>Get balance currency settings. <c>GET /settings/balance-currency</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<BalanceCurrency>> GetBalanceCurrencyAsync(CancellationToken cancellationToken = default);

    /// <summary>Update balance currency settings. <c>PATCH /settings/balance-currency</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<BalanceCurrency>> UpdateBalanceCurrencyAsync(BalanceCurrencyUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Get checkout feature settings. <c>GET /settings/checkout-features</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutFeatures>> GetCheckoutFeaturesAsync(CancellationToken cancellationToken = default);

    /// <summary>Update checkout feature settings. <c>PATCH /settings/checkout-features</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutFeatures>> UpdateCheckoutFeaturesAsync(CheckoutFeaturesUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Get checkout payment method settings. <c>GET /settings/checkout-payment-methods</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutPaymentMethodSettings>> GetCheckoutPaymentMethodSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Update checkout payment method settings. <c>PATCH /settings/checkout-payment-methods</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutPaymentMethodSettings>> UpdateCheckoutPaymentMethodSettingsAsync(CheckoutPaymentMethodSettingsUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Get checkout recovery settings. <c>GET /settings/checkout-recovery</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutRecovery>> GetCheckoutRecoveryAsync(CancellationToken cancellationToken = default);

    /// <summary>Update checkout recovery settings. <c>PATCH /settings/checkout-recovery</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutRecovery>> UpdateCheckoutRecoveryAsync(CheckoutRecoveryUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Get overlay checkout style settings. <c>GET /settings/checkout-styles-overlay</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutStylesOverlay>> GetCheckoutStylesOverlayAsync(CancellationToken cancellationToken = default);

    /// <summary>Update overlay checkout style settings. <c>PATCH /settings/checkout-styles-overlay</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutStylesOverlay>> UpdateCheckoutStylesOverlayAsync(CheckoutStylesOverlayUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Get checkout URL settings. <c>GET /settings/checkout-url</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutUrl>> GetCheckoutUrlAsync(CancellationToken cancellationToken = default);

    /// <summary>Update checkout URL settings. <c>PATCH /settings/checkout-url</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutUrl>> UpdateCheckoutUrlAsync(CheckoutUrlUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Get currency conversion settings. <c>GET /settings/currency-conversions</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> GetCurrencyConversionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Update currency conversion settings. <c>PATCH /settings/currency-conversions</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> UpdateCurrencyConversionsAsync(JsonElement body, CancellationToken cancellationToken = default);

    /// <summary>Get statement descriptor settings. <c>GET /settings/statement-descriptor</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<StatementDescriptorSettings>> GetStatementDescriptorSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Update statement descriptor settings. <c>PATCH /settings/statement-descriptor</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<StatementDescriptorSettings>> UpdateStatementDescriptorSettingsAsync(StatementDescriptorSettingsUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Get tax settings. <c>GET /settings/tax</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<TaxSettings>> GetTaxSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Update tax settings. <c>PATCH /settings/tax</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<TaxSettings>> UpdateTaxSettingsAsync(TaxSettingsUpdate body, CancellationToken cancellationToken = default);
}
