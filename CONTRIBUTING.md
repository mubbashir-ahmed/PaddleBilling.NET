# Contributing to PaddleBilling.NET

Thanks for helping improve this unofficial .NET SDK for the Paddle Billing API. Bug reports, docs fixes, tests and features are all welcome.

For a new feature or any public API change, please open an issue first so we can agree on the approach before you write code. Small fixes can go straight to a pull request.

The repository holds two packages:

- `PaddleBilling.NET` (`src/PaddleBilling.NET/`)
- `PaddleBilling.NET.Resilience` (`src/PaddleBilling.NET.Resilience/`)

Both target `net10.0`, `net8.0` and `netstandard2.0`.

---

## Prerequisites

- The [.NET 10 SDK](https://dotnet.microsoft.com/download). There is no `global.json`, so any 10.x SDK works.
- The .NET 8 runtime, to run the `net8.0` tests.
- Windows, to run the `net48` and `net472` tests (the .NET Framework targets). On Linux and macOS, run only the modern targets.
- Any editor that reads `.editorconfig`, such as Visual Studio, VS Code or Rider.

## Getting started

Fork the repository, clone your fork, then run:

```bash
dotnet restore PaddleBilling.NET.slnx
dotnet build PaddleBilling.NET.slnx -c Release
```

On Windows, clone to a short path (for example `C:\src\PaddleBilling.NET`). In a very long path, the .NET Framework test runs can fail because of the 260-character `MAX_PATH` limit.

---

## Running tests

The test project is `tests/PaddleBilling.NET.Tests`. It uses xUnit, FluentAssertions 6.x and NSubstitute, and targets `net10.0`, `net8.0`, `net48` and `net472`.

Every test is a fast unit test. HTTP is mocked, and no test needs a real Paddle account, API key, webhook secret or environment variable. The keys in the tests are fake values.

```bash
# All targets (Windows)
dotnet test tests/PaddleBilling.NET.Tests/PaddleBilling.NET.Tests.csproj -c Release

# One target (Linux, macOS, or a quick run)
dotnet test tests/PaddleBilling.NET.Tests/PaddleBilling.NET.Tests.csproj -c Release -f net10.0
```

FluentAssertions stays on 6.x, because 7 and later need a commercial licence. Do not upgrade it.

---

## Coding standards

- `.editorconfig` is enforced during the build (`EnforceCodeStyleInBuild`). Some rules are warnings, for example file-scoped namespaces, `using` directives outside the namespace, and no `this.` qualification.
- `TreatWarningsAsErrors` is on for both packages, so the build must be warning-free.
- Nullable reference types and implicit usings are enabled for the whole repository (`Directory.Build.props`).
- Add XML documentation to every public type and member. It becomes IntelliSense for package users.
- Add or update tests for behavior changes. Use mocked HTTP responses, and never put real API keys in tests.
- Keep changes focused: one fix or feature per pull request.
- Update the README or docs if you change behavior.

### Dependency versions

- The `net8.0` target deliberately references `Microsoft.Extensions.*` 8.x, while the other targets use 10.x. Keep it that way.
- Dependabot ignores `Microsoft.Extensions.*`, `Microsoft.Bcl.*` and `System.*` (see [`.github/dependabot.yml`](.github/dependabot.yml)), so raise those versions by hand.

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

To see what changed in Paddle's spec, and where the SDK differs from it, run the spec check. It downloads Paddle's spec, so it needs network access:

```bash
dotnet run --file tools/check-paddle-spec.cs             # report changes since tools/paddle-spec.txt, and SDK differences
dotnet run --file tools/check-paddle-spec.cs -- --save   # the same, then save the new summary to tools/paddle-spec.txt
```

It reports what is new, changed or removed in the doc since the saved summary, and where the SDK differs from it: endpoints, query parameters, webhooks, fields and enum values that are missing or extra, fields whose type or required flag differs, and request fields Paddle marks read-only. Commit the updated `tools/paddle-spec.txt` with the change that handles it.

### Adding an endpoint or resource

In these checklists, source paths are relative to `src/PaddleBilling.NET/`. Paths that start with `src/`, `tests/` or `tools/`, and `README.md`, are from the repository root.

1. `Http/ApiEndpoints.cs`: add the path, for example `"customers/{customer_id}/addresses"`.
2. `Models/Api/`: add the entity, the request model, and a `…Query` class if the endpoint takes query parameters. Mark request properties Paddle requires as `required`.
3. `Interfaces/Clients/I<Resource>Client.cs` and `Clients/<Resource>Client.cs`: add the method. Pass every id through `EscapePathSegment`.
4. For a new resource, also:
   - `Extensions/ResourceClientRegistrations.cs`: register the client.
   - `IPaddleBillingClient` and `PaddleBillingClient`: add the property.
   - `Interfaces/Clients/ListAllExtensions.cs`: add `ListAll…Async` for a list endpoint.
5. A `POST` that only calculates and changes nothing, like the previews: add its path suffix to `ReadOnlyPathSuffixes` in `src/PaddleBilling.NET.Resilience/ResilienceExtensions.cs`, so the resilience pipeline retries it.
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

## Packaging and breaking changes

- The packages follow [SemVer](https://semver.org/). Avoid breaking public API changes. If one is needed, explain why in the PR and flag it as a breaking change in the PR template.
- Describe any user-visible change in the PR description. The maintainer writes the `CHANGELOG.md` entries at release time.
- Both packages share one version, set in `Directory.Build.props`. Contributors do not change it. The maintainer bumps it at release time (see [Releasing](#releasing-maintainer)).
- To check that the packages build, pack them locally. The output goes to `artifacts/`:

  ```bash
  dotnet build PaddleBilling.NET.slnx -c Release
  dotnet pack src/PaddleBilling.NET/PaddleBilling.NET.csproj -c Release --no-build --output artifacts
  dotnet pack src/PaddleBilling.NET.Resilience/PaddleBilling.NET.Resilience.csproj -c Release --no-build --output artifacts
  ```

---

## Pull request process

1. Branch from `main` in your fork, and name the branch with a prefix for the kind of change: `feat/`, `fix/`, `refactor/`, `chore/`, `ci/` or `docs/` (for example `fix/webhook-timestamp-check`). Describe the change clearly in the commit message and PR title.
2. Fill in the [pull request template](.github/pull_request_template.md). Before you open the PR, check that:
   - `dotnet build -c Release` passes with no warnings.
   - `dotnet test -c Release` passes.
   - Tests are added or updated (mocked HTTP, no real API keys).
   - Public APIs have XML docs.
   - The README and docs are updated if needed.
3. CI (the `Publish` workflow, `build-and-test` job) builds and tests on Windows with the .NET 8 and .NET 10 SDKs. It must pass.
4. A maintainer will review and may request changes. PRs are merged by the maintainer. Releases are published by the maintainer only.

---

## Reporting bugs and requesting features

Open an issue using the [issue template](.github/issue_template.md). Include:

- SDK version and target framework (.NET 10, .NET Framework, etc.)
- A minimal code sample that reproduces the problem
- Expected vs actual behavior and any exception details

**Never include API keys or webhook signing secrets in issues.** Redact them. Use placeholders such as `pdl_sdbx_apikey_...`.

## Security issues

Do not open a public issue for security problems. Use GitHub's
[private vulnerability reporting](https://github.com/mubbashir-ahmed/PaddleBilling.NET/security/advisories/new)
instead.

---

## Releasing (maintainer)

The package version is set in one place: `<Version>` in `Directory.Build.props`. Both packages use it.

1. In a PR, bump `<Version>` in `Directory.Build.props` and add that version's entries to `CHANGELOG.md`. Merge it.
2. Create a GitHub release on that commit with the tag `v<version>`, for example `v0.3.0`.
3. The `Publish` workflow builds and tests the release, then checks that the tag matches `<Version>`. If they differ, it fails and nothing is published.
4. The `publish` job pushes both packages to NuGet.org through Trusted Publishing. It is the only job that can request a NuGet key.

To try packing without publishing, run the `Publish` workflow manually with a version. It uploads the packages as a workflow artifact.
