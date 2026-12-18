#:project ../src/PaddleBilling.NET/PaddleBilling.NET.csproj
#:package YamlDotNet@16.3.0
#:property PublishAot=false
#:property NoWarn=$(NoWarn);CA1822;CA1861

// Downloads Paddle's OpenAPI doc and reports:
//   1. what changed in the doc since the summary in paddle-spec.txt was saved;
//   2. where the doc and this SDK differ.
// It only reports. It never edits the SDK.
//
//   dotnet run --file tools/check-paddle-spec.cs                      report the differences
//   dotnet run --file tools/check-paddle-spec.cs -- --save            report them, then save the doc's new summary
//   dotnet run --file tools/check-paddle-spec.cs -- --spec <file>     read the doc from a file instead of downloading it
//
// Exit code: 0 = no differences, 1 = differences found, 2 = the check could not run.

using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Models.Webhooks.Events;
using PaddleBilling.NET.Serialization;
using PaddleBilling.NET.Services;
using YamlDotNet.RepresentationModel;

const string SpecUrl = "https://raw.githubusercontent.com/PaddleHQ/paddle-openapi/main/v1/openapi.yaml";

// Known differences to leave out of part 2. Copy a line from the report; a trailing * matches any ending.
string[] ignored =
[
    // Paddle documents API keys and checkout styles on its website, but not in the OpenAPI doc.
    "Endpoint GET /api-keys (ApiKeysClient.ListAsync)",
    "Endpoint GET /api-keys/sample (ApiKeysClient.GetAsync)",
    "Endpoint GET /api-keys/sample/rotations (ApiKeysClient.ListRotationsAsync)",
    "Endpoint GET /api-keys/sample/rotations/sample (ApiKeysClient.GetRotationAsync)",
    "Endpoint POST /api-keys/sample/rotations (ApiKeysClient.CreateRotationAsync)",
    "Endpoint GET /checkout-styles (CheckoutStylesClient.GetAsync)",
    "Endpoint PATCH /checkout-styles (CheckoutStylesClient.UpdateAsync)",
    "Webhook api_key_rotation.*",
];

try
{
    var save = args.Contains("--save");
    var specIndex = Array.IndexOf(args, "--spec");
    var specFile = specIndex >= 0 ? args[specIndex + 1] : null;
    var folder = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
    var summaryFile = Path.Combine(folder, "paddle-spec.txt");

    Console.WriteLine(specFile is null ? "Downloading Paddle's OpenAPI doc..." : $"Reading {specFile}...");
    var spec = Spec.Parse(specFile is null ? await DownloadAsync() : await File.ReadAllTextAsync(specFile));
    var summary = SpecSummary.Create(spec);

    var report = new Report();
    report.Title("1. Changed in Paddle's doc since the last saved summary");
    if (File.Exists(summaryFile))
    {
        SpecSummary.Compare(SpecSummary.Read(summaryFile), summary, report);
    }
    else
    {
        Console.WriteLine("No saved summary yet. Run with -- --save to create it.");
    }

    report.Title("2. Differences between Paddle's doc and the SDK");
    await new SdkComparer(spec, report, ignored).RunAsync();

    Console.WriteLine();
    Console.WriteLine(report.Count == 0 ? "No differences." : $"{report.Count} differences.");
    if (save)
    {
        SpecSummary.Write(summaryFile, summary);
        Console.WriteLine($"Saved {summaryFile}");
    }

    return report.Count == 0 ? 0 : 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"The check could not run: {ex}");
    return 2;
}

static async Task<string> DownloadAsync()
{
    using var http = new HttpClient();
    return await http.GetStringAsync(SpecUrl);
}

/// <summary>Prints differences in groups and counts them.</summary>
internal sealed class Report
{
    public int Count { get; private set; }

    public void Title(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine(new string('=', title.Length));
    }

    public void Group(string heading, IEnumerable<string> lines)
    {
        var sorted = lines.Distinct().Order(StringComparer.Ordinal).ToList();
        Console.WriteLine();
        Console.WriteLine($"{heading}: {(sorted.Count == 0 ? "none" : sorted.Count)}");
        foreach (var line in sorted)
        {
            Console.WriteLine("  " + line);
        }

        Count += sorted.Count;
    }
}

/// <summary>The parsed OpenAPI doc, and helpers to read its schemas.</summary>
internal sealed class Spec
{
    private static readonly string[] Methods = ["get", "post", "patch", "put", "delete"];

    private readonly YamlMappingNode _root;

    private Spec(YamlMappingNode root)
    {
        _root = root;
        Operations = Pairs(root, "paths")
            .SelectMany(path => Pairs(path.Value)
                .Where(method => Methods.Contains(method.Key))
                .Select(method => new Operation(method.Key.ToUpperInvariant(), path.Key, method.Value, path.Value)))
            .ToList();
        Webhooks = Pairs(root, "webhooks").ToDictionary(
            webhook => webhook.Key,
            webhook => Body(Child(webhook.Value, "post")!) ?? throw new InvalidDataException($"Webhook {webhook.Key} has no body."));
        Schemas = Pairs(Child(root, "components"), "schemas").ToList();

        if (Operations.Count == 0 || Webhooks.Count == 0 || Schemas.Count == 0)
        {
            throw new InvalidDataException("The doc has no endpoints, webhooks or models. Has its format changed?");
        }
    }

    public IReadOnlyList<Operation> Operations { get; }

    public IReadOnlyDictionary<string, YamlNode> Webhooks { get; }

    public IReadOnlyList<KeyValuePair<string, YamlNode>> Schemas { get; }

    public static Spec Parse(string yaml)
    {
        var stream = new YamlStream();
        stream.Load(new StringReader(yaml));
        return new Spec((YamlMappingNode)stream.Documents[0].RootNode);
    }

    public static YamlNode? Child(YamlNode? node, string key)
        => node is YamlMappingNode map && map.Children.TryGetValue(new YamlScalarNode(key), out var value) ? value : null;

    public static string? Text(YamlNode? node, string key) => (Child(node, key) as YamlScalarNode)?.Value;

    public static bool IsTrue(YamlNode? node, string key) => Text(node, key) == "true";

    public static IEnumerable<YamlNode> Items(YamlNode? node, string key)
        => Child(node, key) is YamlSequenceNode list ? list.Children : [];

    public static IEnumerable<KeyValuePair<string, YamlNode>> Pairs(YamlNode? node, string? key = null)
        => (key is null ? node : Child(node, key)) is YamlMappingNode map
            ? map.Children.Select(pair => KeyValuePair.Create(((YamlScalarNode)pair.Key).Value!, pair.Value))
            : [];

    /// <summary>Follows <c>$ref</c>s.</summary>
    public YamlNode Resolve(YamlNode node)
    {
        while (Text(node, "$ref") is { } reference)
        {
            YamlNode? target = _root;
            foreach (var part in reference.TrimStart('#').Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                target = Child(target, part.Replace("~1", "/").Replace("~0", "~"));
            }

            node = target ?? throw new InvalidDataException($"The doc refers to {reference}, which doesn't exist.");
        }

        return node;
    }

    /// <summary>The schemas a schema is made of, after following allOf, oneOf and anyOf. Includes itself.</summary>
    public IEnumerable<YamlNode> Parts(YamlNode schema, HashSet<YamlNode>? seen = null)
    {
        seen ??= new HashSet<YamlNode>(ReferenceEqualityComparer.Instance);
        schema = Resolve(schema);
        if (!seen.Add(schema))
        {
            yield break;
        }

        yield return schema;
        foreach (var part in new[] { "allOf", "oneOf", "anyOf" }.SelectMany(key => Items(schema, key)).SelectMany(sub => Parts(sub, seen)))
        {
            yield return part;
        }
    }

    /// <summary>Every shape a schema allows, each as its list of parts. A schema without oneOf or anyOf has one.</summary>
    public List<List<YamlNode>> Variants(YamlNode schema)
    {
        schema = Resolve(schema);
        List<List<YamlNode>> variants = [[schema]];
        var alternatives = Items(schema, "oneOf").Concat(Items(schema, "anyOf")).ToList();
        foreach (var group in Items(schema, "allOf").Select(Variants).Append(alternatives.SelectMany(Variants).ToList()).Where(group => group.Count > 0))
        {
            variants = variants.SelectMany(_ => group, (variant, parts) => variant.Concat(parts).ToList()).ToList();
        }

        return variants;
    }

    public IEnumerable<KeyValuePair<string, YamlNode>> Properties(YamlNode schema)
        => Parts(schema).SelectMany(part => Pairs(part, "properties"));

    /// <summary>The allowed values of an enum schema. Empty if it isn't one.</summary>
    public IEnumerable<string> EnumValues(YamlNode schema)
        => Parts(schema)
            .SelectMany(part => Items(part, "enum").OfType<YamlScalarNode>().Select(value => value.Value).Append(Text(part, "const")))
            .OfType<string>()
            .Where(value => value != "null");

    /// <summary>The JSON types a schema allows, without null.</summary>
    public HashSet<string> JsonTypes(YamlNode schema)
        => Parts(schema).SelectMany(OwnTypes).Where(type => type != "null").ToHashSet();

    public static IEnumerable<string> OwnTypes(YamlNode schema)
        => Text(schema, "type") is { } single ? [single] : Items(schema, "type").OfType<YamlScalarNode>().Select(type => type.Value!);

    public YamlNode? Body(YamlNode operation)
        => Child(operation, "requestBody") is { } body ? JsonSchema(body) : null;

    public IEnumerable<KeyValuePair<string, YamlNode>> Responses(YamlNode operation)
        => Pairs(operation, "responses")
            .Where(response => response.Key.StartsWith('2'))
            .Select(response => KeyValuePair.Create(response.Key, JsonSchema(response.Value)!))
            .Where(response => response.Value is not null);

    public IEnumerable<YamlNode> Parameters(Operation operation)
        => Items(operation.PathNode, "parameters").Concat(Items(operation.Node, "parameters")).Select(Resolve);

    private YamlNode? JsonSchema(YamlNode content)
        => Child(Child(Child(Resolve(content), "content"), "application/json"), "schema");
}

internal sealed record Operation(string Method, string Path, YamlNode Node, YamlNode PathNode)
{
    private readonly string[] _segments = Path.Trim('/').Split('/');

    public int Placeholders => _segments.Count(segment => segment.StartsWith('{'));

    public bool Matches(HttpRequestMessage request)
    {
        var segments = request.RequestUri!.AbsolutePath.Trim('/').Split('/');
        return request.Method.Method == Method
            && segments.Length == _segments.Length
            && segments.Zip(_segments).All(pair => pair.Second.StartsWith('{') || pair.First == pair.Second);
    }

    // Records compare and print every property. The path and method identify an operation, and the nodes are huge.
    public bool Equals(Operation? other) => ReferenceEquals(this, other);

    public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);

    public override string ToString() => $"{Method} {Path}";
}

/// <summary>The doc as sorted "key = value" lines, small enough to commit and compare with the next download.</summary>
internal static class SpecSummary
{
    private const string Value = " value ";
    private const string Values = " values = "; // in the file, a field's values share a line

    public static SortedDictionary<string, string> Create(Spec spec)
    {
        var lines = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var operation in spec.Operations)
        {
            lines[$"endpoint {operation}"] = Spec.IsTrue(operation.Node, "deprecated") ? "deprecated" : "active";
            foreach (var parameter in spec.Parameters(operation))
            {
                var key = $"parameter {operation} {Spec.Text(parameter, "in")} {Spec.Text(parameter, "name")}";
                var schema = Spec.Child(parameter, "schema");
                lines[key] = (schema is null ? "unknown" : Describe(schema)) + (Spec.IsTrue(parameter, "required") ? ", required" : "");
                AddNested(key, schema);
            }

            AddBody($"request {operation}", spec.Body(operation.Node));
            foreach (var (status, schema) in spec.Responses(operation.Node))
            {
                AddBody($"response {operation} {status}", schema);
            }
        }

        foreach (var (name, body) in spec.Webhooks)
        {
            // Webhooks repeat their whole model, so the fields are kept once for all of a model's webhooks.
            lines[$"webhook {name}"] = "";
            AddBody($"webhook {name.Split('.')[0]}.*", body);
        }

        foreach (var (name, schema) in spec.Schemas)
        {
            AddBody($"model {name}", schema);
        }

        return lines;

        void AddBody(string key, YamlNode? schema)
        {
            if (schema is not null)
            {
                Set(key, Describe(schema));
                AddNested(key, schema);
            }
        }

        void Set(string key, string value)
            => lines[key] = lines.TryGetValue(key, out var other) && !other.Split(" or ").Contains(value) ? $"{other} or {value}" : other ?? value;

        // Adds the fields and values written inside this schema. A $ref is not followed: its model has its own lines.
        void AddNested(string key, YamlNode? schema)
        {
            if (schema is null || Spec.Text(schema, "$ref") is not null)
            {
                return;
            }

            foreach (var value in Spec.Items(schema, "enum").OfType<YamlScalarNode>())
            {
                lines[key + Value + value.Value] = "";
            }

            var required = Spec.Items(schema, "required").OfType<YamlScalarNode>().Select(name => name.Value).ToHashSet();
            foreach (var (name, property) in Spec.Pairs(schema, "properties"))
            {
                var field = $"{key}.{name}";
                Set(field, Describe(property) + (required.Contains(name) ? ", required" : ""));
                AddNested(field, property);
            }

            AddNested(key + "[]", Spec.Child(schema, "items"));
            AddNested(key + "{}", Spec.Child(schema, "additionalProperties"));
            foreach (var part in Spec.Items(schema, "allOf"))
            {
                AddNested(key, part);
            }

            // Variants are kept apart, so that fields with the same name don't overwrite each other.
            var variants = Spec.Items(schema, "oneOf").Concat(Spec.Items(schema, "anyOf")).ToList();
            for (var i = 0; i < variants.Count; i++)
            {
                AddNested($"{key}({Spec.Text(variants[i], "title") ?? $"{i + 1}"})", variants[i]);
            }
        }
    }

    public static void Compare(SortedDictionary<string, string> saved, SortedDictionary<string, string> current, Report report)
    {
        report.Group("New", current.Where(line => !saved.ContainsKey(line.Key)).Select(Show));
        report.Group("Changed", current
            .Where(line => saved.TryGetValue(line.Key, out var old) && old != line.Value)
            .Select(line => $"{line.Key}: was \"{saved[line.Key]}\", now \"{line.Value}\""));
        report.Group("Removed", saved.Where(line => !current.ContainsKey(line.Key)).Select(Show));

        static string Show(KeyValuePair<string, string> line) => line.Value.Length == 0 ? line.Key : $"{line.Key} ({line.Value})";
    }

    public static SortedDictionary<string, string> Read(string file)
    {
        var lines = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in File.ReadLines(file).Where(line => line.Length > 0 && line[0] != '#'))
        {
            var values = line.IndexOf(Values, StringComparison.Ordinal);
            if (values >= 0)
            {
                foreach (var value in line[(values + Values.Length)..].Split('|'))
                {
                    lines[line[..values] + Value + value] = "";
                }

                continue;
            }

            var split = line.IndexOf(" = ", StringComparison.Ordinal);
            lines[split < 0 ? line : line[..split]] = split < 0 ? "" : line[(split + 3)..];
        }

        return lines;
    }

    public static void Write(string file, SortedDictionary<string, string> lines)
    {
        var text = new StringBuilder("# Summary of Paddle's OpenAPI doc, saved by check-paddle-spec.cs. Don't edit it by hand.\n");
        foreach (var values in lines.Keys.Where(key => key.Contains(Value)).GroupBy(key => key[..key.IndexOf(Value, StringComparison.Ordinal)]))
        {
            text.Append(values.Key).Append(Values).AppendJoin('|', values.Select(key => key[(values.Key.Length + Value.Length)..])).Append('\n');
        }

        foreach (var (key, value) in lines.Where(line => !line.Key.Contains(Value)))
        {
            text.Append(key).Append(value.Length == 0 ? "" : " = ").Append(value).Append('\n');
        }

        File.WriteAllText(file, text.ToString());
    }

    private static string Describe(YamlNode schema)
    {
        var flags = new[] { "readOnly", "x-external-readOnly", "deprecated" }.Where(flag => Spec.IsTrue(schema, flag));
        return string.Join(", ", flags.Prepend(DescribeType(schema)));
    }

    private static string DescribeType(YamlNode schema)
    {
        if (Spec.Text(schema, "$ref") is { } reference)
        {
            return reference[(reference.LastIndexOf('/') + 1)..];
        }

        foreach (var (keyword, joiner) in new[] { ("allOf", " & "), ("oneOf", " | "), ("anyOf", " | ") })
        {
            var parts = Spec.Items(schema, keyword).Select(DescribeType).Where(part => part.Length > 0).ToList();
            if (parts.Count > 0)
            {
                return string.Join(joiner, parts);
            }
        }

        var type = string.Join(" | ", Spec.OwnTypes(schema));
        if (Spec.Child(schema, "items") is { } items)
        {
            type += $" of {DescribeType(items)}";
        }

        var limits = new[] { "format", "const", "pattern", "default", "minimum", "maximum", "minLength", "maxLength", "minItems", "maxItems" }
            .Where(limit => Spec.Text(schema, limit) is not null)
            .Select(limit => $", {limit} {Spec.Text(schema, limit)!.ReplaceLineEndings(" ")}");
        return type + string.Concat(limits);
    }
}

/// <summary>Compares the doc with the SDK's client methods, models, enums and webhooks.</summary>
internal sealed class SdkComparer(Spec spec, Report report, string[] ignored)
{
    private static readonly Assembly Sdk = typeof(ApiClientBase).Assembly;
    private static readonly JsonSerializerOptions Json = new(PaddleBillingJsonOptions.Default) { TypeInfoResolver = new DefaultJsonTypeInfoResolver() };

    // What the doc says about each SDK type, gathered from every place the type is used.
    private readonly Dictionary<Type, HashSet<string>> _docFields = [];
    private readonly Dictionary<Type, HashSet<string>> _readOnlyFields = [];
    private readonly Dictionary<Type, HashSet<string>> _requiredFields = [];
    private readonly HashSet<Type> _responseModels = [];
    private readonly Dictionary<Type, HashSet<string>> _docValues = [];
    private readonly HashSet<(YamlNode, Type, bool)> _visited = new(new VisitedComparer());
    private readonly List<string> _missing = [];
    private readonly List<string> _different = [];
    private readonly List<string> _extra = [];
    private readonly List<string> _readOnly = [];
    private bool _inRequest;

    public async Task RunAsync()
    {
        await CompareOperationsAsync();
        CompareWebhooks();
        CompareFields();
        CompareEnums();

        report.Group("In Paddle's doc, missing from the SDK", _missing.Where(NotIgnored));
        report.Group("Different", _different.Where(NotIgnored));
        report.Group("In the SDK, not in Paddle's doc", _extra.Where(NotIgnored));
        report.Group("In an SDK request model, but read-only in Paddle's doc", _readOnly.Where(NotIgnored));
    }

    private bool NotIgnored(string line)
        => !ignored.Any(entry => entry.EndsWith('*') ? line.StartsWith(entry[..^1], StringComparison.Ordinal) : line == entry);

    private async Task CompareOperationsAsync()
    {
        var operations = spec.Operations.OrderBy(operation => operation.Placeholders).ToList();
        var covered = new HashSet<Operation>();
        var methods = Sdk.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && typeof(ApiClientBase).IsAssignableFrom(type))
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(method => typeof(Task).IsAssignableFrom(method.ReturnType));

        foreach (var method in methods)
        {
            // Call the method with sample arguments, and catch the request before it is sent.
            var name = $"{method.DeclaringType!.Name}.{method.Name}";
            using var handler = new CapturingHandler();
            using var http = new HttpClient(handler) { BaseAddress = new Uri("https://localhost/") };
            try
            {
                await (Task)method.Invoke(Activator.CreateInstance(method.DeclaringType, http), method.GetParameters().Select(Argument).ToArray())!;
            }
            catch (Exception) when (handler.Request is not null)
            {
                // Only the request matters. The empty response can't be read as every response type.
            }

            var request = handler.Request ?? throw new InvalidOperationException($"{name} sent no request.");
            var operation = operations.FirstOrDefault(candidate => candidate.Matches(request));
            if (operation is null)
            {
                _extra.Add($"Endpoint {request.Method.Method} {request.RequestUri!.AbsolutePath} ({name})");
                continue;
            }

            covered.Add(operation);
            CompareQuery(operation, request);
            if (spec.Body(operation.Node) is { } schema)
            {
                if (method.GetParameters().FirstOrDefault(IsBody) is { } body)
                {
                    _inRequest = true;
                    Walk(schema, body.ParameterType);
                    _inRequest = false;
                }
                else
                {
                    _missing.Add($"Request body {operation} ({name})");
                }
            }

            if (ResponseType(method.ReturnType) is { } responseType)
            {
                foreach (var (_, response) in spec.Responses(operation.Node))
                {
                    WalkData(response, responseType);
                }
            }
        }

        _missing.AddRange(operations.Except(covered).Select(operation => $"Endpoint {operation}"));
    }

    private void CompareQuery(Operation operation, HttpRequestMessage request)
    {
        var sent = request.RequestUri!.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => Uri.UnescapeDataString(pair.Split('=')[0]).Split('[')[0])
            .ToHashSet();
        var documented = spec.Parameters(operation)
            .Where(parameter => Spec.Text(parameter, "in") == "query")
            .Select(parameter => Spec.Text(parameter, "name")!.Split('[')[0])
            .ToHashSet();
        _missing.AddRange(documented.Except(sent).Select(name => $"Query {operation} {name}"));
        _extra.AddRange(sent.Except(documented).Select(name => $"Query {operation} {name}"));
    }

    private void CompareWebhooks()
    {
        var names = typeof(WebhookEventNames).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => (string)field.GetValue(null)!)
            .ToHashSet();
        _missing.AddRange(spec.Webhooks.Keys.Except(names).Select(name => $"Webhook {name}"));
        _extra.AddRange(names.Except(spec.Webhooks.Keys).Select(name => $"Webhook {name}"));

        var parser = new WebhookEventParser(new NoVerifier());
        foreach (var (name, body) in spec.Webhooks.Where(webhook => names.Contains(webhook.Key)))
        {
            var webhook = parser.Parse($$"""{"event_id":"evt_1","event_type":"{{name}}","occurred_at":"2024-01-01T00:00:00Z","data":null}""");
            if (webhook.GetType().GetProperty("Data") is { } data)
            {
                WalkData(body, data.PropertyType);
            }
            else
            {
                _missing.Add($"Webhook {name} (it parses as {webhook.GetType().Name})");
            }
        }
    }

    /// <summary>Compares the <c>data</c> field of a response or webhook with an SDK type.</summary>
    private void WalkData(YamlNode envelope, Type type)
    {
        foreach (var (_, data) in spec.Properties(envelope).Where(property => property.Key == "data"))
        {
            Walk(data, type);
        }
    }

    /// <summary>Records what a schema says about an SDK type, then does the same for the type's properties.</summary>
    private void Walk(YamlNode schema, Type type)
    {
        type = Unwrap(type);
        if (type.IsEnum)
        {
            Add(_docValues, type).UnionWith(spec.EnumValues(schema));
        }
        else if (ElementType(type) is { } element)
        {
            foreach (var part in spec.Parts(schema).Where(part => _visited.Add((part, type, _inRequest))))
            {
                foreach (var child in new[] { Spec.Child(part, "items"), Spec.Child(part, "additionalProperties") }.OfType<YamlMappingNode>())
                {
                    Walk(child, element);
                }
            }
        }
        else if (Models(type) is { Count: > 1 } models)
        {
            // A base type: compare each shape in the doc with the derived type that looks most like it.
            foreach (var variant in spec.Variants(schema).Where(variant => Fields(variant).Any()))
            {
                WalkModel(variant, models.MaxBy(model => Similarity(variant, model))!);
            }
        }
        else if (Models(type) is [var model])
        {
            WalkModel(spec.Parts(schema), model);
        }
    }

    private void WalkModel(IEnumerable<YamlNode> parts, Type model)
    {
        var fields = SdkFields(model);
        if (!_inRequest)
        {
            _responseModels.Add(model);
        }

        foreach (var part in parts.Where(part => _visited.Add((part, model, _inRequest))))
        {
            if (_inRequest)
            {
                Add(_requiredFields, model).UnionWith(Spec.Items(part, "required").OfType<YamlScalarNode>().Select(name => name.Value!)
                    .Where(name => Spec.Child(Spec.Child(part, "properties"), name) is { } property
                        && !Spec.IsTrue(property, "readOnly") && !Spec.IsTrue(property, "x-external-readOnly")));
            }

            foreach (var (name, property) in Spec.Pairs(part, "properties").Where(property => fields.ContainsKey(property.Key) || !MustBeNull(property.Value)))
            {
                // In a request, the doc still lists the fields that only Paddle can set.
                var readOnly = _inRequest && (Spec.IsTrue(property, "readOnly") || Spec.IsTrue(property, "x-external-readOnly"));
                Add(readOnly ? _readOnlyFields : _docFields, model).Add(name);
                if (fields.TryGetValue(name, out var type))
                {
                    CompareType($"Field {model.Name}.{name}", property, Unwrap(type));
                    Walk(property, type);
                }
            }
        }
    }

    private static IEnumerable<KeyValuePair<string, YamlNode>> Fields(IEnumerable<YamlNode> parts)
        => parts.SelectMany(part => Spec.Pairs(part, "properties"))
            .Where(property => !MustBeNull(property.Value));

    /// <summary>Whether a field accepts only null. The doc uses this to rule out the fields of another shape.</summary>
    private static bool MustBeNull(YamlNode schema) => Spec.OwnTypes(schema).SequenceEqual(["null"]);

    /// <summary>How alike a shape in the doc and an SDK model are, from 0 to 1, by field names and enum values.</summary>
    private double Similarity(List<YamlNode> variant, Type model)
    {
        var documented = DocShape(variant).ToHashSet();
        var fields = SdkShape(model).ToHashSet();
        return (double)documented.Intersect(fields).Count() / documented.Union(fields).Count();
    }

    // Both look one level into nested fields, where some shapes have their only difference.
    private IEnumerable<string> DocShape(IEnumerable<YamlNode> parts, string prefix = "")
        => Fields(parts).SelectMany(field => spec.EnumValues(field.Value).Select(value => $"{prefix}{field.Key}={value}")
            .Append(prefix + field.Key)
            .Concat(prefix.Length > 0 ? [] : DocShape(spec.Parts(field.Value), field.Key + ".")));

    private static IEnumerable<string> SdkShape(Type model, string prefix = "")
        => SdkFields(model).SelectMany(field => EnumValues(Unwrap(field.Value)).Select(value => $"{prefix}{field.Key}={value}")
            .Append(prefix + field.Key)
            .Concat(prefix.Length > 0 ? [] : Models(Unwrap(field.Value)).SelectMany(nested => SdkShape(nested, field.Key + "."))));

    private void CompareType(string field, YamlNode schema, Type type)
    {
        string[] accepted = type switch
        {
            _ when type == typeof(JsonElement) || type == typeof(object) => [],
            _ when type == typeof(bool) => ["boolean"],
            _ when type == typeof(int) || type == typeof(long) => ["integer"],
            _ when type == typeof(decimal) || type == typeof(double) => ["number", "integer"],
            _ when type == typeof(string) || type.IsEnum || type.Namespace == "System" => ["string"],
            _ when ElementType(type) is not null => [IsDictionary(type) ? "object" : "array"],
            _ when Models(type).Count == 0 => [], // a model with its own JSON converter
            _ => ["object"],
        };

        var documented = spec.JsonTypes(schema);
        if (accepted.Length > 0 && documented.Count > 0 && !documented.Overlaps(accepted))
        {
            _different.Add($"{field}: Paddle's doc says {string.Join(" or ", documented)}, the SDK has {type.Name}");
        }
    }

    private void CompareFields()
    {
        foreach (var (type, documented) in _docFields)
        {
            var fields = SdkFields(type).Keys;
            _missing.AddRange(documented.Except(fields).Select(field => $"Field {type.Name}.{field}"));
            var readOnly = _readOnlyFields.GetValueOrDefault(type, []).Except(documented).ToList();
            _readOnly.AddRange(fields.Intersect(readOnly).Select(field => $"Field {type.Name}.{field}"));
            _extra.AddRange(fields.Except(documented).Except(readOnly).Select(field => $"Field {type.Name}.{field}"));
        }

        // Only for models used just in requests: a required field in a response model would fail the whole response if Paddle left it out.
        foreach (var (type, documented) in _requiredFields.Where(entry => !_responseModels.Contains(entry.Key)))
        {
            var required = Json.GetTypeInfo(type).Properties
                .Where(property => property.AttributeProvider is PropertyInfo member
                    && (IsRequired(member) || (property.PropertyType.IsValueType && Nullable.GetUnderlyingType(property.PropertyType) is null)))
                .Select(property => property.Name)
                .ToHashSet();
            _different.AddRange(documented.Except(required).Select(field => $"Field {type.Name}.{field}: required in Paddle's doc, optional in the SDK"));
            _different.AddRange(required.Intersect(_docFields.GetValueOrDefault(type, [])).Except(documented)
                .Select(field => $"Field {type.Name}.{field}: optional in Paddle's doc, required in the SDK"));
        }
    }

    private void CompareEnums()
    {
        // No values means the doc has plain text there, so there is nothing to compare.
        foreach (var (type, documented) in _docValues.Where(entry => entry.Value.Count > 0))
        {
            var values = EnumValues(type);
            _missing.AddRange(documented.Except(values).Select(value => $"Enum {type.Name}: {value}"));
            _extra.AddRange(values.Except(documented).Select(value => $"Enum {type.Name}: {value}"));
        }
    }

    /// <summary>The models a type can hold: itself, or for a base type, the types derived from it.</summary>
    private static List<Type> Models(Type type)
        => type.Assembly != Sdk ? [] : Sdk.GetTypes()
            .Where(model => type.IsAssignableFrom(model) && !model.IsAbstract && !model.Name.StartsWith("Unknown", StringComparison.Ordinal))
            .Where(model => Json.GetTypeInfo(model).Kind == JsonTypeInfoKind.Object)
            .ToList();

    /// <summary>A model's JSON fields and their types.</summary>
    private static Dictionary<string, Type> SdkFields(Type model)
        => Json.GetTypeInfo(model).Properties
            .Where(property => property.Get is not null && !property.IsExtensionData)
            .ToDictionary(property => property.Name, property => property.PropertyType);

    private static List<string> EnumValues(Type type)
        => !type.IsEnum ? [] : type.GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.Name != "Unrecognized")
            .Select(field => field.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name ?? field.Name)
            .ToList();

    private static Type Unwrap(Type type)
        => Nullable.GetUnderlyingType(type) is { } nullable ? Unwrap(nullable)
            : type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Optional<>) ? Unwrap(type.GetGenericArguments()[0])
            : type;

    /// <summary>The type of a list's items or a dictionary's values. Null for anything else.</summary>
    private static Type? ElementType(Type type)
        => type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type) ? type.GetGenericArguments()[^1] : null;

    private static bool IsDictionary(Type type) => type.GetGenericArguments().Length == 2;

    private static Type? ResponseType(Type task)
    {
        if (!task.IsGenericType || task.GetGenericArguments()[0] is not { IsGenericType: true } response)
        {
            return null;
        }

        var data = response.GetGenericArguments()[0];
        return response.GetGenericTypeDefinition() == typeof(PaddleBillingListResponse<>) ? typeof(IReadOnlyList<>).MakeGenericType(data) : data;
    }

    private static bool IsBody(ParameterInfo parameter)
        => parameter.ParameterType != typeof(string)
            && parameter.ParameterType != typeof(CancellationToken)
            && !typeof(PaddleBillingQuery).IsAssignableFrom(parameter.ParameterType);

    private static object Argument(ParameterInfo parameter)
    {
        var value = Sample(parameter.ParameterType);
        if (value is PaddleBillingQuery)
        {
            // Set every filter, so each one shows up in the request's query string.
            foreach (var property in value.GetType().GetProperties().Where(property => property.CanWrite))
            {
                property.SetValue(value, Sample(property.PropertyType));
            }
        }

        // The client rejects an API key rotation without this.
        value.GetType().GetProperty("GracePeriodSeconds")?.SetValue(value, 3600);
        return value;
    }

    private static object Sample(Type type)
    {
        type = Unwrap(type);
        if (type == typeof(string))
        {
            return "sample";
        }

        if (type == typeof(bool))
        {
            return true;
        }

        if (type == typeof(int))
        {
            return 1;
        }

        if (type.IsValueType && !type.IsEnum)
        {
            return Activator.CreateInstance(type)!;
        }

        if (type.IsEnum)
        {
            return Enum.GetValues(type).GetValue(1)!; // 0 is Unrecognized, which can't be sent
        }

        if (type == typeof(DateTimeFilter))
        {
            return new DateTimeFilter { EqualTo = DateTimeOffset.UnixEpoch };
        }

        if (ElementType(type) is { } element)
        {
            if (IsDictionary(type))
            {
                return Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(type.GetGenericArguments()))!;
            }

            var list = Array.CreateInstance(element, 1);
            list.SetValue(Sample(element), 0);
            return list;
        }

        var model = Activator.CreateInstance(type.IsAbstract ? Sdk.GetTypes().First(candidate => !candidate.IsAbstract && type.IsAssignableFrom(candidate)) : type)!;
        foreach (var property in model.GetType().GetProperties().Where(IsRequired))
        {
            property.SetValue(model, Sample(property.PropertyType)); // the client can't send a required enum left as Unrecognized
        }

        return model;
    }

    private static bool IsRequired(PropertyInfo property)
        => property.CustomAttributes.Any(attribute => attribute.AttributeType.Name == "RequiredMemberAttribute");

    private static HashSet<string> Add(Dictionary<Type, HashSet<string>> map, Type type)
    {
        if (!map.TryGetValue(type, out var set))
        {
            map[type] = set = [];
        }

        return set;
    }

    /// <summary>Compares YAML nodes by reference: comparing them by value would walk whole schemas.</summary>
    private sealed class VisitedComparer : IEqualityComparer<(YamlNode Node, Type Type, bool InRequest)>
    {
        public bool Equals((YamlNode Node, Type Type, bool InRequest) x, (YamlNode Node, Type Type, bool InRequest) y) => ReferenceEquals(x.Node, y.Node) && x.Type == y.Type && x.InRequest == y.InRequest;

        public int GetHashCode([DisallowNull] (YamlNode Node, Type Type, bool InRequest) value) => HashCode.Combine(RuntimeHelpers.GetHashCode(value.Node), value.Type, value.InRequest);
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            const string Body = """{"data":null,"meta":{"request_id":"req_1"}}""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Body, Encoding.UTF8, "application/json") });
        }
    }

    private sealed class NoVerifier : IWebhookVerifier
    {
        public bool Verify(string rawBody, string signatureHeader) => true;

        public bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader) => true;

        public bool Verify(string rawBody, string signatureHeader, out PaddleBilling.NET.Models.Webhooks.WebhookVerificationFailure failure)
        {
            failure = default;
            return true;
        }

        public bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader, out PaddleBilling.NET.Models.Webhooks.WebhookVerificationFailure failure)
        {
            failure = default;
            return true;
        }
    }
}
