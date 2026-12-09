using System.Globalization;
using System.Text;
using System.Text.Json;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>
/// Builds a Paddle query string. Keys keep square brackets so operators such as <c>created_at[GTE]</c> stay literal.
/// </summary>
public sealed class QueryStringBuilder
{
    private readonly StringBuilder _builder = new();

    /// <summary>Appends a string parameter. Null values are skipped.</summary>
    public void Add(string key, string? value)
    {
        if (value is null)
        {
            return;
        }

        Append(key, Uri.EscapeDataString(value));
    }

    /// <summary>Appends an integer parameter.</summary>
    public void Add(string key, int? value)
    {
        if (value is null)
        {
            return;
        }

        Add(key, value.Value.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Appends a boolean parameter as <c>true</c> or <c>false</c>.</summary>
    public void Add(string key, bool? value)
    {
        if (value is null)
        {
            return;
        }

        Add(key, value.Value ? "true" : "false");
    }

    /// <summary>
    /// Appends an RFC 3339 UTC timestamp. Fractional seconds are kept to the microsecond, as Paddle stores them,
    /// so a filter built from a timestamp Paddle returned matches it exactly.
    /// </summary>
    public void Add(string key, DateTimeOffset? value)
    {
        if (value is null)
        {
            return;
        }

        Add(key, value.Value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.FFFFFF'Z'", CultureInfo.InvariantCulture));
    }

    /// <summary>Appends a comma-separated list. Each item is escaped; the commas are not.</summary>
    public void AddList(string key, IEnumerable<string>? values)
    {
        if (values is null)
        {
            return;
        }

        var items = new List<string>();
        foreach (var value in values)
        {
            if (!string.IsNullOrEmpty(value))
            {
                items.Add(Uri.EscapeDataString(value));
            }
        }

        if (items.Count == 0)
        {
            return;
        }

        Append(key, string.Join(",", items));
    }

    /// <summary>Appends one enum using its Paddle wire value.</summary>
    public void AddEnum<TEnum>(string key, TEnum? value)
        where TEnum : struct, Enum
    {
        if (value is null)
        {
            return;
        }

        Add(key, EnumWire(value.Value));
    }

    /// <summary>Appends a comma-separated list of enum wire values.</summary>
    public void AddEnumList<TEnum>(string key, IEnumerable<TEnum>? values)
        where TEnum : struct, Enum
    {
        if (values is null)
        {
            return;
        }

        var items = new List<string>();
        foreach (var value in values)
        {
            items.Add(Uri.EscapeDataString(EnumWire(value)));
        }

        if (items.Count == 0)
        {
            return;
        }

        Append(key, string.Join(",", items));
    }

    /// <summary>
    /// Appends a date-time comparison. An equal value is written as <c>key</c>;
    /// the other bounds are written as <c>key[LT]</c>, <c>key[LTE]</c>, <c>key[GT]</c>, and <c>key[GTE]</c>.
    /// </summary>
    public void AddDateTimeFilter(string key, DateTimeFilter? filter)
    {
        if (filter is null)
        {
            return;
        }

        Add(key, filter.EqualTo);
        Add(key + "[LT]", filter.Before);
        Add(key + "[LTE]", filter.BeforeOrEqual);
        Add(key + "[GT]", filter.After);
        Add(key + "[GTE]", filter.AfterOrEqual);
    }

    /// <summary>The query string, including the leading <c>?</c>, or empty when nothing was added.</summary>
    public override string ToString() => _builder.ToString();

    private void Append(string key, string escapedValue)
    {
        _builder.Append(_builder.Length == 0 ? '?' : '&');
        _builder.Append(EscapeKey(key));
        _builder.Append('=');
        _builder.Append(escapedValue);
    }

    private static string EscapeKey(string key)
        => Uri.EscapeDataString(key).Replace("%5B", "[").Replace("%5D", "]");

    private static string EnumWire<TEnum>(TEnum value)
        where TEnum : struct, Enum
    {
        var json = JsonSerializer.Serialize(value, PaddleBillingJsonOptions.Default);
        if (json.Length >= 2 && json[0] == '"')
        {
            return json.Substring(1, json.Length - 2);
        }

        return json;
    }
}
