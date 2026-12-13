using System.Diagnostics;
using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Diagnostics;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Diagnostics;

public sealed class PaddleBillingTelemetryTests : IDisposable
{
    private const string NotFoundBody = """{"error":{"type":"request_error","code":"entity_not_found","detail":"Not found."},"meta":{"request_id":"req_err"}}""";

    // Activities are global, so each test only looks at the ones under its own parent.
    private readonly ActivitySource _testSource = new("PaddleBilling.NET.Tests." + Guid.NewGuid());
    private readonly List<Activity> _stopped = new();
    private readonly ActivityListener _listener;

    public PaddleBillingTelemetryTests()
    {
        _listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == PaddleBillingTelemetry.SourceName || source == _testSource,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activity =>
            {
                lock (_stopped)
                {
                    _stopped.Add(activity);
                }
            },
        };
        ActivitySource.AddActivityListener(_listener);
    }

    public void Dispose()
    {
        _listener.Dispose();
        _testSource.Dispose();
    }

    [Theory]
    [InlineData("customers", "customers")]
    [InlineData("customers/ctm_01h/addresses/add_02", "customers/{id}/addresses/{id}")]
    [InlineData("subscriptions/sub_1/charge/preview", "subscriptions/{id}/charge/preview")]
    [InlineData("pricing-preview", "pricing-preview")]
    [InlineData("transactions/txn%2F1?include=customer", "transactions/{id}")]
    [InlineData("/event-types/", "event-types")]
    public void Route_replaces_ids_with_a_placeholder(string requestUri, string expected)
    {
        PaddleBillingTelemetry.Route(requestUri).Should().Be(expected);
    }

    [Fact]
    public async Task A_successful_call_records_the_route_and_request_id()
    {
        var handler = new StubHttpMessageHandler().Enqueue(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"data":{"id":"ctm_1"},"meta":{"request_id":"req_meta"}}"""),
            };
            response.Headers.Add("Request-Id", "req_header");
            return response;
        });

        var activity = await Single(() => new CustomersClient(Http(handler)).GetAsync("ctm_1"));

        activity.DisplayName.Should().Be("Paddle GET customers/{id}");
        activity.Kind.Should().Be(ActivityKind.Client);
        activity.Status.Should().Be(ActivityStatusCode.Unset);
        activity.GetTagItem("url.template").Should().Be("customers/{id}");
        activity.GetTagItem("http.request.method").Should().Be("GET");
        activity.GetTagItem("http.response.status_code").Should().Be(200);
        activity.GetTagItem("paddle.request_id").Should().Be("req_header");
    }

    [Fact]
    public async Task A_paddle_error_records_the_error_code_and_request_id()
    {
        var handler = new StubHttpMessageHandler().Enqueue(HttpStatusCode.NotFound, NotFoundBody);

        var activity = await Single(() => new CustomersClient(Http(handler)).GetAsync("ctm_1"));

        activity.Status.Should().Be(ActivityStatusCode.Error);
        activity.GetTagItem("paddle.error_code").Should().Be("entity_not_found");
        activity.GetTagItem("paddle.request_id").Should().Be("req_err");
        activity.GetTagItem("http.response.status_code").Should().Be(404);
        activity.GetTagItem("error.type").Should().Be(typeof(PaddleBillingNotFoundException).FullName);
    }

    [Fact]
    public async Task A_transport_failure_records_the_sdk_exception_type()
    {
        var handler = new StubHttpMessageHandler().Enqueue(_ => throw new HttpRequestException("refused"));

        var activity = await Single(() => new NotificationSettingsClient(Http(handler)).DeleteAsync("ntfset_1"));

        activity.DisplayName.Should().Be("Paddle DELETE notification-settings/{id}");
        activity.Status.Should().Be(ActivityStatusCode.Error);
        activity.GetTagItem("error.type").Should().Be(typeof(PaddleBillingTransportException).FullName);
    }

    [Fact]
    public async Task The_activity_is_a_child_of_the_callers_activity()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":[],"meta":{"request_id":"r","pagination":{"per_page":1,"has_more":false}}}""");

        var activity = await Single(() => new CustomersClient(Http(handler)).ListAsync());

        activity.Parent!.Source.Should().BeSameAs(_testSource);
        activity.DisplayName.Should().Be("Paddle GET customers");
    }

    private async Task<Activity> Single(Func<Task> call)
    {
        using var parent = _testSource.StartActivity("test")!;
        try
        {
            await call();
        }
        catch (PaddleBillingException)
        {
            // The failure itself is covered elsewhere; these tests look at what was recorded.
        }

        lock (_stopped)
        {
            return _stopped.Should().ContainSingle(activity => activity.ParentId == parent.Id).Subject;
        }
    }

    private static HttpClient Http(HttpMessageHandler handler) => new(handler) { BaseAddress = new Uri("https://api.paddle.test/") };
}
