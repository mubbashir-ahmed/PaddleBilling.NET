using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ITransactionsClient"/>
public sealed class TransactionsClient : ApiClientBase, ITransactionsClient
{
    /// <summary>Initializes a new instance of the <see cref="TransactionsClient"/> class.</summary>
    public TransactionsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<TransactionIncludes>> ListAsync(ListTransactionsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListTransactions;
        return GetListAsync<TransactionIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<TransactionIncludes>> CreateAsync(TransactionCreate body, CreateTransactionQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateTransaction;
        return PostAsync<TransactionIncludes>(path, body, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<TransactionIncludes>> GetAsync(string transactionId, GetTransactionQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (transactionId is null) throw new ArgumentNullException(nameof(transactionId));

        var path = ApiEndpoints.GetTransaction;
        path = path.Replace("{transaction_id}", Uri.EscapeDataString(transactionId));

        return GetAsync<TransactionIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<TransactionIncludes>> UpdateAsync(string transactionId, UpdateTransaction body, UpdateTransactionQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (transactionId is null) throw new ArgumentNullException(nameof(transactionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateTransaction;
        path = path.Replace("{transaction_id}", Uri.EscapeDataString(transactionId));

        return PatchAsync<TransactionIncludes>(path, body, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<TransactionPreview>> PreviewCreateAsync(TransactionPreviewCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.PreviewTransactionCreate;
        return PostAsync<TransactionPreview>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Transaction>> ReviseAsync(string transactionId, TransactionRevise body, CancellationToken cancellationToken = default)
    {
        if (transactionId is null) throw new ArgumentNullException(nameof(transactionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.ReviseTransaction;
        path = path.Replace("{transaction_id}", Uri.EscapeDataString(transactionId));

        return PostAsync<Transaction>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<DownloadUrl>> GetInvoiceAsync(string transactionId, GetTransactionInvoiceQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (transactionId is null) throw new ArgumentNullException(nameof(transactionId));

        var path = ApiEndpoints.GetTransactionInvoice;
        path = path.Replace("{transaction_id}", Uri.EscapeDataString(transactionId));

        return GetAsync<DownloadUrl>(path, query, cancellationToken);
    }
}
