using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing products endpoints. Each method names the operation and path it sends.</summary>
public interface IProductsClient : IApiClient
{
    /// <summary>List products. <c>GET /products</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<ProductIncludes>> ListAsync(ListProductsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a product. <c>POST /products</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Product>> CreateAsync(ProductCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a product. <c>GET /products/{product_id}</c>.</summary>
    /// <param name="productId">Paddle ID of the product entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="productId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="productId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<ProductIncludes>> GetAsync(string productId, GetProductQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a product. <c>PATCH /products/{product_id}</c>.</summary>
    /// <param name="productId">Paddle ID of the product entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="productId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="productId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Product>> UpdateAsync(string productId, ProductUpdate body, CancellationToken cancellationToken = default);
}
