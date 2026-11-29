# PaddleBilling.NET

[![NuGet](https://img.shields.io/nuget/v/PaddleBilling.NET.svg)](https://www.nuget.org/packages/PaddleBilling.NET)
[![NuGet Downloads](https://img.shields.io/nuget/dt/PaddleBilling.NET.svg)](https://www.nuget.org/packages/PaddleBilling.NET)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Build](https://github.com/mubbashir-ahmed/Paddle.NET/actions/workflows/publish.yml/badge.svg)](https://github.com/mubbashir-ahmed/Paddle.NET/actions/workflows/publish.yml)
[![Target Frameworks](https://img.shields.io/badge/targets-net10.0%20%7C%20netstandard2.0-512BD4)](PaddleBilling.NET.csproj)

> Unofficial .NET SDK for the [Paddle Billing API](https://developer.paddle.com/api-reference/about/overview). Strongly-typed clients, `IHttpClientFactory`-based, DI-first, with built-in webhook signature verification.

> **Status — pre-1.0 (`0.1.0`).** The documented Paddle Billing API in the current OpenAPI snapshot is implemented and covered by tests. The public API may still change before 1.0. The classic Paddle API is not included.

---

## Features

- One typed client per Billing resource, exposed from `IPaddleBillingClient`
- `IHttpClientFactory` + `IOptions<PaddleBillingOptions>` — no static state
- Bearer auth and the `Paddle-Version` header
- Cursor pagination (`after`, `per_page`, `meta.pagination`)
- Strongly-typed exceptions for 400, 401, 403, 404, 409, and 429
- `Paddle-Signature` HMAC-SHA256 verification with a replay window, plus pattern-matchable webhook events
- Optional Polly resilience (`AddPaddleBillingResilience()`)
- Multi-targets **net10.0** and **netstandard2.0** — modern .NET, .NET Core 2.0+, and .NET Framework 4.7.2+

---

## Install

```bash
dotnet add package PaddleBilling.NET
```

---

## Compatibility

The library multi-targets **net10.0** and **netstandard2.0**. The `netstandard2.0` target is what gives it broad reach:

| Platform                 | Supported versions                       |
| ------------------------ | ---------------------------------------- |
| .NET / .NET Core         | .NET Core 2.0+, .NET 5, 6, 7, 8, 9, 10   |
| .NET Framework           | 4.7.2+                                    |
| Mono / Xamarin / Unity   | any target supporting .NET Standard 2.0  |

The test suite runs against **net10.0**, **net48**, and **net472**, so the netstandard2.0 / .NET Framework path is verified rather than merely declared. **4.7.2 is the documented minimum floor** — older 4.x versions are technically in-spec for .NET Standard 2.0 but are not tested and may need binding redirects for the modern `System.Text.Json` / `Microsoft.Extensions.*` dependencies.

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
        return response.Data?.Name;
    }
}
```

Live requests go to `https://api.paddle.com/`. Sandbox requests go to `https://sandbox-api.paddle.com/`. Set `BaseAddress` only when you need a test server or a proxy.

---

## Configuration

All options live on `PaddleBillingOptions` (binding section: `PaddleBilling`):

| Property            | Type                      | Default                              | Description                                              |
| ------------------- | ------------------------- | ------------------------------------ | -------------------------------------------------------- |
| `ApiKey`            | `string`                  | _(required)_                         | API key sent as `Authorization: Bearer`.                |
| `Environment`       | `PaddleBillingEnvironment`| `Live`                               | `Live` or `Sandbox`. Ignored when `BaseAddress` is set. |
| `BaseAddress`       | `Uri?`                    | `null`                               | Absolute override for tests or a proxy.                 |
| `ApiVersion`        | `string`                  | `"1"`                                | Sent as the `Paddle-Version` header.                    |
| `Timeout`           | `TimeSpan`                | `100s`                               | Per-request timeout applied to every `HttpClient`.      |
| `WebhookSecret`     | `string?`                 | `null`                               | Destination secret. Required when verifying webhooks.   |
| `WebhookTolerance`  | `TimeSpan`                | `5s`                                 | Reject `Paddle-Signature` timestamps older than this.   |
| `UserAgent`         | `string?`                 | `PaddleBilling.NET/{version}`        | Override the outbound `User-Agent`.                     |

Validation runs on startup via `IValidateOptions<PaddleBillingOptions>`, so a missing API key fails fast. The webhook secret is checked when you verify a signature, not at startup.

---

## Requests and responses

Successful responses unwrap Paddle's `{ "data", "meta" }` envelope into `PaddleBillingResponse<T>` (`Data` and `RequestId`). Lists are `PaddleBillingListResponse<T>` and also carry `PerPage`, `Next`, `HasMore`, and `EstimatedTotal`.

Query objects write cursor and filter parameters for you: `after`, `per_page`, comma-separated `id` / `status` / `include`, `order_by=field[ASC|DESC]`, and date operators such as `created_at[GTE]`.

```csharp
var page = await paddle.Products.ListAsync(new ListProductsQuery
{
    PerPage = 50,
    Status = new[] { StatusQuery.Active },
});
```

JSON is snake_case. Null properties are omitted on write, so a `PATCH` stays partial. Fields Paddle lets you clear with JSON `null` use `Optional<T>`:

- leave the property `null` to omit it
- assign `Optional<string>.Null` to send JSON `null`
- assign a value (or rely on the implicit conversion) to send that value

Money amounts stay strings in the minor unit, the way Paddle sends them. Timestamps are `DateTimeOffset`. `custom_data` is a `JsonElement`, so unknown keys round-trip. Include expansions are optional properties and are populated only when you request `include`.

Invoice PDFs, credit-note PDFs, and report CSVs come back as `PaddleBillingFile` (`Content`, `ContentType`, `FileName`).

Subscriptions are not created by a direct call. Create a transaction; Paddle creates the subscription from it.

---

## Resilience (optional)

Call `AddPaddleBillingResilience()` after `AddPaddleBilling(...)` to wrap **only** the SDK's HTTP clients in the standard Polly pipeline — retry with exponential backoff + jitter, a circuit breaker, total-request and per-attempt timeouts, and a concurrency limiter. It builds on [`Microsoft.Extensions.Http.Resilience`](https://learn.microsoft.com/dotnet/core/resilience/http-resilience):

```csharp
services
    .AddPaddleBilling(options => options.ApiKey = "pdl_...")
    .AddPaddleBillingResilience();

services.AddPaddleBillingResilience(options =>
{
    options.Retry.MaxRetryAttempts = 5;
    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(15);
});
```

It does not touch other `HttpClient`s in your app. The standard pipeline only retries idempotent requests by default, so it will not blindly re-issue writes such as `CreateAsync`.

---

## Verifying webhooks

`Paddle-Signature` looks like `ts=<unix>;h1=<hex>`. The verifier HMACs `"{ts}:{rawBody}"` with SHA256 and the destination secret, compares in fixed time, and rejects timestamps outside `WebhookTolerance`. During secret rotation a header can carry more than one `h1`; any match is accepted.

Inject `IWebhookEventParser` and call `TryVerifyAndParse`. Each documented `event_type` is its own type. Unknown names fall through to `UnknownWebhookEvent`. Constants live on `WebhookEventNames`.

```csharp
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Models.Webhooks.Events;

[ApiController]
[Route("webhooks/paddle")]
public class WebhookController(IWebhookEventParser webhooks) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Handle()
    {
        using var reader = new StreamReader(Request.Body);
        var body = await reader.ReadToEndAsync();
        var signature = Request.Headers["Paddle-Signature"].ToString();

        if (!webhooks.TryVerifyAndParse(body, signature, out var evt))
        {
            return Unauthorized();
        }

        switch (evt)
        {
            case TransactionCompletedEvent e:
                await FulfillAsync(e.Data!);
                break;
            case SubscriptionUpdatedEvent e:
                await SyncAsync(e.Data!);
                break;
            case UnknownWebhookEvent e:
                _logger.LogInformation("Unhandled event {Name}", e.EventType);
                break;
        }

        return Ok();
    }
}
```

`VerifyAndParse` throws `PaddleBillingWebhookVerificationException` on a bad signature. `IWebhookVerifier.Verify` is the low-level check when you want to parse the body yourself. A missing `WebhookSecret` throws `InvalidOperationException` at verify time.

`IPaddleBillingService` exposes the root client, the verifier, and the parser together if you prefer one injection.

---

## Error handling

Non-2xx responses become a typed exception. Each one carries `StatusCode`, `RequestId`, `ErrorType`, `ErrorCode`, `DocumentationUrl`, and the raw body.

| HTTP status | Exception                              | Extras                          |
| ----------- | -------------------------------------- | ------------------------------- |
| 400         | `PaddleBillingValidationException`     | `Errors` (`Field`, `Message`)   |
| 401         | `PaddleBillingAuthenticationException` |                                 |
| 403         | `PaddleBillingForbiddenException`      |                                 |
| 404         | `PaddleBillingNotFoundException`       |                                 |
| 409         | `PaddleBillingConflictException`       |                                 |
| 429         | `PaddleBillingRateLimitException`      | `RetryAfter` (`TimeSpan?`)      |
| other       | `PaddleBillingApiException`            |                                 |

All inherit from `PaddleBillingException`.

```csharp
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
```

---

## Project structure

```
Paddle.NET/
├── PaddleBilling.NET.csproj      multi-target net10.0 + netstandard2.0
├── Directory.Build.props
├── .editorconfig
│
├── Clients/                      resource client implementations
│   ├── Base/                     ApiClientBase
│   ├── PaddleBillingClient.cs    root façade
│   └── <Resource>Client.cs
│
├── Interfaces/
│   ├── Clients/                  one interface per resource
│   └── Services/                 webhook verifier and parser
│
├── Models/
│   ├── Api/                      Billing entities, generated from the OpenAPI spec
│   ├── Common/                   response envelopes and file downloads
│   ├── Requests/                 query objects and the cursor query builder
│   └── Webhooks/Events/          typed events and WebhookEventNames
│
├── Services/                     WebhookVerifier, WebhookEventParser, PaddleBillingService
├── Serialization/                JSON options and Optional<T>
├── Exceptions/
├── Extensions/                   AddPaddleBilling and AddPaddleBillingResilience
├── Http/                         auth handler, user-agent handler, endpoint catalogue
├── Configurations/               options, environment, validator
├── Compatibility/                netstandard2.0 polyfills
│
└── tests/PaddleBilling.NET.Tests/  xUnit + FluentAssertions + NSubstitute
```

---

## Supported resources

`IPaddleBillingClient` exposes each resource as a property (for example `paddle.Products`, `paddle.Subscriptions`):

| Resource | Client | Methods |
| --- | --- | --- |
| Account | `IAccountClient` | `GetAsync`, `PatchAsync` |
| Addresses | `IAddressesClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Adjustments | `IAdjustmentsClient` | `ListAsync`, `CreateAsync`, `GetCreditNoteAsync` |
| API root | `IApiRootClient` | `GetAsync` |
| Businesses | `IBusinessesClient` | `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync` |
| Checkout domains | `ICheckoutDomainsClient` | `ListAsync`, `GetAsync`, `DeleteAsync`, `VerifyPaymentMethodAsync` |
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

---

## Development

Requirements: .NET 10 SDK. The test project multi-targets **net10.0**, **net48**, and **net472**; the two .NET Framework targets only execute on Windows (with the .NET Framework 4.7.2/4.8 developer packs installed). On non-Windows hosts only the net10.0 target runs.

```bash
dotnet build
dotnet test
dotnet test -f net10.0
```

The repository uses `Directory.Build.props`, `.editorconfig`, and `TreatWarningsAsErrors`. Run `dotnet build` and `dotnet test` before submitting a PR.

---

## Contributing

Contributions are welcome: bug reports, fixes, new endpoints, docs, and tests.

1. Check [existing issues](https://github.com/mubbashir-ahmed/Paddle.NET/issues) or open one to discuss larger changes first.
2. Fork the repo and create a branch from `main`.
3. Make your change, with tests where it makes sense.
4. Run `dotnet build -c Release` and `dotnet test -c Release`.
5. Open a pull request against `main`.

See [CONTRIBUTING.md](CONTRIBUTING.md). By contributing, you agree that your contributions are licensed under the project's MIT license.

---

## License

MIT. See [LICENSE](LICENSE).

Paddle is a trademark of Paddle.com Market Ltd. This project is unofficial and not endorsed by Paddle.
