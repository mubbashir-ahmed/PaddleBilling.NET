using System.Text.Json;

namespace PaddleBilling.NET.Tests.Fixtures;

/// <summary>
/// Operations and webhook payloads taken from Paddle's OpenAPI spec (github.com/PaddleHQ/paddle-openapi, v1/openapi.yaml).
/// Operations the spec doesn't include yet (API keys, inline checkout styles) and their webhooks come from the examples
/// on Paddle's API reference pages (developer.paddle.com), marked <c>"source": "docs"</c>.
/// Refresh both JSON files when Paddle changes the API.
/// </summary>
internal static class SpecFixtures
{
    public static IReadOnlyList<SpecOperation> Operations { get; } = LoadOperations();

    public static IReadOnlyDictionary<string, string> Webhooks { get; } = LoadWebhooks();

    private static JsonDocument Load(string name)
        => JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name)));

    private static IReadOnlyList<SpecOperation> LoadOperations()
    {
        using var document = Load("operations.json");
        return document.RootElement.EnumerateArray()
            .Select(op => new SpecOperation(
                op.GetProperty("operationId").GetString()!,
                op.GetProperty("method").GetString()!,
                op.GetProperty("path").GetString()!,
                op.GetProperty("status").ValueKind == JsonValueKind.Number ? op.GetProperty("status").GetInt32() : 200,
                op.GetProperty("example").ValueKind == JsonValueKind.Null ? null : op.GetProperty("example").GetRawText()))
            .ToList();
    }

    private static IReadOnlyDictionary<string, string> LoadWebhooks()
    {
        using var document = Load("webhooks.json");
        return document.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetRawText());
    }
}

internal sealed class SpecOperation
{
    private readonly string[] _segments;

    public SpecOperation(string operationId, string method, string path, int status, string? example)
    {
        OperationId = operationId;
        Method = method;
        Path = path;
        Status = status;
        Example = example;
        _segments = path.Length == 0 ? Array.Empty<string>() : path.Split('/');
    }

    public string OperationId { get; }

    public string Method { get; }

    public string Path { get; }

    public int Status { get; }

    public string? Example { get; }

    public int Placeholders => _segments.Count(s => s.StartsWith("{", StringComparison.Ordinal));

    public bool Matches(HttpRequestMessage request)
    {
        if (!string.Equals(request.Method.Method, Method, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var path = request.RequestUri!.AbsolutePath.Trim('/');
        var segments = path.Length == 0 ? Array.Empty<string>() : path.Split('/');
        return segments.Length == _segments.Length
            && segments.Zip(_segments, (actual, expected) => expected.StartsWith("{", StringComparison.Ordinal) || actual == expected).All(x => x);
    }

    public override string ToString() => $"{Method} /{Path} ({OperationId})";
}
