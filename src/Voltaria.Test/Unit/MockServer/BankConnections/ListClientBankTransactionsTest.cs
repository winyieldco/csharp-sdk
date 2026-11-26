using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;
using Voltaria.Test.Utils;

namespace Voltaria.Test.Unit.MockServer.BankConnections;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListClientBankTransactionsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "id": "id",
                  "connection_id": "connection_id",
                  "account_id": "account_id",
                  "amount": "amount",
                  "currency": "currency",
                  "date": "2023-01-15",
                  "authorized_date": "2023-01-15",
                  "description": "description",
                  "merchant_name": "merchant_name",
                  "category": "category",
                  "pending": true
                },
                {
                  "id": "id",
                  "connection_id": "connection_id",
                  "account_id": "account_id",
                  "amount": "amount",
                  "currency": "currency",
                  "date": "2023-01-15",
                  "authorized_date": "2023-01-15",
                  "description": "description",
                  "merchant_name": "merchant_name",
                  "category": "category",
                  "pending": true
                }
              ],
              "page": 1,
              "page_size": 1,
              "items_in_page": 1,
              "total_items": 1,
              "total_pages": 1,
              "has_next": true,
              "has_previous": true,
              "totals": [
                {
                  "currency": "currency",
                  "amount": "amount",
                  "count": 1
                },
                {
                  "currency": "currency",
                  "amount": "amount",
                  "count": 1
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-transactions")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankTransactionsAsync(
            new ListClientBankTransactionsRequest { ClientId = "client_id" }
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
                  "id": "bc_txn_Ab3Cd4Ef5G",
                  "connection_id": "bc_conn_K3mP9xQ2wL",
                  "account_id": "bc_acct_Pq7Rs2Tu9V",
                  "amount": "-42.50",
                  "currency": "currency",
                  "date": "2026-09-30",
                  "authorized_date": "2023-01-15",
                  "description": "description",
                  "merchant_name": "merchant_name",
                  "category": "category",
                  "pending": false
                }
              ],
              "page": 1,
              "page_size": 1,
              "items_in_page": 1,
              "total_items": 1,
              "total_pages": 1,
              "has_next": true,
              "has_previous": true,
              "totals": [
                {
                  "currency": "GBP",
                  "amount": "-1250.40",
                  "count": 42
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-transactions")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankTransactionsAsync(
            new ListClientBankTransactionsRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
