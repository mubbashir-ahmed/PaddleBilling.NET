using System.Reflection;
using System.Text.Json;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Models.Webhooks.Events;
using PaddleBilling.NET.Serialization;
using PaddleBilling.NET.Services;
using PaddleBilling.NET.Tests.Fixtures;

namespace PaddleBilling.NET.Tests.Services;

/// <summary>Parses every webhook example in Paddle's spec into its typed event.</summary>
public class WebhookExampleTests
{
    public static IEnumerable<object[]> EventTypes => SpecFixtures.Webhooks.Keys.OrderBy(k => k, StringComparer.Ordinal).Select(k => new object[] { k });

    [Theory]
    [MemberData(nameof(EventTypes))]
    public void Spec_example_parses_into_a_typed_event(string eventType)
    {
        var parser = new WebhookEventParser(Substitute.For<IWebhookVerifier>());

        var parsed = parser.Parse(SpecFixtures.Webhooks[eventType]);

        parsed.Should().NotBeOfType<UnknownWebhookEvent>();
        parsed.EventType.Should().Be(eventType);
        var data = parsed.GetType().GetProperty("Data", BindingFlags.Public | BindingFlags.Instance)!.GetValue(parsed);
        data.Should().NotBeNull();
        data.Should().NotBeOfType<JsonElement>("every documented event has a typed entity");
        var roundTrip = () => JsonSerializer.Serialize(data, data!.GetType(), PaddleBillingJsonOptions.Default);
        roundTrip.Should().NotThrow("the example should use only enum values the SDK knows");
    }

    [Fact]
    public void Every_spec_event_has_a_name_constant()
    {
        var names = typeof(WebhookEventNames).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(f => (string)f.GetValue(null)!);

        SpecFixtures.Webhooks.Keys.Should().BeSubsetOf(names);
    }

    public static IEnumerable<object[]> EventNameConstants => typeof(WebhookEventNames)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => new object[] { (string)f.GetValue(null)! });

    /// <summary>
    /// Covers events added by hand before the spec fixtures have them: a constant without a parser arm
    /// would otherwise come back as <see cref="UnknownWebhookEvent"/> without any test failing.
    /// </summary>
    [Theory]
    [MemberData(nameof(EventNameConstants))]
    public void Every_event_name_constant_parses_into_a_typed_event(string eventType)
    {
        var parser = new WebhookEventParser(Substitute.For<IWebhookVerifier>());
        var body = $$"""{"event_id":"evt_1","event_type":"{{eventType}}","occurred_at":"2024-01-01T00:00:00Z","data":null}""";

        var parsed = parser.Parse(body);

        parsed.Should().NotBeOfType<UnknownWebhookEvent>();
        parsed.EventType.Should().Be(eventType);
    }
}
