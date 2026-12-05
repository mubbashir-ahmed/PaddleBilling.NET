using System.Net;
using System.Text.Json;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Serialization;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class ApiKeysAndCheckoutStylesTests
{
    private const string RotationEnvelope = """{"data":{"id":"apkrot_1","api_key_id":"apikey_1","new_key":"pdl_live_apikey_1_secret","grace_period_seconds":3600,"status":"pending"},"meta":{"request_id":"req_1"}}""";

    [Fact]
    public async Task CreateRotationAsync_sends_the_grace_period_and_reads_the_new_key()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.Created, RotationEnvelope);
        var client = new ApiKeysClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        var result = await client.CreateRotationAsync("apikey_1", new ApiKeyRotationCreate
        {
            GracePeriodSeconds = 3600,
            NewKeyExpiresAt = new DateTimeOffset(2026, 11, 2, 0, 0, 0, TimeSpan.Zero),
        });

        var request = handler.Requests.Single();
        request.Method.Should().Be(HttpMethod.Post);
        request.RequestUri!.AbsolutePath.Should().Be("/api-keys/apikey_1/rotations");
        handler.RequestBodies.Single().Should().Be("""{"grace_period_seconds":3600,"new_key_expires_at":"2026-11-02T00:00:00+00:00"}""");
        result.Data!.NewKey.Should().Be("pdl_live_apikey_1_secret");
        result.Data.Status.Should().Be(ApiKeyRotationStatus.Pending);
    }

    [Fact]
    public async Task CreateRotationAsync_requires_a_grace_period()
    {
        var handler = new StubHttpMessageHandler();
        var client = new ApiKeysClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        var act = () => client.CreateRotationAsync("apikey_1", new ApiKeyRotationCreate());

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*GracePeriodSeconds*");
        handler.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task ListAllRotationsAsync_pages_through_a_keys_rotations()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(
            HttpStatusCode.OK,
            """{"data":[{"id":"apkrot_1"}],"meta":{"pagination":{"has_more":false}}}""");
        IApiKeysClient client = new ApiKeysClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        var rotations = new List<ApiKeyRotation>();
        await foreach (var rotation in client.ListAllAsync("apikey_1"))
        {
            rotations.Add(rotation);
        }

        rotations.Should().ContainSingle().Which.Id.Should().Be("apkrot_1");
        handler.Requests.Single().RequestUri!.AbsolutePath.Should().Be("/api-keys/apikey_1/rotations");
    }

    [Fact]
    public async Task Checkout_style_update_sends_only_the_fields_you_set()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":{},"meta":{"request_id":"req_1"}}""");
        var client = new CheckoutStylesClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        await client.UpdateAsync(new CheckoutStyle
        {
            Shared = new CheckoutStyleShared { Labels = new CheckoutStyleSharedLabels { Position = CheckoutStyleLabelPosition.TopLeft } },
            Modes = new CheckoutStyleModes
            {
                Dark = new CheckoutStyleMode
                {
                    Buttons = new CheckoutStyleModeButtons { Primary = new CheckoutStyleModeButton { BackgroundColor = "#06C668" } },
                },
            },
        });

        var request = handler.Requests.Single();
        request.Method.Method.Should().Be("PATCH");
        request.RequestUri!.AbsolutePath.Should().Be("/checkout-styles");
        handler.RequestBodies.Single().Should().Be(
            """{"shared":{"labels":{"position":"top-left"}},"modes":{"dark":{"buttons":{"primary":{"background_color":"#06C668"}}}}}""");
    }

    [Fact]
    public void Checkout_style_reads_both_modes_with_one_shape()
    {
        var style = JsonSerializer.Deserialize<CheckoutStyle>(
            """{"shared":{"labels":{"font_weight":"bold","position":"left"}},"modes":{"light":{"labels":{"color":"#2B2A35"}},"dark":{"labels":{"color":"#FFFFFF"}}}}""",
            PaddleBillingJsonOptions.Default)!;

        style.Shared!.Labels!.FontWeight.Should().Be(CheckoutStyleLabelFontWeight.Bold);
        style.Shared.Labels.Position.Should().Be(CheckoutStyleLabelPosition.Left);
        style.Modes!.Light!.Labels!.Color.Should().Be("#2B2A35");
        style.Modes.Dark!.Labels!.Color.Should().Be("#FFFFFF");
    }
}
