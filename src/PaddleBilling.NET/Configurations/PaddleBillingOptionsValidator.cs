using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Configurations;

/// <summary>
/// Validates <see cref="PaddleBillingOptions"/> at startup.
/// </summary>
internal sealed class PaddleBillingOptionsValidator : IValidateOptions<PaddleBillingOptions>
{
    private readonly bool _api;
    private readonly bool _webhooks;

    /// <summary>Validates the options the API clients need.</summary>
    public PaddleBillingOptionsValidator()
        : this(api: true, webhooks: false)
    {
    }

    /// <summary>Validates the options each registration needs.</summary>
    /// <param name="api">Check the options the API clients need, such as the API key. Set by <c>AddPaddleBilling</c>.</param>
    /// <param name="webhooks">Require the webhook secret. Set by <c>AddPaddleBillingWebhooks</c>.</param>
    public PaddleBillingOptionsValidator(bool api, bool webhooks)
    {
        _api = api;
        _webhooks = webhooks;
    }

    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, PaddleBillingOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("Options are required.");
        }

        var failures = new List<string>();

        if (_api)
        {
            AddApiFailures(options, failures);
        }

        if (options.WebhookSecrets is not null && options.WebhookSecrets.Any(string.IsNullOrWhiteSpace))
        {
            failures.Add($"{nameof(PaddleBillingOptions.WebhookSecrets)} cannot contain an empty secret.");
        }
        else if (_webhooks && options.GetWebhookSecrets().Count == 0)
        {
            failures.Add(
                $"{nameof(PaddleBillingOptions.WebhookSecret)} or {nameof(PaddleBillingOptions.WebhookSecrets)} is required to verify webhooks.");
        }

        if (options.WebhookTolerance < TimeSpan.FromSeconds(1))
        {
            // Paddle's timestamp has whole seconds, so anything less rejects most genuine webhooks.
            failures.Add($"{nameof(PaddleBillingOptions.WebhookTolerance)} must be at least 1 second.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }

    private static void AddApiFailures(PaddleBillingOptions options, List<string> failures)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            failures.Add($"{nameof(PaddleBillingOptions.ApiKey)} is required.");
        }
        else if (options.BaseAddress is null && KeyEnvironment(options.ApiKey) is { } keyEnvironment && keyEnvironment != options.Environment)
        {
            // Paddle answers a key from the other environment with 403 "Invalid or revoked API key", which looks like a revoked key.
            failures.Add(
                $"{nameof(PaddleBillingOptions.ApiKey)} is a {keyEnvironment} key, but {nameof(PaddleBillingOptions.Environment)} is {options.Environment}. " +
                $"Set {nameof(PaddleBillingOptions.Environment)} to {keyEnvironment}, or use a {options.Environment} key.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiVersion))
        {
            failures.Add($"{nameof(PaddleBillingOptions.ApiVersion)} is required.");
        }

        if (options.BaseAddress is not null)
        {
            if (!options.BaseAddress.IsAbsoluteUri)
            {
                failures.Add($"{nameof(PaddleBillingOptions.BaseAddress)} must be an absolute URI.");
            }
            else if (options.BaseAddress.Scheme != Uri.UriSchemeHttps && !options.BaseAddress.IsLoopback)
            {
                // The API key travels in the Authorization header, so only allow plain HTTP to a local test server.
                failures.Add($"{nameof(PaddleBillingOptions.BaseAddress)} must use https unless it points at a loopback address.");
            }
        }

        if (options.Timeout <= TimeSpan.Zero && options.Timeout != System.Threading.Timeout.InfiniteTimeSpan)
        {
            failures.Add($"{nameof(PaddleBillingOptions.Timeout)} must be greater than zero, or Timeout.InfiniteTimeSpan for no timeout.");
        }
    }

    // Keys created since May 2025 start with pdl_live_ or pdl_sdbx_. Legacy keys have no prefix, so their environment is unknown.
    private static PaddleBillingEnvironment? KeyEnvironment(string apiKey)
        => apiKey.StartsWith("pdl_sdbx_", StringComparison.Ordinal) ? PaddleBillingEnvironment.Sandbox
            : apiKey.StartsWith("pdl_live_", StringComparison.Ordinal) ? PaddleBillingEnvironment.Live
            : null;
}
