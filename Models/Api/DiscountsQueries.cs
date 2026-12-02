using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /discounts</c>.</summary>
public sealed class ListDiscountsQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</summary>
    public int? PerPage { get; set; }

    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<DiscountInclude>? Include { get; set; }

    /// <summary>Return entities that match the discount code. Use a comma-separated list to specify multiple discount codes.</summary>
    public IReadOnlyList<string>? Code { get; set; }

    /// <summary>Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: created_at and id.</summary>
    public string? OrderBy { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<DiscountStatus>? Status { get; set; }

    /// <summary>Return entities that match the specified mode.</summary>
    public DiscountMode? Mode { get; set; }

    /// <summary>Return entities related to the specified discount group. Use a comma-separated list to specify multiple discount group IDs.</summary>
    public IReadOnlyList<string>? DiscountGroupId { get; set; }

    /// <summary>Set to true to skip the count query on list operations. When set, meta.pagination.estimated_total returns -1 instead of an exact count.</summary>
    public string? SkipCount { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
        builder.AddEnumList("include", Include);
        builder.AddList("code", Code);
        builder.Add("order_by", OrderBy);
        builder.AddEnumList("status", Status);
        builder.AddEnum("mode", Mode);
        builder.AddList("discount_group_id", DiscountGroupId);
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(SkipCount)) request.Headers.TryAddWithoutValidation("Skip-Count", SkipCount);
    }
}

/// <summary>Query parameters for <c>GET /discounts/{discount_id}</c>.</summary>
public sealed class GetDiscountQuery : PaddleBillingQuery
{
    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<DiscountInclude>? Include { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
    }
}
