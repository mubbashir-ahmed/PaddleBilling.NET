using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /prices</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: billing_cycle.frequency, billing_cycle.interval, id, product_id, quantity.maximum, quantity.minimum, status, tax_mode, unit_price.amount, and unit_price.currency_code.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListPricesQuery : PaddleBillingListQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Include related entities in the response.</summary>
    public IReadOnlyList<PriceListInclude>? Include { get; set; }

    /// <summary>Return entities related to the specified product. Use a comma-separated list to specify multiple product IDs.</summary>
    public IReadOnlyList<string>? ProductId { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<Status>? Status { get; set; }

    /// <summary>Determine whether returned entities are for recurring prices (true) or one-time prices (false).</summary>
    public bool? Recurring { get; set; }

    /// <summary>Return entities where the price billing cycle interval matches this value.</summary>
    public DurationInterval? BillingCycleInterval { get; set; }

    /// <summary>Return entities where the price billing cycle frequency matches this value.</summary>
    public int? BillingCycleFrequency { get; set; }

    /// <summary>Return items that match the specified type.</summary>
    public CatalogType? Type { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.AddEnumList("include", Include);
        builder.AddList("product_id", ProductId);
        builder.AddEnumList("status", Status);
        builder.Add("recurring", Recurring);
        builder.AddEnum("billing_cycle.interval", BillingCycleInterval);
        builder.Add("billing_cycle.frequency", BillingCycleFrequency);
        builder.AddEnum("type", Type);
    }
}

/// <summary>Query parameters for <c>GET /prices/{price_id}</c>.</summary>
public sealed class GetPriceQuery : PaddleBillingQuery
{
    /// <summary>Include related entities in the response.</summary>
    public IReadOnlyList<PriceInclude>? Include { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
    }
}
