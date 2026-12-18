using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Interfaces.Services;

namespace PaddleBilling.NET.Services;

/// <inheritdoc cref="IPaddleBillingService"/>
public sealed class PaddleBillingService : IPaddleBillingService
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingService"/> class.</summary>
    public PaddleBillingService(
        IPaddleBillingClient client,
        IWebhookVerifier webhookVerifier,
        IWebhookEventParser webhookEvents)
    {
        Client = client ?? throw new ArgumentNullException(nameof(client));
        WebhookVerifier = webhookVerifier ?? throw new ArgumentNullException(nameof(webhookVerifier));
        WebhookEvents = webhookEvents ?? throw new ArgumentNullException(nameof(webhookEvents));
    }

    /// <inheritdoc />
    public IPaddleBillingClient Client { get; }

    /// <inheritdoc />
    public IWebhookVerifier WebhookVerifier { get; }

    /// <inheritdoc />
    public IWebhookEventParser WebhookEvents { get; }
}
