using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /transactions</c>.</summary>
public sealed class ListTransactionsQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<TransactionIncludeQuery>? Include { get; set; }

    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Return entities billed at a specific time. Pass an RFC 3339 datetime string, or use [LT] (less than), [LTE] (less than or equal to), [GT] (greater than), or [GTE] (greater than or equal to) operators. For example, billed_at=2023-04-18T17:03:26 or billed_at[LT]=2023-04-18T17:03:26.</summary>
    public DateTimeFilter? BilledAt { get; set; }

    /// <summary>Return entities that match the specified collection mode.</summary>
    public CollectionMode? CollectionMode { get; set; }

    /// <summary>Return entities created at a specific time. Pass an RFC 3339 datetime string, or use [LT] (less than), [LTE] (less than or equal to), [GT] (greater than), or [GTE] (greater than or equal to) operators. For example, created_at=2023-04-18T17:03:26 or created_at[LT]=2023-04-18T17:03:26.</summary>
    public DateTimeFilter? CreatedAt { get; set; }

    /// <summary>Return entities related to the specified customer. Use a comma-separated list to specify multiple customer IDs.</summary>
    public IReadOnlyList<string>? CustomerId { get; set; }

    /// <summary>Return entities that match the invoice number. Use a comma-separated list to specify multiple invoice numbers.</summary>
    public IReadOnlyList<string>? InvoiceNumber { get; set; }

    /// <summary>Return entities related to the specified origin. Use a comma-separated list to specify multiple origins.</summary>
    public IReadOnlyList<TransactionOriginQuery>? Origin { get; set; }

    /// <summary>Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: billed_at, created_at, id, and updated_at.</summary>
    public string? OrderBy { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<TransactionStatus>? Status { get; set; }

    /// <summary>Return entities related to the specified subscription. Use a comma-separated list to specify multiple subscription IDs. Pass null to return entities that aren't related to any subscription.</summary>
    public IReadOnlyList<string>? SubscriptionId { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 30; Maximum: 30.</summary>
    public int? PerPage { get; set; }

    /// <summary>Return entities updated at a specific time. Pass an RFC 3339 datetime string, or use [LT] (less than), [LTE] (less than or equal to), [GT] (greater than), or [GTE] (greater than or equal to) operators. For example, updated_at=2023-04-18T17:03:26 or updated_at[LT]=2023-04-18T17:03:26.</summary>
    public DateTimeFilter? UpdatedAt { get; set; }

    /// <summary>Set to true to skip the count query on list operations. When set, meta.pagination.estimated_total returns -1 instead of an exact count.</summary>
    public string? SkipCount { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
        builder.AddList("id", Id);
        builder.Add("after", After);
        builder.AddDateTimeFilter("billed_at", BilledAt);
        builder.AddEnum("collection_mode", CollectionMode);
        builder.AddDateTimeFilter("created_at", CreatedAt);
        builder.AddList("customer_id", CustomerId);
        builder.AddList("invoice_number", InvoiceNumber);
        builder.AddEnumList("origin", Origin);
        builder.Add("order_by", OrderBy);
        builder.AddEnumList("status", Status);
        builder.AddList("subscription_id", SubscriptionId);
        builder.Add("per_page", PerPage);
        builder.AddDateTimeFilter("updated_at", UpdatedAt);
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(SkipCount)) request.Headers.TryAddWithoutValidation("Skip-Count", SkipCount);
    }
}

/// <summary>Query parameters for <c>POST /transactions</c>.</summary>
public sealed class CreateTransactionQuery : PaddleBillingQuery
{
    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<TransactionIncludeQuery>? Include { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
    }
}

/// <summary>Query parameters for <c>GET /transactions/{transaction_id}</c>.</summary>
public sealed class GetTransactionQuery : PaddleBillingQuery
{
    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<TransactionIncludeQuery>? Include { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
    }
}

/// <summary>Query parameters for <c>PATCH /transactions/{transaction_id}</c>.</summary>
public sealed class UpdateTransactionQuery : PaddleBillingQuery
{
    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<TransactionIncludeQuery>? Include { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
    }
}

/// <summary>Query parameters for <c>GET /transactions/{transaction_id}/invoice</c>.</summary>
public sealed class GetTransactionInvoiceQuery : PaddleBillingQuery
{
    /// <summary>Determine whether the generated URL should download the PDF as an attachment saved locally, or open it inline in the browser. Default: attachment.</summary>
    public Disposition? Disposition { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnum("disposition", Disposition);
    }
}
