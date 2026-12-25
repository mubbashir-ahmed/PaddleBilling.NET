using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models.Common;

/// <summary>
/// <c>meta.pagination</c> from a Paddle response. Follow <see cref="NextCursor"/> while <see cref="HasMore"/> is true.
/// </summary>
public sealed class PaddleBillingPageInfo
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingPageInfo"/> class.</summary>
    [JsonConstructor]
    public PaddleBillingPageInfo(int? perPage, string? next, bool hasMore, int? estimatedTotal)
    {
        PerPage = perPage;
        Next = next;
        HasMore = hasMore;
        EstimatedTotal = estimatedTotal;
    }

    /// <summary><c>meta.pagination.per_page</c>.</summary>
    public int? PerPage { get; }

    /// <summary><c>meta.pagination.next</c>. Present even when <see cref="HasMore"/> is false.</summary>
    public string? Next { get; }

    /// <summary>
    /// The <c>after</c> cursor from <see cref="Next"/>. Set it as the query's <c>After</c> to get the next page.
    /// <c>null</c> when <see cref="Next"/> has no cursor.
    /// </summary>
    public string? NextCursor => ParseCursor(Next);

    /// <summary><c>meta.pagination.has_more</c>.</summary>
    public bool HasMore { get; }

    /// <summary><c>meta.pagination.estimated_total</c>. <c>-1</c> means the count was skipped.</summary>
    public int? EstimatedTotal { get; }

    internal static string? ParseCursor(string? next)
    {
        if (string.IsNullOrEmpty(next))
        {
            return null;
        }

        var start = next!.IndexOf('?');
        if (start < 0)
        {
            return null;
        }

        foreach (var pair in next.Substring(start + 1).Split('&'))
        {
            var separator = pair.IndexOf('=');
            if (separator > 0 && pair.Substring(0, separator) == "after")
            {
                var value = Uri.UnescapeDataString(pair.Substring(separator + 1));
                return value.Length == 0 ? null : value;
            }
        }

        return null;
    }
}
