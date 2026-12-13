# PaddleBilling.NET

[![NuGet](https://img.shields.io/nuget/v/PaddleBilling.NET.svg)](https://www.nuget.org/packages/PaddleBilling.NET)
[![NuGet Downloads](https://img.shields.io/nuget/dt/PaddleBilling.NET.svg)](https://www.nuget.org/packages/PaddleBilling.NET)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/mubbashir-ahmed/PaddleBilling.NET/blob/main/LICENSE)
[![Build](https://github.com/mubbashir-ahmed/PaddleBilling.NET/actions/workflows/publish.yml/badge.svg)](https://github.com/mubbashir-ahmed/PaddleBilling.NET/actions/workflows/publish.yml)
[![Target Frameworks](https://img.shields.io/badge/targets-net10.0%20%7C%20net8.0%20%7C%20netstandard2.0-512BD4)](https://github.com/mubbashir-ahmed/PaddleBilling.NET/blob/main/PaddleBilling.NET.csproj)

> Unofficial .NET SDK for the [Paddle Billing API](https://developer.paddle.com/api-reference/about). Strongly-typed clients, `IHttpClientFactory`-based, DI-first, with built-in webhook signature verification.

> Covers 133 of the 145 operations in the Paddle Billing API reference. Usage-based billing, which is in early access at Paddle, is not supported yet; see [Not yet supported](#not-yet-supported). The public API may still change before 1.0. The classic Paddle API is not included.

---

## Features

- One typed client per Billing resource, exposed from `IPaddleBillingClient`
- `IHttpClientFactory` + `IOptions<PaddleBillingOptions>` — no static state
- Bearer auth and the `Paddle-Version` header
- Cursor pagination (`after`, `per_page`, `meta.pagination`), plus `ListAll…Async` to stream every page
- Strongly-typed exceptions for 400, 401, 403, 404, 409, and 429
- `Paddle-Signature` HMAC-SHA256 verification with a replay window, plus pattern-matchable webhook events
- Optional Polly resilience in a separate package (`PaddleBilling.NET.Resilience`)
- Tracing through `ActivitySource`, with Paddle's request id on every span
- Multi-targets **net10.0**, **net8.0** and **netstandard2.0** — .NET 8+ and .NET Framework 4.7.2+

---

## Install

```bash
dotnet add package PaddleBilling.NET

# optional: retries, circuit breaker, and timeouts
dotnet add package PaddleBilling.NET.Resilience
```

---

## Compatibility

The library multi-targets **net10.0**, **net8.0** and **netstandard2.0**:

| Platform        | Supported versions | Notes                                                       |
| --------------- | ------------------ | ----------------------------------------------------------- |
| .NET            | 8, 9, 10           | .NET 10 uses the `net10.0` build; .NET 8 and 9 use `net8.0`, which depends on `Microsoft.Extensions.*` 8.x. |
| .NET Framework  | 4.7.2+             | Uses `netstandard2.0`. Tested on 4.7.2 and 4.8.             |

.NET Core 3.1 and .NET 5, 6, and 7 are not supported. The package installs there through `netstandard2.0`, but its dependencies (`Microsoft.Extensions.*` 10.x and `System.Text.Json` 10.x) report those runtimes as unsupported and warn at build time.

The test suite runs against **net10.0**, **net8.0**, **net48**, and **net472**, so the netstandard2.0 / .NET Framework path is verified rather than merely declared. **4.7.2 is the documented minimum floor** — older 4.x versions are technically in-spec for .NET Standard 2.0 but are not tested and may need binding redirects for the modern `System.Text.Json` / `Microsoft.Extensions.*` dependencies.

Resilience is a separate package because `Microsoft.Extensions.Http.Resilience` 10.x does not support .NET Framework: referencing it there produces "not supported" build warnings, and Microsoft does not test it on .NET Framework. The core `PaddleBilling.NET` package has no such dependency. `PaddleBilling.NET.Resilience` still builds for `netstandard2.0` and its tests pass on net48 and net472, but on .NET Framework you use it at your own risk.

---

## Quick start

### 1. Register the SDK

```csharp
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Extensions;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddPaddleBilling(options =>
{
    options.ApiKey = Environment.GetEnvironmentVariable("PADDLE_API_KEY")!;
    options.Environment = PaddleBillingEnvironment.Sandbox;
    options.WebhookSecret = Environment.GetEnvironmentVariable("PADDLE_WEBHOOK_SECRET");
});
```

Or bind from `IConfiguration` (section name `PaddleBilling`):

```csharp
// appsettings.json
// {
//   "PaddleBilling": {
//     "ApiKey": "pdl_...",
//     "Environment": "Sandbox",
//     "WebhookSecret": "pdl_ntfset_...",
//     "Timeout": "00:01:40"
//   }
// }

services.AddPaddleBilling(builder.Configuration);
```

### 2. Use it

```csharp
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Requests;

public class BillingService(IPaddleBillingClient paddle)
{
    public async Task<string?> GetProductNameAsync(string productId, CancellationToken ct)
    {
        var response = await paddle.Products.GetAsync(productId, cancellationToken: ct);
        return response.Data.Name;
    }
}
```

Live requests go to `https://api.paddle.com/`. Sandbox requests go to `https://sandbox-api.paddle.com/`. Set `BaseAddress` only when you need a test server or a proxy. The API key is sent only to the configured address.

`IPaddleBillingClient` and the resource clients are transient. They all share one named `HttpClient`, `"PaddleBilling.NET"` (`ServiceCollectionExtensions.HttpClientName`), so the SDK uses one handler chain and one connection pool. Inject them where you use them rather than holding one in a singleton, so `IHttpClientFactory` can rotate connections.

`IPaddleBillingClient` builds its resource clients itself, on first use. To fake one in tests, mock `IPaddleBillingClient`, or inject the resource client interface (for example `IProductsClient`) and register your fake before `AddPaddleBilling(...)`.

### 3. Add your own handlers (optional)

`AddPaddleBilling(...)` returns an `IPaddleBillingBuilder`. `ConfigureHttpClients` configures the SDK's shared `HttpClient`, so a handler or proxy applies to every resource client and to nothing else in your app:

```csharp
services
    .AddPaddleBilling(options => options.ApiKey = "pdl_...")
    .ConfigureHttpClients(client => client
        .AddHttpMessageHandler<LoggingHandler>()
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { Proxy = proxy }));
```

---

## Configuration

All options live on `PaddleBillingOptions` (binding section: `PaddleBilling`):

| Property            | Type                      | Default                              | Description                                              |
| ------------------- | ------------------------- | ------------------------------------ | -------------------------------------------------------- |
| `ApiKey`            | `string`                  | _(required)_                         | API key sent as `Authorization: Bearer`.                |
| `Environment`       | `PaddleBillingEnvironment`| `Live`                               | `Live` or `Sandbox`. Ignored when `BaseAddress` is set. Must match the API key. |
| `BaseAddress`       | `Uri?`                    | `null`                               | Absolute override for tests or a proxy. Must be `https` unless it is a loopback address. |
| `ApiVersion`        | `string`                  | `"1"`                                | Sent as the `Paddle-Version` header.                    |
| `Timeout`           | `TimeSpan`                | `100s`                               | Per-request timeout applied to every `HttpClient`. `Timeout.InfiniteTimeSpan` turns it off. Replaced by the pipeline's `TotalRequestTimeout` when resilience is added. |
| `WebhookSecret`     | `string?`                 | `null`                               | Destination secret. Required when verifying webhooks, unless `WebhookSecrets` is set. |
| `WebhookSecrets`    | `IList<string>`           | empty                                | More destination secrets, for several destinations posting to one endpoint. Any match is accepted. |
| `WebhookTolerance`  | `TimeSpan`                | `5s`                                 | Reject `Paddle-Signature` timestamps further from now than this. At least 1 second. |
| `UserAgent`         | `string?`                 | `PaddleBilling.NET/{version}`        | Override the outbound `User-Agent`.                     |

Options are validated by `IValidateOptions<PaddleBillingOptions>`. Under a .NET host (`WebApplication`, `Host.CreateApplicationBuilder`) validation runs at startup, so a missing API key fails fast; with a bare `ServiceCollection` it runs the first time a client is resolved. A key for the other environment also fails: keys starting `pdl_sdbx_` need `Sandbox`, and keys starting `pdl_live_` need `Live`. Paddle would otherwise answer every call with `403 Invalid or revoked API key`. Legacy keys, which have no prefix, and a custom `BaseAddress` skip this check. With `AddPaddleBilling` the webhook secret is checked when you verify a signature, not at startup.

On a configuration reload, `ApiKey`, `ApiVersion`, `UserAgent`, `WebhookSecret`, `WebhookSecrets` and `WebhookTolerance` apply to the next request. `Environment`, `BaseAddress` and `Timeout` apply to clients resolved after the reload.

---

## Requests and responses

Successful responses unwrap Paddle's `{ "data", "meta" }` envelope into `PaddleBillingResponse<T>` (`Data` and `RequestId`). Lists are `PaddleBillingListResponse<T>` and also carry `Pagination` (`PerPage`, `Next`, `HasMore`, `EstimatedTotal`), with `HasMore` and `NextCursor` available directly on the response.

Query objects write cursor and filter parameters for you: `after`, `per_page`, comma-separated `id` / `status` / `include`, `order_by=field[ASC|DESC]`, and date operators such as `created_at[GTE]`.

```csharp
var page = await paddle.Products.ListAsync(new ListProductsQuery
{
    PerPage = 50,
    Status = new[] { Status.Active },
});
```

Lists are paged with a cursor. Each page carries `HasMore` and `NextCursor`; set `After = page.NextCursor` on the query to fetch the next one. To walk every page, use the `ListAll…Async` extension on the client. It requests the next page only as you enumerate, so breaking out early stops the requests:

```csharp
await foreach (var subscription in paddle.Subscriptions.ListAllAsync(new ListSubscriptionsQuery { PerPage = 200 }))
{
    Console.WriteLine(subscription.Id);
}
```

JSON is snake_case. Null properties are omitted on write, so a `PATCH` stays partial. Fields Paddle lets you clear with JSON `null` use `Optional<T>`:

- leave the property `null` to omit it
- assign `Optional<string>.Null` to send JSON `null`
- assign a value (or rely on the implicit conversion) to send that value

Request properties Paddle requires are C# `required` members, so leaving one out is a compile error. `Data` on a single-resource response is never `null`: a success response without data throws a `PaddleBillingApiException`.

Money amounts stay strings in the minor unit, the way Paddle sends them. Timestamps are `DateTimeOffset`. `custom_data` is a `JsonElement`, so unknown keys round-trip. Include expansions are optional properties and are populated only when you request `include`.

Enums are read leniently. Paddle adds values (currencies, payment methods, event types) without a new API version, so a value this SDK version doesn't know reads as the enum's `Unrecognized` member instead of failing the whole response or webhook. `Unrecognized` can't be sent back: a request body that holds it throws an `ArgumentException` before anything is sent. For a `PATCH`, build a new object with only the values you want to change rather than sending back one you fetched.

A few single-resource responses are paged, for example `Metrics.RunExploreMetricsQueryAsync`. Their `Pagination` property carries `HasMore` and `NextCursor`; set the query's `After` to `NextCursor` to get the next page.

Ids passed to client methods are escaped as one path segment. An empty id, `.` or `..` throws an `ArgumentException`.

Where Paddle accepts one of several shapes, the property type is an abstract base and you assign the variant you need. For example, transaction items can reference a catalog price or carry a non-catalog price:

```csharp
await paddle.Transactions.CreateAsync(new TransactionCreate
{
    Items = new TransactionItemCreate[]
    {
        new TransactionItemCreateWithPriceId { PriceId = "pri_...", Quantity = 1 },
        new TransactionItemCreateWithPrice
        {
            Quantity = 1,
            Price = new TransactionPriceCreateWithProductId
            {
                ProductId = "pro_...",
                Description = "Setup fee",
                UnitPrice = new Money { Amount = "5000", CurrencyCode = CurrencyCode.USD },
            },
        },
    },
});
```

The same pattern covers subscription update items (`SubscriptionUpdateItem`), one-time charges (`SubscriptionChargeItem`), transaction previews (`TransactionPreviewCreate`), resuming (`SubscriptionResume`), reports (`ReportCreate`), and simulations (`SimulationCreate`, `SimulationUpdate`).

Invoice PDFs, credit-note PDFs, and report CSVs are not returned inline. `Transactions.GetInvoiceAsync`, `Adjustments.GetCreditNoteAsync`, and `Reports.GetCsvAsync` return a `DownloadUrl`: a temporary link. Invoice and credit-note links expire after an hour, report CSV links after 3 minutes. Download the file from `Url` with your own HTTP client, and request a new link instead of storing one.

Subscriptions are not created by a direct call. Create a transaction; Paddle creates the subscription from it.

---

## Resilience (optional)

Install `PaddleBilling.NET.Resilience` and call `AddPaddleBillingResilience()`, before or after `AddPaddleBilling(...)`, to wrap **only** the SDK's HTTP clients in the standard Polly pipeline — retry with exponential backoff + jitter, a circuit breaker, total-request and per-attempt timeouts, and a concurrency limiter. It builds on [`Microsoft.Extensions.Http.Resilience`](https://learn.microsoft.com/dotnet/core/resilience/http-resilience):

```csharp
services
    .AddPaddleBilling(options => options.ApiKey = "pdl_...")
    .AddPaddleBillingResilience();

// Or tune the pipeline (call it once; a second call throws):
services.AddPaddleBillingResilience(options =>
{
    options.Retry.MaxRetryAttempts = 5;
    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(15);
});
```

It does not touch other `HttpClient`s in your app. All resource clients share one pipeline, so one circuit breaker and one concurrency limit cover all of the SDK's traffic to Paddle.

`GET` requests, and the read-only previews (`pricing-preview`, `transactions/preview`, the subscription previews, and `metrics/explore`), are retried on any transient failure. Other `POST`, `PATCH`, and `DELETE` requests are retried only when Paddle returns `429 Too Many Requests`, because Paddle rejects a rate-limited request before acting on it. A timeout or `5xx` on a write is not retried: Paddle may already have created the transaction, charge, or refund, and a retry could create it twice. This rule wraps any `Retry.ShouldHandle` you set in the configure callback.

With resilience added, the pipeline's `TotalRequestTimeout` (30 seconds by default) bounds each call, retries included, and `PaddleBillingOptions.Timeout` no longer applies.

A pipeline timeout throws `PaddleBillingTimeoutException`, and an open circuit breaker or a full concurrency limiter throws `PaddleBillingTransportException`, so you never catch Polly's own exception types. See [Error handling](#error-handling).

---

## Tracing

Each SDK call starts an `Activity` from the `PaddleBilling.NET` source, named after the route with ids replaced, such as `Paddle GET customers/{id}`. Nothing is recorded until something listens. With OpenTelemetry:

```csharp
using PaddleBilling.NET.Diagnostics;

builder.Services.AddOpenTelemetry().WithTracing(tracing => tracing
    .AddSource(PaddleBillingTelemetry.SourceName)
    .AddHttpClientInstrumentation());
```

| Tag | Value |
| --- | --- |
| `http.request.method` | `GET`, `POST`, … |
| `url.template` | The route, such as `customers/{id}/addresses`. Ids never appear in span names or tags. |
| `http.response.status_code` | When Paddle answered |
| `paddle.request_id` | Paddle's `Request-Id`. Quote it to Paddle support. |
| `paddle.error_code` | Paddle's error code, such as `entity_not_found`, on an error response |
| `error.type` | The exception type, on any failure |

The `HttpClient` spans sit under the SDK span, so a request retried by the resilience add-on shows as one SDK span with an HTTP span per attempt.

---

## Verifying webhooks

`Paddle-Signature` looks like `ts=<unix>;h1=<hex>`. The verifier HMACs `"{ts}:{rawBody}"` with SHA256 and the destination secret, compares in fixed time, and rejects timestamps outside `WebhookTolerance`. During secret rotation a header can carry more than one `h1`; any match is accepted.

If several notification destinations post to the same endpoint, list their secrets in `WebhookSecrets`; a signature matching any of them, or `WebhookSecret`, is accepted.

An app that only receives webhooks, and never calls the API, can register just the verifier and parser. It needs no API key, and a missing webhook secret fails at startup:

```csharp
builder.Services.AddPaddleBillingWebhooks(options =>
    options.WebhookSecret = builder.Configuration["PaddleBilling:WebhookSecret"]);
```

Inject `IWebhookEventParser` and pass it the request body. `VerifyAndParseAsync` reads `Request.Body` and verifies the bytes as sent; the byte and stream overloads are safer than the `string` ones, because turning bytes into a string and back can change them (a byte order mark is dropped, invalid UTF-8 is replaced) and make a genuine signature fail.

58 event types have their own record with a typed `Data`. Other event names, including the 3 usage-billing events listed under [Not yet supported](#not-yet-supported), come back as `UnknownWebhookEvent`. Every event has `RawData`, the unparsed `data`, so you can read a field this SDK version does not model yet. Constants live on `WebhookEventNames`.

A correctly signed body that can't be read throws `PaddleBillingWebhookParseException`, with `EventType`, `EventId` and `RawBody`. Retrying won't fix it, so keep the body to process after an SDK update and answer 200, or Paddle resends it (up to 60 times over two days in live).

Paddle delivers at least once and doesn't guarantee order. Deduplicate on `EventId`: it is the same for retries, replays, and every notification destination, while `NotificationId` differs for each. Use `OccurredAt`, not arrival time, to order events.

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Models.Webhooks.Events;

[ApiController]
[Route("webhooks/paddle")]
public class WebhookController(IWebhookEventParser webhooks, ILogger<WebhookController> logger) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Handle()
    {
        var signature = Request.Headers["Paddle-Signature"].ToString();

        PaddleBillingWebhookEvent evt;
        try
        {
            evt = await webhooks.VerifyAndParseAsync(Request.Body, signature, HttpContext.RequestAborted);
        }
        catch (PaddleBillingWebhookVerificationException ex)
        {
            logger.LogWarning("Rejected a webhook: {Failure}", ex.Failure);
            return Unauthorized();
        }
        catch (PaddleBillingWebhookParseException ex)
        {
            // Signed by Paddle but unreadable: store ex.RawBody to process later, and stop the retries.
            logger.LogError(ex, "Could not read {EventType} {EventId}", ex.EventType, ex.EventId);
            return Ok();
        }

        // Skip an event you have already handled, keyed on evt.EventId.

        switch (evt)
        {
            case TransactionCompletedEvent e:
                // Fulfil the order for e.Data.
                logger.LogInformation("Transaction {Id} completed", e.Data?.Id);
                break;
            case SubscriptionUpdatedEvent e:
                // Sync e.Data.Status, e.Data.Items, and so on.
                logger.LogInformation("Subscription {Id} is {Status}", e.Data?.Id, e.Data?.Status);
                break;
            case UnknownWebhookEvent e:
                logger.LogInformation("Unhandled event {Name}", e.EventType);
                break;
        }

        return Ok();
    }
}
```

`TryVerifyAndParse` returns `false` instead of throwing `PaddleBillingWebhookVerificationException`. `VerifyAndParse` throws `PaddleBillingWebhookVerificationException` on a bad signature; its `Failure` says why (`MissingHeader`, `MalformedHeader`, `TimestampOutOfRange` or `SignatureMismatch`). `IWebhookVerifier.Verify` is the low-level check when you want to parse the body yourself, and its `out WebhookVerificationFailure` overload gives the same reason. A missing webhook secret throws `InvalidOperationException` at verify time.

`IPaddleBillingService` exposes the root client, the verifier, and the parser together if you prefer one injection.

---

## Error handling

Non-2xx responses become a typed exception. Each one derives from `PaddleBillingApiException` and carries `StatusCode`, `RequestId`, `ErrorType`, `ErrorCode`, `DocumentationUrl`, and `RawResponseBody`.

| HTTP status | Exception                              | Extras                          |
| ----------- | -------------------------------------- | ------------------------------- |
| 400         | `PaddleBillingValidationException`     | `Errors` (`Field`, `Message`)   |
| 401         | `PaddleBillingAuthenticationException` |                                 |
| 403         | `PaddleBillingForbiddenException`      |                                 |
| 404         | `PaddleBillingNotFoundException`       |                                 |
| 409         | `PaddleBillingConflictException`       |                                 |
| 429         | `PaddleBillingRateLimitException`      | `RetryAfter` (`TimeSpan?`)      |
| other       | `PaddleBillingApiException`            |                                 |

A request that gets no response from Paddle throws `PaddleBillingTransportException`, with `Method`, `RequestPath` (without the query string) and the original exception as `InnerException`:

| What happened | Exception |
| --- | --- |
| DNS, connection or TLS failure, or the connection dropped mid-response | `PaddleBillingTransportException` |
| `PaddleBillingOptions.Timeout`, or the resilience pipeline's attempt or total timeout | `PaddleBillingTimeoutException` (derives from `PaddleBillingTransportException`) |
| Resilience add-on: circuit breaker open, or concurrency limiter full | `PaddleBillingTransportException` |

Cancelling your own `CancellationToken` still throws `OperationCanceledException`, so a timeout and your own cancellation are told apart.

After a transport failure or timeout on a write, such as a create, Paddle may still have acted on it. The SDK sends no idempotency key, so check whether it happened (for example, list by the `custom_data` you sent) before sending it again.

All SDK exceptions, including `PaddleBillingWebhookVerificationException`, inherit from `PaddleBillingException`.

Invalid arguments fail before any request is sent, with the standard .NET exceptions rather than `PaddleBillingException`: a `null` resource id throws `ArgumentNullException`, and an empty, whitespace, `.` or `..` id throws `ArgumentException`.

```csharp
using PaddleBilling.NET.Exceptions;

try
{
    await paddle.Products.GetAsync("pro_missing");
}
catch (PaddleBillingNotFoundException ex)
{
    _logger.LogWarning("Product not found. Request id: {RequestId}", ex.RequestId);
}
catch (PaddleBillingRateLimitException ex)
{
    await Task.Delay(ex.RetryAfter ?? TimeSpan.FromSeconds(5));
}
catch (PaddleBillingTransportException ex)   // includes PaddleBillingTimeoutException
{
    _logger.LogWarning(ex, "Paddle unreachable: {Method} {Path}", ex.Method, ex.RequestPath);
}
```

---

## Project structure

```
Paddle.NET/
├── PaddleBilling.NET.slnx
├── PaddleBilling.NET.csproj      core package, multi-target net10.0 + net8.0 + netstandard2.0
├── Directory.Build.props
├── .editorconfig
│
├── Clients/                      resource client implementations
│   ├── Base/                     ApiClientBase
│   ├── PaddleBillingClient.cs    root façade
│   └── <Resource>Client.cs
│
├── Interfaces/
│   ├── Clients/                  one interface per resource, plus ListAllExtensions
│   └── Services/                 webhook verifier and parser
│
├── Models/
│   ├── Api/                      Billing entities and per-resource query objects, modeled on the OpenAPI spec
│   ├── Common/                   response envelopes
│   ├── Requests/                 query base class, query-string builder, date filters, pagination
│   └── Webhooks/Events/          typed events and WebhookEventNames
│
├── Services/                     WebhookVerifier, WebhookEventParser, PaddleBillingService
├── Serialization/                JSON options, Optional<T>, lenient enum converter
├── Exceptions/
├── Extensions/                   AddPaddleBilling
├── Http/                         auth handler, user-agent handler, endpoint catalogue
├── Diagnostics/                  PaddleBillingTelemetry (ActivitySource)
├── Configurations/               options, environment, validator
├── Compatibility/                netstandard2.0 polyfills
│
├── PaddleBilling.NET.Resilience/ optional resilience package (AddPaddleBillingResilience)
│
└── tests/PaddleBilling.NET.Tests/  xUnit + FluentAssertions + NSubstitute
    └── Fixtures/                 operations and webhook examples from Paddle's OpenAPI spec
```

---

## Supported resources

`IPaddleBillingClient` exposes each resource as a property (for example `paddle.Products`, `paddle.Subscriptions`):

| Resource | Client | Methods |
| --- | --- | --- |
| Account | `IAccountClient` | `GetAsync`, `UpdateAsync` |
| Addresses | `IAddressesClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Adjustments | `IAdjustmentsClient` | `ListAsync`, `CreateAsync`, `GetCreditNoteAsync` |
| API keys | `IApiKeysClient` | `ListAsync`, `GetAsync`, `CreateRotationAsync`, `ListRotationsAsync`, `GetRotationAsync` |
| API root | `IApiRootClient` | `GetAsync` |
| Businesses | `IBusinessesClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Checkout domains | `ICheckoutDomainsClient` | `ListAsync`, `GetAsync`, `DeleteAsync`, `VerifyPaymentMethodAsync` |
| Checkout styles (inline) | `ICheckoutStylesClient` | `GetAsync`, `UpdateAsync` |
| Client tokens | `IClientTokensClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Countries | `ICountriesClient` | `ListAsync` |
| Currencies | `ICurrenciesClient` | `ListAsync` |
| Customer portals | `ICustomerPortalsClient` | `CreateSessionAsync` |
| Customers | `ICustomersClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, `ListCreditBalancesAsync`, `GenerateAuthenticationTokenAsync` |
| Discount groups | `IDiscountGroupsClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Discounts | `IDiscountsClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Event types | `IEventTypesClient` | `ListAsync` |
| Events | `IEventsClient` | `ListAsync` |
| IP addresses | `IIpAddressesClient` | `GetAsync` |
| Metrics | `IMetricsClient` | `ListExploreMetricEntitiesAsync`, `RunExploreMetricsQueryAsync`, `GetMonthlyRecurringRevenueAsync`, `GetActiveSubscribersAsync`, `GetMonthlyRecurringRevenueChangeAsync`, `GetRevenueAsync`, `GetRefundsAsync`, `GetChargebacksAsync`, `GetCheckoutConversionAsync` |
| Notification logs | `INotificationLogsClient` | `ListAsync` |
| Notification settings | `INotificationSettingsClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync` |
| Notifications | `INotificationsClient` | `ListAsync`, `GetAsync`, `ReplayAsync` |
| Payment methods | `IPaymentMethodsClient` | `ListCustomerPaymentMethodsAsync`, `GetCustomerPaymentMethodAsync`, `DeleteCustomerPaymentMethodAsync` |
| Prices | `IPricesClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Pricing preview | `IPricingPreviewClient` | `PreviewPricesAsync` |
| Products | `IProductsClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Reports | `IReportsClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `GetCsvAsync` |
| Settings | `ISettingsClient` | `GetBalanceCurrencyAsync`, `UpdateBalanceCurrencyAsync`, `GetCheckoutFeaturesAsync`, `UpdateCheckoutFeaturesAsync`, `GetCheckoutPaymentMethodSettingsAsync`, `UpdateCheckoutPaymentMethodSettingsAsync`, `GetCheckoutRecoveryAsync`, `UpdateCheckoutRecoveryAsync`, `GetCheckoutStylesOverlayAsync`, `UpdateCheckoutStylesOverlayAsync`, `GetCheckoutUrlAsync`, `UpdateCheckoutUrlAsync`, `GetCurrencyConversionsAsync`, `UpdateCurrencyConversionsAsync`, `GetStatementDescriptorSettingsAsync`, `UpdateStatementDescriptorSettingsAsync`, `GetTaxSettingsAsync`, `UpdateTaxSettingsAsync` |
| Simulation run events | `ISimulationRunEventsClient` | `ListAsync`, `GetAsync`, `ReplayAsync` |
| Simulation runs | `ISimulationRunsClient` | `ListAsync`, `CreateAsync`, `GetAsync` |
| Simulation types | `ISimulationTypesClient` | `ListAsync` |
| Simulations | `ISimulationsClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Subscription history | `ISubscriptionHistoryClient` | `ListAsync` |
| Subscriptions | `ISubscriptionsClient` | `ListAsync`, `GetAsync`, `UpdateAsync`, `CancelAsync`, `PauseAsync`, `ResumeAsync`, `ActivateAsync`, `GetUpdatePaymentMethodTransactionAsync`, `PreviewUpdateAsync`, `CreateChargeAsync`, `PreviewChargeAsync` |
| Transactions | `ITransactionsClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, `PreviewCreateAsync`, `ReviseAsync`, `GetInvoiceAsync` |
| Verifications | `IVerificationsClient` | `ListAsync`, `GetAsync` |

Every paginated `List…Async` also has a `ListAll…Async` extension that walks all pages.

### Not yet supported

Usage-based billing is in the [Paddle API reference](https://developer.paddle.com/api-reference/about) but in early access (beta) at Paddle, so the SDK doesn't cover it yet:

| Area | Operations | Paddle status |
| --- | --- | --- |
| Usage-based billing | meters, usage balance units, usage balances and grants, usage events (12 operations) | Early access (beta) |

Its webhook events `meter.created`, `meter.updated`, and `usage_balance.depleted` arrive as `UnknownWebhookEvent`.

---

## Development

Requirements: .NET 10 SDK. The test project multi-targets **net10.0**, **net8.0**, **net48**, and **net472**; the two .NET Framework targets only execute on Windows (with the .NET Framework 4.7.2/4.8 developer packs installed). On non-Windows hosts only the net10.0 and net8.0 targets run.

```bash
dotnet build
dotnet test
dotnet test -f net10.0
```

The repository uses `Directory.Build.props`, `.editorconfig`, and `TreatWarningsAsErrors`. Run `dotnet build` and `dotnet test` before submitting a PR.

---

## Contributing

Contributions are welcome: bug reports, fixes, new endpoints, docs, and tests.

1. Check [existing issues](https://github.com/mubbashir-ahmed/PaddleBilling.NET/issues) or open one to discuss larger changes first.
2. Fork the repo and create a branch from `main`.
3. Make your change, with tests where it makes sense.
4. Run `dotnet build -c Release` and `dotnet test -c Release`.
5. Open a pull request against `main`.

See [CONTRIBUTING.md](https://github.com/mubbashir-ahmed/PaddleBilling.NET/blob/main/CONTRIBUTING.md). By contributing, you agree that your contributions are licensed under the project's MIT license.

---

## License

MIT. See [LICENSE](https://github.com/mubbashir-ahmed/PaddleBilling.NET/blob/main/LICENSE).

Paddle is a trademark of Paddle.com Market Ltd. This project is unofficial and not endorsed by Paddle.
