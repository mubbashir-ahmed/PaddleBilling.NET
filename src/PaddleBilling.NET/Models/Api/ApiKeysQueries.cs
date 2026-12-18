using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /api-keys</c>.</summary>
public sealed class ListApiKeysQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Default: 50; Maximum: 200.</summary>
    public int? PerPage { get; set; }

    /// <summary>Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, id[DESC]. Valid fields for ordering: id. Default: id[ASC].</summary>
    public string? OrderBy { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
        builder.Add("order_by", OrderBy);
    }
}

/// <summary>Query parameters for <c>GET /api-keys/{api_key_id}/rotations</c>.</summary>
public sealed class ListApiKeyRotationsQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Return only the IDs specified.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Default: 50; Maximum: 200.</summary>
    public int? PerPage { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
    }
}
