using System.Text.Json;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Webhooks.Events;
using PaddleBilling.NET.Serialization;
using PaddleBilling.NET.Services;

namespace PaddleBilling.NET.Tests.Serialization;

public class EnumConverterTests
{
    [Fact]
    public void Known_values_round_trip_using_the_wire_name()
    {
        var json = JsonSerializer.Serialize(AdjustmentStatus.PendingApproval, PaddleBillingJsonOptions.Default);

        json.Should().Be("\"pending_approval\"");
        JsonSerializer.Deserialize<AdjustmentStatus>(json, PaddleBillingJsonOptions.Default)
            .Should().Be(AdjustmentStatus.PendingApproval);
    }

    [Fact]
    public void Unknown_values_read_as_Unrecognized_instead_of_throwing()
    {
        var money = JsonSerializer.Deserialize<Money>(
            """{"amount":"1000","currency_code":"XYZ"}""",
            PaddleBillingJsonOptions.Default);

        money!.Amount.Should().Be("1000");
        money.CurrencyCode.Should().Be(CurrencyCode.Unrecognized);
    }

    [Fact]
    public void Unrecognized_cannot_be_sent()
    {
        var act = () => JsonSerializer.Serialize(new Money { CurrencyCode = CurrencyCode.Unrecognized }, PaddleBillingJsonOptions.Default);

        act.Should().Throw<JsonException>().WithMessage("*Unrecognized*");
    }

    [Fact]
    public void Default_enum_value_is_Unrecognized()
    {
        default(CurrencyCode).Should().Be(CurrencyCode.Unrecognized);
    }

    [Fact]
    public void Webhook_with_an_unknown_enum_value_still_parses()
    {
        const string body = """{"event_id":"evt_1","event_type":"price.created","occurred_at":"2024-01-02T03:04:05Z","notification_id":"ntf_1","data":{"id":"pri_1","status":"brand_new_status","unit_price":{"amount":"500","currency_code":"XYZ"}}}""";
        var parser = new WebhookEventParser(Substitute.For<PaddleBilling.NET.Interfaces.Services.IWebhookVerifier>());

        var created = parser.Parse(body).Should().BeOfType<PriceCreatedEvent>().Subject;

        created.Data!.Id.Should().Be("pri_1");
        created.Data.Status.Should().Be(Status.Unrecognized);
        created.Data.UnitPrice!.CurrencyCode.Should().Be(CurrencyCode.Unrecognized);
    }

    [Fact]
    public void Norway_country_code_is_a_real_value()
    {
        var address = JsonSerializer.Deserialize<Address>("""{"id":"add_1","country_code":"NO"}""", PaddleBillingJsonOptions.Default);

        address!.CountryCode.Should().Be(CountryCode.NO);
        JsonSerializer.Serialize(new AddressCreate { CountryCode = CountryCode.NO }, PaddleBillingJsonOptions.Default)
            .Should().Contain("\"country_code\":\"NO\"");
    }

    [Fact]
    public void Country_code_covers_supported_and_unsupported_countries()
    {
        var countries = JsonSerializer.Deserialize<List<CountryCode>>("""["US","GB","AF","NO"]""", PaddleBillingJsonOptions.Default);

        countries.Should().Equal(CountryCode.US, CountryCode.GB, CountryCode.AF, CountryCode.NO);
    }

    [Fact]
    public void Currency_applicable_countries_are_typed()
    {
        var currency = JsonSerializer.Deserialize<CurrencyDefinition>(
            """{"applicable_countries":["NO","SJ","BV"]}""",
            PaddleBillingJsonOptions.Default);

        currency!.ApplicableCountries.Should().Equal(CountryCodeSupported.NO, CountryCodeSupported.SJ, CountryCodeSupported.BV);
    }
}
