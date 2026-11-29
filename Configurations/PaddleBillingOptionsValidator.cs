using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Configurations;

/// <summary>
/// Validates <see cref="PaddleBillingOptions"/> at startup.
/// </summary>
internal sealed class PaddleBillingOptionsValidator : IValidateOptions<PaddleBillingOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, PaddleBillingOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("Options are required.");
        }

        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            failures.Add($"{nameof(PaddleBillingOptions.ApiKey)} is required.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiVersion))
        {
            failures.Add($"{nameof(PaddleBillingOptions.ApiVersion)} is required.");
        }

        if (options.BaseAddress is not null && !options.BaseAddress.IsAbsoluteUri)
        {
            failures.Add($"{nameof(PaddleBillingOptions.BaseAddress)} must be an absolute URI.");
        }

        if (options.Timeout <= TimeSpan.Zero)
        {
            failures.Add($"{nameof(PaddleBillingOptions.Timeout)} must be greater than zero.");
        }

        if (options.WebhookTolerance < TimeSpan.Zero)
        {
            failures.Add($"{nameof(PaddleBillingOptions.WebhookTolerance)} cannot be negative.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
