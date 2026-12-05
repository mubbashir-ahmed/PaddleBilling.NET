using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Serialization;
using PaddleBilling.NET.Tests.Fixtures;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

/// <summary>
/// Calls every public client method against a stub that answers with the spec's example response for the
/// matching operation. Covers request method and path, response deserialization, and enum coverage for
/// every documented operation.
/// </summary>
public class EveryOperationTests
{
    private static readonly Assembly Sdk = typeof(ApiClientBase).Assembly;

    [Fact]
    public async Task Every_client_method_calls_a_documented_operation_and_reads_its_example()
    {
        var operations = SpecFixtures.Operations.OrderBy(op => op.Placeholders).ToList();
        var covered = new HashSet<string>();
        var failures = new List<string>();

        foreach (var (clientType, method) in ClientMethods())
        {
            var name = $"{clientType.Name}.{method.Name}";
            SpecOperation? matched = null;
            var handler = new StubHttpMessageHandler().Enqueue(request =>
            {
                matched = operations.FirstOrDefault(op => op.Matches(request));
                return Respond(matched);
            });
            var client = Activator.CreateInstance(clientType, new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

            try
            {
                var task = (Task)method.Invoke(client, method.GetParameters().Select(Argument).ToArray())!;
                await task;
                RoundTrip(task);
            }
            catch (Exception ex)
            {
                var inner = ex is TargetInvocationException { InnerException: { } cause } ? cause : ex;
                failures.Add($"{name}: {inner.GetType().Name}: {inner.Message}");
                continue;
            }

            var sent = handler.Requests.Single();
            if (matched is null)
            {
                failures.Add($"{name}: {sent.Method} {sent.RequestUri!.AbsolutePath} is not a documented operation");
                continue;
            }

            foreach (var id in method.GetParameters().Where(p => p.ParameterType == typeof(string)))
            {
                if (!sent.RequestUri!.AbsolutePath.Contains(IdFor(id)))
                {
                    failures.Add($"{name}: {id.Name} is missing from {sent.RequestUri.AbsolutePath}");
                }
            }

            covered.Add(matched.OperationId);
        }

        failures.Should().BeEmpty();
        SpecFixtures.Operations.Select(op => op.ToString())
            .Where(op => !covered.Any(id => op.EndsWith($"({id})", StringComparison.Ordinal)))
            .Should().BeEmpty("every documented operation needs a client method");
    }

    private static IEnumerable<(Type Client, MethodInfo Method)> ClientMethods()
        => Sdk.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ApiClientBase).IsAssignableFrom(t))
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => typeof(Task).IsAssignableFrom(m.ReturnType))
                .Select(m => (t, m)));

    private static HttpResponseMessage Respond(SpecOperation? operation)
    {
        var status = (HttpStatusCode)(operation?.Status ?? 200);
        var body = operation?.Example ?? (status == HttpStatusCode.NoContent ? string.Empty : """{"data":null,"meta":{"request_id":"req_test"}}""");
        return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }

    private static object? Argument(ParameterInfo parameter)
    {
        var type = parameter.ParameterType;
        if (type == typeof(string))
        {
            return IdFor(parameter);
        }

        if (type == typeof(CancellationToken) || parameter.HasDefaultValue)
        {
            return parameter.HasDefaultValue ? parameter.DefaultValue : default(CancellationToken);
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>))
        {
            return Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(type.GetGenericArguments()));
        }

        if (type.IsAbstract)
        {
            return Activator.CreateInstance(Sdk.GetTypes().First(t => !t.IsAbstract && type.IsAssignableFrom(t)));
        }

        var body = Activator.CreateInstance(type);
        if (body is ApiKeyRotationCreate rotation)
        {
            rotation.GracePeriodSeconds = 3600; // required; the client rejects a rotation without it
        }

        return body;
    }

    private static string IdFor(ParameterInfo parameter) => parameter.Name + "_test";

    /// <summary>Writes the response back out. Throws if it holds an enum value the SDK did not recognize.</summary>
    private static void RoundTrip(Task task)
    {
        var result = task.GetType().GetProperty("Result")?.GetValue(task);
        var data = result?.GetType().GetProperty("Data")?.GetValue(result);
        if (data is not null)
        {
            JsonSerializer.Serialize(data, data.GetType(), PaddleBillingJsonOptions.Default);
        }
    }
}
