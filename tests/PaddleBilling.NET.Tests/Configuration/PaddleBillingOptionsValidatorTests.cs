using PaddleBilling.NET.Configurations;

namespace PaddleBilling.NET.Tests.Configuration;

public class PaddleBillingOptionsValidatorTests
{
    private readonly PaddleBillingOptionsValidator _validator = new();

    [Fact]
    public void Accepts_a_key_and_default_timeout()
    {
        var result = _validator.Validate(null, new PaddleBillingOptions { ApiKey = "pdl_test" });

        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public void Rejects_a_missing_key()
    {
        var result = _validator.Validate(null, new PaddleBillingOptions());

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain(nameof(PaddleBillingOptions.ApiKey));
    }

    [Fact]
    public void Sandbox_resolves_the_sandbox_host()
    {
        var options = new PaddleBillingOptions
        {
            ApiKey = "pdl_test",
            Environment = PaddleBillingEnvironment.Sandbox,
        };

        options.ResolveBaseAddress().Should().Be(PaddleBillingOptions.SandboxBaseAddress);
    }

    [Fact]
    public void Base_address_overrides_the_environment()
    {
        var options = new PaddleBillingOptions
        {
            ApiKey = "pdl_test",
            Environment = PaddleBillingEnvironment.Sandbox,
            BaseAddress = new Uri("https://example.test/paddle"),
        };

        options.ResolveBaseAddress().Should().Be(new Uri("https://example.test/paddle/"));
    }

    [Theory]
    [InlineData("http://api.paddle.com/", false)]
    [InlineData("http://proxy.internal/paddle/", false)]
    [InlineData("https://proxy.internal/paddle/", true)]
    [InlineData("http://localhost:5000/", true)]
    [InlineData("http://127.0.0.1:5000/", true)]
    public void Base_address_must_be_https_unless_loopback(string address, bool valid)
    {
        var result = _validator.Validate(null, new PaddleBillingOptions
        {
            ApiKey = "pdl_test",
            BaseAddress = new Uri(address),
        });

        result.Succeeded.Should().Be(valid);
    }

    [Fact]
    public void Shared_json_options_cannot_be_changed()
    {
        var act = () => PaddleBilling.NET.Serialization.PaddleBillingJsonOptions.Default.WriteIndented = true;

        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData("pdl_sdbx_apikey_test", PaddleBillingEnvironment.Live, false)]
    [InlineData("pdl_live_apikey_test", PaddleBillingEnvironment.Sandbox, false)]
    [InlineData("pdl_sdbx_apikey_test", PaddleBillingEnvironment.Sandbox, true)]
    [InlineData("pdl_live_apikey_test", PaddleBillingEnvironment.Live, true)]
    [InlineData("da3f01dbed7a549cf0d8eb454bf5fded90d021f9975eba5cae", PaddleBillingEnvironment.Live, true)]
    [InlineData("da3f01dbed7a549cf0d8eb454bf5fded90d021f9975eba5cae", PaddleBillingEnvironment.Sandbox, true)]
    public void A_key_must_match_the_environment(string apiKey, PaddleBillingEnvironment environment, bool valid)
    {
        var result = _validator.Validate(null, new PaddleBillingOptions { ApiKey = apiKey, Environment = environment });

        result.Succeeded.Should().Be(valid);
        if (!valid)
        {
            result.FailureMessage.Should().Contain(nameof(PaddleBillingOptions.Environment));
        }
    }

    [Fact]
    public void A_base_address_skips_the_environment_check()
    {
        var result = _validator.Validate(null, new PaddleBillingOptions
        {
            ApiKey = "pdl_sdbx_apikey_test",
            BaseAddress = new Uri("https://proxy.internal/paddle/"),
        });

        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public void Accepts_an_infinite_timeout()
    {
        var result = _validator.Validate(null, new PaddleBillingOptions { ApiKey = "pdl_test", Timeout = Timeout.InfiniteTimeSpan });

        result.Succeeded.Should().BeTrue();
    }

    [Fact]
    public void Rejects_any_other_negative_timeout()
    {
        var result = _validator.Validate(null, new PaddleBillingOptions { ApiKey = "pdl_test", Timeout = TimeSpan.FromSeconds(-5) });

        result.FailureMessage.Should().Contain(nameof(PaddleBillingOptions.Timeout));
    }

    [Fact]
    public void Webhooks_only_needs_the_secret_and_not_the_key()
    {
        var validator = new PaddleBillingOptionsValidator(api: false, webhooks: true);

        validator.Validate(null, new PaddleBillingOptions { WebhookSecret = "pdl_ntfset_1" }).Succeeded.Should().BeTrue();
        validator.Validate(null, new PaddleBillingOptions()).FailureMessage.Should().Contain(nameof(PaddleBillingOptions.WebhookSecret))
            .And.NotContain(nameof(PaddleBillingOptions.ApiKey));
    }

    [Fact]
    public void Webhooks_only_accepts_a_secrets_list_instead_of_one_secret()
    {
        var validator = new PaddleBillingOptionsValidator(api: false, webhooks: true);

        validator.Validate(null, new PaddleBillingOptions { WebhookSecrets = ["pdl_ntfset_1", "pdl_ntfset_2"] }).Succeeded.Should().BeTrue();
    }

    [Fact]
    public void Rejects_a_blank_entry_in_webhook_secrets()
    {
        var validator = new PaddleBillingOptionsValidator(api: false, webhooks: true);

        var result = validator.Validate(null, new PaddleBillingOptions { WebhookSecret = "pdl_ntfset_1", WebhookSecrets = ["pdl_ntfset_2", " "] });

        result.FailureMessage.Should().Contain(nameof(PaddleBillingOptions.WebhookSecrets));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(500)]
    [InlineData(-1000)]
    public void Rejects_a_webhook_tolerance_under_one_second(int milliseconds)
    {
        var result = _validator.Validate(null, new PaddleBillingOptions
        {
            ApiKey = "pdl_test",
            WebhookTolerance = TimeSpan.FromMilliseconds(milliseconds),
        });

        result.FailureMessage.Should().Contain(nameof(PaddleBillingOptions.WebhookTolerance));
    }
}
