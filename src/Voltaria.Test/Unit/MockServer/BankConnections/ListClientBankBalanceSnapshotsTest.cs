using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;
using Voltaria.Test.Utils;

namespace Voltaria.Test.Unit.MockServer.BankConnections;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListClientBankBalanceSnapshotsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "id": "id",
                  "account_id": "account_id",
                  "current_balance": "current_balance",
                  "available_balance": "available_balance",
                  "currency": "currency",
                  "checked_at": "2024-01-15T09:30:00.000Z"
                },
                {
                  "id": "id",
                  "account_id": "account_id",
                  "current_balance": "current_balance",
                  "available_balance": "available_balance",
                  "currency": "currency",
                  "checked_at": "2024-01-15T09:30:00.000Z"
                }
              ],
              "page": 1,
              "page_size": 1,
              "items_in_page": 1,
              "total_items": 1,
              "total_pages": 1,
              "has_next": true,
              "has_previous": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-balance-snapshots")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankBalanceSnapshotsAsync(
            new ListClientBankBalanceSnapshotsRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "id": "bc_bal_Hj6Kl7Mn8P",
                  "account_id": "bc_acct_Pq7Rs2Tu9V",
                  "current_balance": "current_balance",
                  "available_balance": "available_balance",
                  "currency": "currency",
                  "checked_at": "2026-10-02T06:00:00.000Z"
                }
              ],
              "page": 1,
              "page_size": 1,
              "items_in_page": 1,
              "total_items": 1,
              "total_pages": 1,
              "has_next": true,
              "has_previous": true
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-balance-snapshots")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankBalanceSnapshotsAsync(
            new ListClientBankBalanceSnapshotsRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
