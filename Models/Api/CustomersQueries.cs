using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /customers</c>.</summary>
public sealed class ListCustomersQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</summary>
    public int? PerPage { get; set; }

    /// <summary>Return entities that exactly match the specified email address. Use a comma-separated list to specify multiple email addresses. Recommended for precise matching of email addresses.</summary>
    public IReadOnlyList<string>? Email { get; set; }

    /// <summary>Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</summary>
    public string? OrderBy { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<Status>? Status { get; set; }

    /// <summary>Return entities that match a search query. Searches id, name, and email fields. Use the email query parameter for precise matching of email addresses.</summary>
    public string? Search { get; set; }

    /// <summary>Set to true to skip the count query on list operations. When set, meta.pagination.estimated_total returns -1 instead of an exact count.</summary>
    public string? SkipCount { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
        builder.AddList("email", Email);
        builder.Add("order_by", OrderBy);
        builder.AddEnumList("status", Status);
        builder.Add("search", Search);
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(SkipCount)) request.Headers.TryAddWithoutValidation("Skip-Count", SkipCount);
    }
}

/// <summary>Query parameters for <c>GET /customers/{customer_id}/credit-balances</c>.</summary>
public sealed class ListCreditBalancesQuery : PaddleBillingQuery
{
    /// <summary>Return entities that match the currency code. Use a comma-separated list to specify multiple currency codes.</summary>
    public IReadOnlyList<string>? CurrencyCode { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddList("currency_code", CurrencyCode);
    }
}
