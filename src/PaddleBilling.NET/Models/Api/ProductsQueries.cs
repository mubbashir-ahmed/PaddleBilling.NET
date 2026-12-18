using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /products</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: created_at, custom_data, description, id, image_url, name, status, tax_category, and updated_at.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListProductsQuery : PaddleBillingListQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<ProductInclude>? Include { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<Status>? Status { get; set; }

    /// <summary>Return entities that match the specified tax category. Use a comma-separated list to specify multiple tax categories.</summary>
    public IReadOnlyList<TaxCategory>? TaxCategory { get; set; }

    /// <summary>Return items that match the specified type.</summary>
    public CatalogType? Type { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.AddEnumList("include", Include);
        builder.AddEnumList("status", Status);
        builder.AddEnumList("tax_category", TaxCategory);
        builder.AddEnum("type", Type);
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
