using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing transactions endpoints. Each method names the operation and path it sends.</summary>
public interface ITransactionsClient : IApiClient
{
    /// <summary>List transactions. <c>GET /transactions</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<TransactionIncludes>> ListAsync(ListTransactionsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a transaction. <c>POST /transactions</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<TransactionIncludes>> CreateAsync(TransactionCreate body, CreateTransactionQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a transaction. <c>GET /transactions/{transaction_id}</c>.</summary>
    /// <param name="transactionId">Paddle ID of the transaction entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="transactionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="transactionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<TransactionIncludes>> GetAsync(string transactionId, GetTransactionQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a transaction. <c>PATCH /transactions/{transaction_id}</c>.</summary>
    /// <param name="transactionId">Paddle ID of the transaction entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="transactionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="transactionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<TransactionIncludes>> UpdateAsync(string transactionId, UpdateTransaction body, UpdateTransactionQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Preview a transaction. <c>POST /transactions/preview</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<TransactionPreview>> PreviewCreateAsync(TransactionPreviewCreate body, CancellationToken cancellationToken = default);

    /// <summary>Revise customer information on a billed or completed transaction. <c>POST /transactions/{transaction_id}/revise</c>.</summary>
    /// <param name="transactionId">Paddle ID of the transaction entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="transactionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="transactionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Transaction>> ReviseAsync(string transactionId, TransactionRevise body, CancellationToken cancellationToken = default);

    /// <summary>Get a PDF invoice for a transaction. <c>GET /transactions/{transaction_id}/invoice</c>.</summary>
    /// <param name="transactionId">Paddle ID of the transaction entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="transactionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="transactionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<DownloadUrl>> GetInvoiceAsync(string transactionId, GetTransactionInvoiceQuery? query = null, CancellationToken cancellationToken = default);
}
