using System.Net;
using System.Text.Json;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Serialization;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Serialization;

public class UnionModelTests
{
    private const string SubscriptionEnvelope = """{"data":{"id":"sub_1"},"meta":{"request_id":"req_1"}}""";

    [Fact]
    public void Transaction_items_serialize_as_the_assigned_variant()
    {
        var body = new TransactionCreate
        {
            Items = new TransactionItemCreate[]
            {
                new TransactionItemCreateWithPriceId { PriceId = "pri_1", Quantity = 1 },
                new TransactionItemCreateWithPrice
                {
                    Quantity = 2,
                    Price = new TransactionPriceCreateWithProductId
                    {
                        ProductId = "pro_1",
                        Description = "One-off",
                        UnitPrice = new Money { Amount = "500", CurrencyCode = CurrencyCode.USD },
                    },
                },
            },
        };

        var json = JsonSerializer.Serialize(body, PaddleBillingJsonOptions.Default);

        json.Should().Be(
            """{"items":[{"quantity":1,"price_id":"pri_1"},{"quantity":2,"price":{"description":"One-off","unit_price":{"amount":"500","currency_code":"USD"},"product_id":"pro_1"}}]}""");
    }

    [Fact]
    public void Subscription_update_items_serialize_as_the_assigned_variant()
    {
        var body = new SubscriptionUpdate
        {
            Items = new SubscriptionUpdateItem[] { new SubscriptionUpdateItemWithPriceId { PriceId = "pri_1", Quantity = 3 } },
        };

        JsonSerializer.Serialize(body, PaddleBillingJsonOptions.Default)
            .Should().Be("""{"items":[{"price_id":"pri_1","quantity":3}]}""");
    }

    [Fact]
    public void RemoveScheduledChange_sends_null_and_is_omitted_otherwise()
    {
        JsonSerializer.Serialize(new SubscriptionUpdate { RemoveScheduledChange = true }, PaddleBillingJsonOptions.Default)
            .Should().Be("""{"scheduled_change":null}""");
        JsonSerializer.Serialize(new SubscriptionUpdate(), PaddleBillingJsonOptions.Default)
            .Should().Be("{}");
    }

    [Fact]
    public async Task ResumeAsync_without_a_body_sends_no_body()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, SubscriptionEnvelope);
        var client = new SubscriptionsClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        var result = await client.ResumeAsync("sub_1");

        handler.Requests.Single().RequestUri!.AbsolutePath.Should().Be("/subscriptions/sub_1/resume");
        handler.RequestBodies.Single().Should().BeNull("Paddle resumes immediately when no body is sent, as in its Node SDK");
        result.Data!.Id.Should().Be("sub_1");
    }

    [Fact]
    public async Task ResumeAsync_sends_the_assigned_variant()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, SubscriptionEnvelope);
        var client = new SubscriptionsClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        await client.ResumeAsync("sub_1", new SubscriptionResumeOnDate
        {
            EffectiveFrom = new DateTimeOffset(2025, 1, 2, 3, 4, 5, TimeSpan.Zero),
            OnResume = SubscriptionOnResume.ContinueExistingBillingPeriod,
        });

        handler.RequestBodies.Single().Should().Be(
            """{"effective_from":"2025-01-02T03:04:05+00:00","on_resume":"continue_existing_billing_period"}""");
    }

    [Fact]
    public void Report_create_serializes_type_and_filter_values()
    {
        ReportCreate body = new ReportTransactionsCreateModel
        {
            Type = ReportTypeTransactions.Transactions,
            Filters = new[]
            {
                new ReportTransactionsCreateModelFiltersItem { Name = ReportFilterTransactionsItemName.Status, Value = new[] { "completed", "paid" } },
                new ReportTransactionsCreateModelFiltersItem { Name = ReportFilterTransactionsItemName.UpdatedAt, Operator = Operator.Gte, Value = "2025-01-01T00:00:00Z" },
            },
        };

        JsonSerializer.Serialize(body, PaddleBillingJsonOptions.Default).Should().Be(
            """{"type":"transactions","filters":[{"name":"status","value":["completed","paid"]},{"name":"updated_at","operator":"gte","value":"2025-01-01T00:00:00Z"}]}""");
    }

    [Fact]
    public void Report_reads_every_report_type_into_one_model()
    {
        var reports = JsonSerializer.Deserialize<List<Report>>(
            """[{"id":"rep_1","status":"ready","rows":10,"type":"transactions","filters":[{"name":"status","operator":null,"value":["completed"]},{"name":"updated_at","operator":"gte","value":"2025-01-01T00:00:00Z"}]},{"id":"rep_2","status":"pending","type":"balance","filters":[]}]""",
            PaddleBillingJsonOptions.Default)!;

        reports[0].Type.Should().Be(ReportType.Transactions);
        reports[0].Status.Should().Be(ReportStatus.Ready);
        reports[0].Filters![0].Name.Should().Be(ReportFilterName.Status);
        reports[0].Filters![0].Value!.List.Should().Equal("completed");
        reports[0].Filters![1].Operator.Should().Be(Operator.Gte);
        reports[0].Filters![1].Value!.Single.Should().Be("2025-01-01T00:00:00Z");
        reports[1].Type.Should().Be(ReportType.Balance);
    }

    [Fact]
    public void Simulation_reads_single_event_and_scenario_shapes()
    {
        var simulations = JsonSerializer.Deserialize<List<Simulation>>(
            """[{"id":"ntfsim_1","type":"subscription.created","payload":{"id":"sub_1"},"config":null},{"id":"ntfsim_2","type":"subscription_creation","payload":null,"config":{"subscription_creation":{}}}]""",
            PaddleBillingJsonOptions.Default)!;

        simulations[0].Type.Should().Be("subscription.created");
        simulations[0].Payload!.Value.GetProperty("id").GetString().Should().Be("sub_1");
        simulations[0].Config.Should().BeNull();
        simulations[1].Type.Should().Be("subscription_creation");
        simulations[1].Config!.SubscriptionCreation.Should().NotBeNull();
    }

    [Fact]
    public void Simulation_create_serializes_the_assigned_variant()
    {
        SimulationCreate body = new SimulationScenarioEventsCreate
        {
            NotificationSettingId = "ntfset_1",
            Name = "Renewal",
            Type = SimulationScenarioEventsType.SubscriptionRenewal,
            Config = new SimulationConfigSubscriptionRenewalCreate(),
        };

        JsonSerializer.Serialize(body, PaddleBillingJsonOptions.Default).Should().Be(
            """{"notification_setting_id":"ntfset_1","name":"Renewal","type":"subscription_renewal","config":{}}""");
    }

    [Fact]
    public async Task Currency_conversions_read_as_a_dictionary()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(
            HttpStatusCode.OK,
            """{"data":{"EUR":{"enabled":true},"JPY":{"enabled":false}},"meta":{"request_id":"req_1"}}""");
        var client = new SettingsClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        var result = await client.GetCurrencyConversionsAsync();

        result.Data!["EUR"].Enabled.Should().BeTrue();
        result.Data["JPY"].Enabled.Should().BeFalse();
    }

    [Fact]
    public void Product_image_url_is_a_string()
    {
        JsonSerializer.Deserialize<Product>("""{"image_url":"https://example.com/a.png"}""", PaddleBillingJsonOptions.Default)!
            .ImageUrl.Should().Be("https://example.com/a.png");
        JsonSerializer.Serialize(new ProductUpdate { ImageUrl = Optional<string>.Null }, PaddleBillingJsonOptions.Default)
            .Should().Be("""{"image_url":null}""");
    }
}
