namespace Voltaria;

public partial interface ISandboxClient
{
    /// <summary>
    /// Update an existing client's status or credit limit using their client ID.
    /// </summary>
    WithRawResponseTask<ClientResponse> UpdateClientAsync(
        ClientUpdateSandbox request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update the status of a specific loan using its unique loan ID. Moving a loan to sold, restructured or default needs its sale, restructure or default date in the same request.
    /// </summary>
    WithRawResponseTask<LoanResponseWithInstallments> UpdateLoanAsync(
        LoanUpdateSandbox request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Test a webhook subscription by ID or trigger all by event type.
    /// </summary>
    WithRawResponseTask<Dictionary<string, object?>> WebhookTestAsync(
        WebhookTestSandbox request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
