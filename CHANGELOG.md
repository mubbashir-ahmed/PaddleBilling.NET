# Changelog

All notable changes to PaddleBilling.NET and PaddleBilling.NET.Resilience. The SDK is pre-1.0, so a minor version can include breaking changes.

## [Unreleased]

### Added

- `PaddleBillingApiException.Error` returns a `PaddleBillingErrorInfo` with everything Paddle said about a failed call: `Type`, `Code`, `Detail`, `DocumentationUrl`, `RequestId`, the field `Errors` and the `RawResponseBody`. The existing properties such as `ErrorCode` and `RequestId` still work and read from it.
- Each API exception has a constructor that takes a `PaddleBillingErrorInfo`, for example `new PaddleBillingNotFoundException(message, error)`, and one that takes only a message. Use them to build exceptions in your own tests.

### Changed

- Success responses are read straight from the response stream instead of first being read into a string. The body is only read as text when it cannot be read, so the exception can carry it in `RawResponseBody`.
- A success body with the wrong shape now throws a `PaddleBillingApiException` saying the body could not be read, with the parse error as `InnerException`. Before, a list whose `data` was not an array, or whose body was not a JSON object, returned an empty list, and a `meta` that was not an object was ignored. A single-resource body that is not a JSON object used to throw a "no data" error and now throws this one. Empty bodies, and lists without `data`, behave as before.

### Deprecated

- The exception constructors that take the error fields one by one (`rawResponseBody`, `requestId`, `errorType`, `errorCode`, `documentationUrl`) are obsolete. Use the constructors that take a `PaddleBillingErrorInfo`. The old ones will be removed in 0.4.0.

### Fixed

- The webhook verifier now rejects an `h1` signature that has spaces between its hex digits, such as `h1=a bc…`, as `MalformedHeader`. Before, a space next to a hex digit was accepted while parsing. Such a header still could not pass verification, because the HMAC had to match.

## [0.3.0] - 2026-12-15

This release fixes problems found in a code review of 0.2.0. Some fixes change the public API: see **Breaking changes** before you upgrade.

### Breaking changes

- `AddPaddleBilling(...)` returns `IPaddleBillingBuilder` instead of `IHttpClientBuilder`. The old return value configured only one of the SDK's 36 clients, so a handler or proxy added to it silently skipped the rest. Use `ConfigureHttpClients(...)` to configure every client:

  ```csharp
  services
      .AddPaddleBilling(options => options.ApiKey = "pdl_...")
      .ConfigureHttpClients(client => client.AddHttpMessageHandler<LoggingHandler>());
  ```

  `IPaddleBillingBuilder` is in the `PaddleBilling.NET.Interfaces.Extensions` namespace. Chained calls like the one above need no extra `using`; add `using PaddleBilling.NET.Interfaces.Extensions;` only where you write the type name, for example to store the builder in a variable or pass it to a method.

- Every resource client shares one named `HttpClient`, `"PaddleBilling.NET"` (`ServiceCollectionExtensions.HttpClientName`), instead of one per resource named after its interface. An app with its own typed client named like an SDK interface, such as `MyApp.IProductsClient`, no longer fails at startup, and the SDK now uses one handler chain, connection pool and (with resilience) circuit breaker. `HttpClientNames` is obsolete and returns only that name.
- `PaddleBillingClient` takes an `IHttpClientFactory` instead of the 36 resource clients, and builds each resource client on first use. It no longer uses resource clients registered in DI: to fake one, mock `IPaddleBillingClient`, or inject the resource client interface directly.
- `AddPaddleBillingResilience` chains on `IPaddleBillingBuilder`, and the `IHttpClientBuilder` overload is removed. Calling it a second time throws `InvalidOperationException` instead of stacking a second pipeline.
- `IPaddleBillingClient` and `IPaddleBillingService` are registered as transient instead of singleton. A singleton kept the same HTTP clients for the life of the app, so connections were never refreshed and DNS changes were missed. Inject them where you use them rather than holding one in a singleton of your own.
- `AddPaddleBilling(...)` keeps your own `IWebhookVerifier`, `IWebhookEventParser`, `IPaddleBillingService` or `IPaddleBillingClient` if you register it first. Before, the SDK's version replaced it.
- `BaseAddress` must use `https` unless it points at a loopback address such as `localhost`, so the API key is never sent unencrypted.
- An empty, whitespace, `.` or `..` resource id throws `ArgumentException`. Before, the URL resolved to a different endpoint.
- A request body that cannot be serialized, such as one holding an `Unrecognized` enum value, throws `ArgumentException` before the request is sent.
- A success response whose body cannot be read throws `PaddleBillingApiException`, with the raw body attached, instead of `JsonException`.
- `PaddleBillingJsonOptions.Default` is read-only. Copy it with `new JsonSerializerOptions(PaddleBillingJsonOptions.Default)` to customise.
- `PaddleBillingListResponse<T>` holds its pagination in `Pagination` (a `PaddleBillingPageInfo`), like `PaddleBillingResponse<T>`. `PerPage`, `Next` and `EstimatedTotal` moved there: use `page.Pagination?.PerPage`. `HasMore` and `NextCursor` stay on the response. The constructor takes `(data, requestId, pagination)`.
- Most list queries derive from the new `PaddleBillingListQuery`, which declares `After`, `PerPage`, `OrderBy` and `SkipCount`. Object initializers are unchanged.
- `SkipCount` is `bool?` instead of `string?`. Set `SkipCount = true` to send the `Skip-Count` header.
- Request properties Paddle requires are `required`, and non-nullable where they were nullable, in the request models used only to send data. Leaving one out is a compile error. `Optional<T>` is gone from the required fields of the update models that had it, such as `ClientTokenUpdate.Status`. Report types with one possible value, `SubscriptionResumeImmediately.EffectiveFrom` and the metrics filter `Op` are set for you.
- Request models no longer have the 52 properties Paddle sets itself and doesn't accept in a request, such as `Id`, `CreatedAt`, `UpdatedAt`, `ImportMeta` and `Proration`. Remove them from your object initializers.
- `PaddleBillingResponse<T>.Data` is non-nullable, and its constructor throws `ArgumentNullException` for `null`. A success response without data throws `PaddleBillingApiException` instead of returning `null` or an empty object.
- The empty `IApiClient` marker interface is removed. Nothing used it; client interfaces no longer inherit it.
- `IAccountClient.PatchAsync` is renamed `UpdateAsync`, like every other update method. `PatchAsync` still works but is obsolete, and will be removed in 0.4.0. A class that implements `IAccountClient` itself must add `UpdateAsync`.
- `RunExploreMetricsQueryQuery` is renamed `ExploreMetricsQuery`. It is only needed to page `RunExploreMetricsQueryAsync` past the first result.
- `ApiKeyRotationCreate.GracePeriodSeconds` is a `required int` instead of `int?`. Leaving it out is a compile error instead of an `ArgumentException`.
- `IWebhookVerifier` has two new `Verify(..., out WebhookVerificationFailure failure)` overloads. A class that implements it itself must add them.
- `IWebhookEventParser` has new byte and stream overloads: `Parse(ReadOnlySpan<byte>)`, `VerifyAndParse(ReadOnlySpan<byte>, string)`, `TryVerifyAndParse(ReadOnlySpan<byte>, ...)` and `VerifyAndParseAsync(Stream, ...)`. A class that implements it itself must add them.
- A webhook body that can't be read throws `PaddleBillingWebhookParseException`, with `EventType`, `EventId` and `RawBody`, instead of a plain `PaddleBillingException`. It derives from `PaddleBillingException`, so existing `catch` blocks still work.
- A request that gets no response from Paddle throws `PaddleBillingTransportException` instead of `HttpRequestException` or `IOException`, and a timeout throws `PaddleBillingTimeoutException` (derived from it) instead of `TaskCanceledException`. With the resilience add-on, Polly's `TimeoutRejectedException`, `BrokenCircuitException` and `RateLimiterRejectedException` map to the same two types. Each keeps the original as `InnerException`, and carries `Method` and `RequestPath`. Cancelling your own token still throws `OperationCanceledException`. Code that caught the .NET or Polly exceptions around SDK calls must catch these instead.
- `WebhookTolerance` must be at least 1 second, and a fraction of a second is rounded up. Paddle's timestamp has whole seconds, so a smaller tolerance rejected most genuine webhooks.

### Added

- `AddPaddleBillingWebhooks(...)` registers only `IWebhookVerifier` and `IWebhookEventParser`, for an app that receives webhooks but never calls the API. It needs no API key, and checks `WebhookSecret` at startup.
- Startup fails when the API key is for the other environment (a `pdl_sdbx_` key with `Live`, or a `pdl_live_` key with `Sandbox`), instead of every call failing with `403 Invalid or revoked API key`.
- `Timeout` accepts `Timeout.InfiniteTimeSpan` to turn the timeout off.
- `PaddleBillingResponse<T>.Pagination` for single-resource responses that are paged. `RunExploreMetricsQueryAsync` now shows `HasMore` and `NextCursor` instead of returning only the first page.
- A `net8.0` target in both packages. .NET 8 and 9 apps keep their `Microsoft.Extensions.*` 8.x packages instead of being moved to 10.x.
- The resilience pipeline retries the read-only previews (`pricing-preview`, `transactions/preview`, the subscription previews) and `metrics/explore` on transient failures, as it does for `GET`.
- `WebhookSecrets`, for several notification destinations that post to the same endpoint. A signature matching any of them, or `WebhookSecret`, is accepted.
- Webhook verification says why it failed: `MissingHeader`, `MalformedHeader`, `TimestampOutOfRange` or `SignatureMismatch`. Read it from `PaddleBillingWebhookVerificationException.Failure`, or from the new `IWebhookVerifier.Verify(..., out var failure)` overload.
- `RawData` on every webhook event, not only `UnknownWebhookEvent`, to read a field this SDK version does not model yet.
- `VerifyAndParseAsync(Stream, ...)` reads an ASP.NET Core `Request.Body` directly and verifies the bytes as sent. A body read into a string and back could lose a byte order mark or invalid UTF-8 and fail a genuine signature.
- Tracing: each SDK call starts an `Activity` from the `PaddleBilling.NET` source (`PaddleBillingTelemetry.SourceName`), named like `Paddle GET customers/{id}`, with `paddle.request_id`, and on failure `paddle.error_code` and `error.type`. It records nothing until something listens.
- `Subscription.TransactionId`.

### Changed

- The net10.0 and netstandard2.0 targets depend on `Microsoft.Extensions.*` and `System.Net.Http.Json` 10.0.16 instead of 10.0.0. The net8.0 target still depends on `Microsoft.Extensions.*` 8.x.

### Fixed

- Security: `System.Text.Json` is updated to 10.0.16, which fixes two high-severity advisories, [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) and [GHSA-mr7c-36pq-2g89](https://github.com/advisories/GHSA-mr7c-36pq-2g89). `net10.0` apps use the copy built into .NET, so update the .NET runtime to 10.0.16 or later.
- Calling `AddPaddleBilling(...)` twice no longer adds the SDK's HTTP handlers twice. The last call's options still win.
- The API key is sent only to the configured Paddle address. A request to another server through the SDK's `HttpClient`, such as a report download URL, no longer carries it.
- A crafted `Paddle-Signature` timestamp made webhook verification throw `OverflowException` instead of returning `false`. Anyone could trigger it without the webhook secret.
- Date-time query filters dropped fractional seconds. `UpdatedAt.After` returned the last record again, and `Before` missed records in the final second.
- On a configuration reload, `BaseAddress`, `Environment` and `Timeout` now reach new clients, like `ApiKey` and `WebhookSecret` already did.
- With resilience added, `HttpClient.Timeout` no longer cuts a retrying request short. The pipeline's `TotalRequestTimeout` applies instead.
- `ApiKeyRotationCreate.GracePeriodSeconds` is checked against the documented 0–86400 range before sending.
- `TryVerifyAndParse` is documented correctly: it returns `false` for a bad signature or timestamp, and throws when the webhook secret is missing or a signed body cannot be parsed.
- A missing webhook secret throws `InvalidOperationException` even when the `Paddle-Signature` header is also missing or malformed. Before, the bad header returned `false` and hid the configuration error.

## [0.2.0] - 2026-12-05

- Added the ApiKeys client: list and get keys, create, list and get rotations.
- Added the CheckoutStyles client: get and update inline checkout styles.
- Added typed webhooks for `api_key_rotation.created` and `api_key_rotation.updated`.
- Added `ListAllAsync` extension methods for `IApiKeysClient`: one for keys and one for the rotations of a key, to read every page as an `IAsyncEnumerable`.
- New package icon.
- The SDK now covers 133 of 145 Paddle Billing operations. Only usage billing, which is in early access, is left.

## [0.1.0] - 2026-12-04

- First release.

[Unreleased]: https://github.com/mubbashir-ahmed/PaddleBilling.NET/compare/v0.3.0...HEAD
[0.3.0]: https://github.com/mubbashir-ahmed/PaddleBilling.NET/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/mubbashir-ahmed/PaddleBilling.NET/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/mubbashir-ahmed/PaddleBilling.NET/releases/tag/v0.1.0
