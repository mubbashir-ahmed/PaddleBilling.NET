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
}
