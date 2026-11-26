namespace Voltaria;

public partial interface IBankConnectionsClient
{
    /// <summary>
    /// The client's links, newest first; the url only while a link is pending. A finished link with duplicate_connection_id means the bank was already connected.
    /// </summary>
    WithRawResponseTask<IEnumerable<BankConnectionLinkResponse>> ListClientBankConnectionLinksAsync(
        ListClientBankConnectionLinksRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a link to the bank connection flow for one of your clients, valid for 7 days. Show it in your app or send it by any channel; it opens in a new tab or window. List the client's connections first, so a broken one is refreshed instead of the same bank being connected again.
    /// </summary>
    WithRawResponseTask<BankConnectionLinkResponse> CreateClientBankConnectionLinkAsync(
        CreateClientBankConnectionLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The client's connected banks with status, current balances and whether a refresh is needed, removed ones included.
    /// </summary>
    WithRawResponseTask<IEnumerable<BankConnectionPortalResponse>> ListClientBankConnectionsAsync(
        ListClientBankConnectionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a link that repairs or renews the connection, or asks for data it does not share yet. Only when the connection's can_refresh is true.
    /// </summary>
    WithRawResponseTask<BankConnectionLinkResponse> CreateClientBankConnectionRefreshLinkAsync(
        CreateClientBankConnectionRefreshLinkRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reports built from the client's bank connections, newest first.
    /// </summary>
    WithRawResponseTask<IEnumerable<BankReportPortalResponse>> ListClientBankReportsAsync(
        ListClientBankReportsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// One report with a temporary link to its PDF once it is ready.
    /// </summary>
    WithRawResponseTask<BankReportPortalResponse> GetClientBankReportAsync(
        GetClientBankReportRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Income, costs, affordability, monthly figures, balance, debt, risk markers, recurring payments and, for individuals, financial difficulty, calculated from the client's connected banks.
    /// </summary>
    WithRawResponseTask<BankInsightPortalResponse> GetClientBankInsightsAsync(
        GetClientBankInsightsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The client's transactions, with totals per currency over every match. History a reconnect sent again is left out. Search with q=(description:contains:x||merchant_name:contains:x); money in or out with amount:gt:0 or amount:lt:0.
    /// </summary>
    WithRawResponseTask<BankTransactionPageBankTransactionPortalResponse> ListClientBankTransactionsAsync(
        ListClientBankTransactionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Every transaction the filters match, as CSV. Each export is recorded for the client.
    /// </summary>
    WithRawResponseTask<string> ExportClientBankTransactionsAsync(
        ExportClientBankTransactionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The daily balance readings of the client's accounts.
    /// </summary>
    WithRawResponseTask<PaginatedResponseBankBalanceSnapshotPortalResponse> ListClientBankBalanceSnapshotsAsync(
        ListClientBankBalanceSnapshotsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
