using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IProductsClient"/>
public sealed class ProductsClient : ApiClientBase, IProductsClient
{
    /// <summary>Initializes a new instance of the <see cref="ProductsClient"/> class.</summary>
    public ProductsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<ProductIncludes>> ListAsync(ListProductsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListProducts;
        return GetListAsync<ProductIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Product>> CreateAsync(ProductCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateProduct;
        return PostAsync<Product>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<ProductIncludes>> GetAsync(string productId, GetProductQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (productId is null) throw new ArgumentNullException(nameof(productId));

        var path = ApiEndpoints.GetProduct;
        path = path.Replace("{product_id}", Uri.EscapeDataString(productId));

        return GetAsync<ProductIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Product>> UpdateAsync(string productId, ProductUpdate body, CancellationToken cancellationToken = default)
    {
        if (productId is null) throw new ArgumentNullException(nameof(productId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateProduct;
        path = path.Replace("{product_id}", Uri.EscapeDataString(productId));

        return PatchAsync<Product>(path, body, null, cancellationToken);
    }
}
