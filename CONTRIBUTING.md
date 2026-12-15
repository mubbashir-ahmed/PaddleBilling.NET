# Contributing to PaddleBilling.NET

Thanks for helping improve this unofficial .NET SDK for the Paddle Billing API.

---

## Development setup

- Install the [.NET 10 SDK](https://dotnet.microsoft.com/download), and the .NET 8 runtime to run the net8.0 tests.
- Clone your fork and run:

  ```bash
  dotnet restore
  dotnet build -c Release
  dotnet test -c Release
  ```

- The test project also targets .NET Framework (net472 and net48), which only runs on Windows.
  On Linux/macOS, run only the modern target:

  ```bash
  dotnet test -c Release -f net10.0
  ```

---

## Guidelines

- Keep changes focused: one fix or feature per pull request.
- Warnings are treated as errors, so the build must be warning-free.
- Add XML documentation to public types and members.
- Add or update tests for behavior changes. Never put real API keys in tests; use mocked HTTP responses.
- Follow the existing code style (`.editorconfig` is enforced during build).
- Avoid breaking public API changes. If one is needed, explain why in the PR.
- Update the README or docs if you change behavior.

---

## Keeping up with the Paddle API

Models and clients are maintained by hand against [Paddle's OpenAPI spec](https://github.com/PaddleHQ/paddle-openapi/blob/main/v1/openapi.yaml).
`tests/PaddleBilling.NET.Tests/Fixtures` holds every operation, request body and webhook example from that spec:

- `operations.json`: method, path, status, and example response for each operation. `EveryOperationTests` calls every client method against these and fails if an operation has no client method, a method calls an undocumented path, or an example doesn't deserialize.
- `requests.json`: the top-level fields of each request body. `EveryOperationTests` fails if a request model is missing a field, or has one that isn't in the spec or is read-only.
- `webhooks.json`: an example payload for each webhook event. `WebhookExampleTests` fails if an event doesn't parse into a typed event.

Paddle's spec can lag its online API reference. Operations that are only in the online reference (API keys, inline checkout styles) were added from the examples on their reference pages and are marked `"source": "docs"` in the fixtures.

When Paddle changes the API, refresh all three files, run the tests, and add or update models until they pass.

Enums use `PaddleBillingEnumConverter`, so every enum needs an `Unrecognized = 0` member and `[JsonStringEnumMemberName]` on each value.

To see what changed in Paddle's spec, and where the SDK differs from it, run the spec check:

```bash
dotnet run --file tools/check-paddle-spec.cs             # report changes since tools/paddle-spec.txt, and SDK differences
dotnet run --file tools/check-paddle-spec.cs -- --save   # the same, then save the new summary to tools/paddle-spec.txt
```

It reports what is new, changed or removed in the doc since the saved summary, and where the SDK differs from it: endpoints, query parameters, webhooks, fields and enum values that are missing or extra, fields whose type or required flag differs, and request fields Paddle marks read-only. Commit the updated `tools/paddle-spec.txt` with the change that handles it.

### Adding an endpoint or resource

1. `Http/ApiEndpoints.cs`: add the path, for example `"customers/{customer_id}/addresses"`.
2. `Models/Api/`: add the entity, the request model, and a `…Query` class if the endpoint takes query parameters. Mark request properties Paddle requires as `required`.
3. `Interfaces/Clients/I<Resource>Client.cs` and `Clients/<Resource>Client.cs`: add the method. Pass every id through `EscapePathSegment`.
4. For a new resource, also:
   - `Extensions/ResourceClientRegistrations.cs`: register the client.
   - `IPaddleBillingClient` and `PaddleBillingClient`: add the property.
   - `Interfaces/Clients/ListAllExtensions.cs`: add `ListAll…Async` for a list endpoint.
5. A `POST` that only calculates and changes nothing, like the previews: add its path suffix to `ReadOnlyPathSuffixes` in `PaddleBilling.NET.Resilience/ResilienceExtensions.cs`, so the resilience pipeline retries it.
6. Add the operation and its request body to `operations.json` and `requests.json`, then run the tests and the spec check.
7. `README.md`: update the "Supported resources" table.

### Adding a webhook event

1. `Models/Webhooks/Events/WebhookEventNames.cs`: add the constant.
2. `Models/Webhooks/Events/WebhookEvents.cs`: add the event record.
3. `Services/WebhookEventParser.Events.cs`: add the case to the switch.
4. Add the value to the event-type enums: `EventTypeName`, `NotificationSettingCreateSubscribedEventsItem`, `NotificationSettingUpdateSubscribedEventsItem` and `SimulationTypeEventsItem`.
5. Add an example payload to `webhooks.json`, and update the event count in the README's webhook section.

### Adding a field

Add the property to the model. In a request model, make it `required` if Paddle requires it, and leave out fields Paddle marks read-only. Then run the spec check: it reports anything still missing or mismatched.

---

## Reporting bugs

Open an issue with:
- SDK version and target framework (.NET 10, .NET Framework, etc.)
- A minimal code sample that reproduces the problem
- Expected vs actual behavior and any exception details

**Never include API keys or webhook signing secrets in issues.** Redact them.

---

## Security issues

Do not open a public issue for security problems. Use GitHub's
[private vulnerability reporting](https://github.com/mubbashir-ahmed/PaddleBilling.NET/security/advisories/new)
instead.

---

## Pull request process

1. CI must pass on your PR.
2. A maintainer will review and may request changes.
3. PRs are merged by the maintainer. Releases are published by the maintainer only.

## Releasing (maintainer)

The package version is set in one place: `<Version>` in `Directory.Build.props`. Both packages use it.

1. In a PR, bump `<Version>` in `Directory.Build.props` and move the `CHANGELOG.md` entries under that version. Merge it.
2. Create a GitHub release on that commit with the tag `v<version>`, for example `v0.3.0`.
3. The `Publish` workflow builds and tests the release, then checks that the tag matches `<Version>`. If they differ, it fails and nothing is published.
4. The `publish` job pushes both packages to NuGet.org through Trusted Publishing. It is the only job that can request a NuGet key.

To try packing without publishing, run the `Publish` workflow manually with a version. It uploads the packages as a workflow artifact.
