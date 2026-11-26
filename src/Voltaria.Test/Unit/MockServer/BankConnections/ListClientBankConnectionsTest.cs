using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;
using Voltaria.Test.Utils;

namespace Voltaria.Test.Unit.MockServer.BankConnections;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListClientBankConnectionsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            [
              {
                "id": "id",
                "client_id": "client_id",
                "institution_id": "institution_id",
                "institution_name": "institution_name",
                "status": "active",
                "status_reason": "reauth_required",
                "features": [
                  "transactions",
                  "transactions"
                ],
                "consent_expires_at": "2024-01-15T09:30:00.000Z",
                "last_synced_at": "2024-01-15T09:30:00.000Z",
                "removal_requested_at": "2024-01-15T09:30:00.000Z",
                "removed_at": "2024-01-15T09:30:00.000Z",
                "created_at": "2024-01-15T09:30:00.000Z",
                "accounts": [
                  {
                    "id": "id",
                    "name": "name",
                    "official_name": "official_name",
                    "mask": "mask",
                    "type": "type",
                    "subtype": "subtype",
                    "currency": "currency",
                    "current_balance": "current_balance",
                    "available_balance": "available_balance",
                    "balance_updated_at": "2024-01-15T09:30:00.000Z"
                  },
                  {
                    "id": "id",
                    "name": "name",
                    "official_name": "official_name",
                    "mask": "mask",
                    "type": "type",
                    "subtype": "subtype",
                    "currency": "currency",
                    "current_balance": "current_balance",
                    "available_balance": "available_balance",
                    "balance_updated_at": "2024-01-15T09:30:00.000Z"
                  }
                ],
                "can_refresh": true,
                "missing_features": [
                  "transactions",
                  "transactions"
                ]
              },
              {
                "id": "id",
                "client_id": "client_id",
                "institution_id": "institution_id",
                "institution_name": "institution_name",
                "status": "active",
                "status_reason": "reauth_required",
                "features": [
                  "transactions",
                  "transactions"
                ],
                "consent_expires_at": "2024-01-15T09:30:00.000Z",
                "last_synced_at": "2024-01-15T09:30:00.000Z",
                "removal_requested_at": "2024-01-15T09:30:00.000Z",
                "removed_at": "2024-01-15T09:30:00.000Z",
                "created_at": "2024-01-15T09:30:00.000Z",
                "accounts": [
                  {
                    "id": "id",
                    "name": "name",
                    "official_name": "official_name",
                    "mask": "mask",
                    "type": "type",
                    "subtype": "subtype",
                    "currency": "currency",
                    "current_balance": "current_balance",
                    "available_balance": "available_balance",
                    "balance_updated_at": "2024-01-15T09:30:00.000Z"
                  },
                  {
                    "id": "id",
                    "name": "name",
                    "official_name": "official_name",
                    "mask": "mask",
                    "type": "type",
                    "subtype": "subtype",
                    "currency": "currency",
                    "current_balance": "current_balance",
                    "available_balance": "available_balance",
                    "balance_updated_at": "2024-01-15T09:30:00.000Z"
                  }
                ],
                "can_refresh": true,
                "missing_features": [
                  "transactions",
                  "transactions"
                ]
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-connections")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankConnectionsAsync(
            new ListClientBankConnectionsRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            [
              {
                "id": "bc_conn_K3mP9xQ2wL",
                "client_id": "client_01QVD7h1vv",
                "institution_id": "institution_id",
                "institution_name": "institution_name",
                "status": "active",
                "status_reason": "reauth_required",
                "features": [
                  "transactions",
                  "balance",
                  "assets"
                ],
                "consent_expires_at": "2024-01-15T09:30:00.000Z",
                "last_synced_at": "2024-01-15T09:30:00.000Z",
                "removal_requested_at": "2024-01-15T09:30:00.000Z",
                "removed_at": "2024-01-15T09:30:00.000Z",
                "created_at": "2026-10-02T10:05:00.000Z",
                "accounts": [
                  {
                    "id": "bc_acct_Pq7Rs2Tu9V",
                    "name": "Business Current Account",
                    "mask": "4007",
                    "currency": "GBP",
                    "current_balance": "12500.40"
                  }
                ],
                "can_refresh": false,
                "missing_features": [
                  "assets"
                ]
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-connections")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankConnectionsAsync(
            new ListClientBankConnectionsRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
