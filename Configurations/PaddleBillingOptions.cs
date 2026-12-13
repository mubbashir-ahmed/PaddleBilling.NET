namespace PaddleBilling.NET.Configurations;

/// <summary>
/// Configuration options for the Paddle Billing SDK.
/// </summary>
public sealed class PaddleBillingOptions
{
    /// <summary>
    /// Configuration section name used when binding from <c>IConfiguration</c>.
    /// </summary>
    public const string SectionName = "PaddleBilling";

    /// <summary>Live Paddle Billing API.</summary>
    public static readonly Uri LiveBaseAddress = new("https://api.paddle.com/");

    /// <summary>Sandbox Paddle Billing API.</summary>
    public static readonly Uri SandboxBaseAddress = new("https://sandbox-api.paddle.com/");

    /// <summary>
    /// API key sent as a bearer token. Required.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Live or sandbox. Ignored when <see cref="BaseAddress"/> is set.
    /// </summary>
    public PaddleBillingEnvironment Environment { get; set; } = PaddleBillingEnvironment.Live;

    /// <summary>
    /// Optional absolute base address. When set, overrides <see cref="Environment"/>.
    /// Use this for tests or a proxy. Must use <c>https</c> unless it points at a loopback address.
    /// </summary>
    public Uri? BaseAddress { get; set; }

    /// <summary>
    /// Value of the <c>Paddle-Version</c> header. Defaults to <c>1</c>.
    /// </summary>
    public string ApiVersion { get; set; } = "1";

    /// <summary>
    /// Per-request timeout applied to every <c>HttpClient</c>. Defaults to 100 seconds.
    /// <see cref="System.Threading.Timeout.InfiniteTimeSpan"/> turns it off.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);

    /// <summary>
    /// Notification destination secret used to verify <c>Paddle-Signature</c>.
    /// Required only when verifying webhooks, unless <see cref="WebhookSecrets"/> is set.
    /// <c>AddPaddleBillingWebhooks</c> checks that one of them is set at startup.
    /// </summary>
    public string? WebhookSecret { get; set; }

    /// <summary>
    /// More destination secrets, for several notification destinations that post to the same endpoint.
    /// A signature matching any of these or <see cref="WebhookSecret"/> is accepted.
    /// </summary>
    public IList<string> WebhookSecrets { get; set; } = new List<string>();

    /// <summary>
    /// Maximum age of a webhook timestamp before it is rejected. Defaults to 5 seconds,
    /// matching Paddle's official SDKs. Must be at least 1 second; a fraction of a second is rounded up.
    /// </summary>
    public TimeSpan WebhookTolerance { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Optional override for the outbound <c>User-Agent</c>.
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Resolves the base address from <see cref="BaseAddress"/> or <see cref="Environment"/>.
    /// </summary>
    public Uri ResolveBaseAddress()
    {
        var address = BaseAddress ?? (Environment == PaddleBillingEnvironment.Sandbox
            ? SandboxBaseAddress
            : LiveBaseAddress);

        var text = address.AbsoluteUri;
        if (text.Length == 0 || text[text.Length - 1] != '/')
        {
            text += "/";
        }

        return new Uri(text, UriKind.Absolute);
    }

    /// <summary><see cref="WebhookSecret"/> followed by <see cref="WebhookSecrets"/>, without blank entries.</summary>
    internal List<string> GetWebhookSecrets()
    {
        var secrets = new List<string>();
        if (!string.IsNullOrWhiteSpace(WebhookSecret))
        {
            secrets.Add(WebhookSecret!);
        }

        if (WebhookSecrets is not null)
        {
            secrets.AddRange(WebhookSecrets.Where(secret => !string.IsNullOrWhiteSpace(secret)));
        }

        return secrets;
    }
}
