using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /products</c>.</summary>
public sealed class ListProductsQuery : PaddleBillingQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</summary>
    public int? PerPage { get; set; }

    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<ProductInclude>? Include { get; set; }

    /// <summary>Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: created_at, custom_data, description, id, image_url, name, status, tax_category, and updated_at.</summary>
    public string? OrderBy { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<StatusQuery>? Status { get; set; }

    /// <summary>Return entities that match the specified tax category. Use a comma-separated list to specify multiple tax categories.</summary>
    public IReadOnlyList<TaxCategoryQuery>? TaxCategory { get; set; }

    /// <summary>Return items that match the specified type.</summary>
    public CatalogTypeQuery? Type { get; set; }

    /// <summary>Set to true to skip the count query on list operations. When set, meta.pagination.estimated_total returns -1 instead of an exact count.</summary>
    public string? SkipCount { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
        builder.AddEnumList("include", Include);
        builder.Add("order_by", OrderBy);
        builder.AddEnumList("status", Status);
        builder.AddEnumList("tax_category", TaxCategory);
        builder.AddEnum("type", Type);
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(SkipCount)) request.Headers.TryAddWithoutValidation("Skip-Count", SkipCount);
    }
}

/// <summary>Query parameters for <c>GET /products/{product_id}</c>.</summary>
public sealed class GetProductQuery : PaddleBillingQuery
{
    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<ProductInclude>? Include { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
    }
}
