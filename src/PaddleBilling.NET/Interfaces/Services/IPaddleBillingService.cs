using PaddleBilling.NET.Interfaces.Clients;

namespace PaddleBilling.NET.Interfaces.Services;

/// <summary>
/// Optional façade that exposes the root API client and webhook helpers together.
/// </summary>
public interface IPaddleBillingService
{
    /// <summary>The root client. Resource calls hang off it, for example <c>Client.Subscriptions</c>.</summary>
    IPaddleBillingClient Client { get; }

    /// <summary>Verifies <c>Paddle-Signature</c> without parsing the event.</summary>
    IWebhookVerifier WebhookVerifier { get; }

    /// <summary>Verifies and parses notifications into typed events.</summary>
    IWebhookEventParser WebhookEvents { get; }
}
