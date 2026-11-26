using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;
using Voltaria.Test.Utils;

namespace Voltaria.Test.Unit.MockServer.BankConnections;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListClientBankConnectionLinksTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            [
              {
                "id": "id",
                "client_id": "client_id",
                "link_type": "new",
                "status": "pending",
                "url": "url",
                "connection_id": "connection_id",
                "duplicate_connection_id": "duplicate_connection_id",
                "features": [
                  "transactions",
                  "transactions"
                ],
                "expires_at": "2024-01-15T09:30:00.000Z",
                "completed_at": "2024-01-15T09:30:00.000Z",
                "created_at": "2024-01-15T09:30:00.000Z"
              },
              {
                "id": "id",
                "client_id": "client_id",
                "link_type": "new",
                "status": "pending",
                "url": "url",
                "connection_id": "connection_id",
                "duplicate_connection_id": "duplicate_connection_id",
                "features": [
                  "transactions",
                  "transactions"
                ],
                "expires_at": "2024-01-15T09:30:00.000Z",
                "completed_at": "2024-01-15T09:30:00.000Z",
                "created_at": "2024-01-15T09:30:00.000Z"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-connections/links")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankConnectionLinksAsync(
            new ListClientBankConnectionLinksRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            [
              {
                "id": "bc_link_As2fD1gaX2",
                "client_id": "client_01QVD7h1vv",
                "link_type": "new",
                "status": "pending",
                "url": "url",
                "connection_id": "connection_id",
                "duplicate_connection_id": "duplicate_connection_id",
                "features": [
                  "transactions",
                  "balance",
                  "assets"
                ],
                "expires_at": "2026-10-09T10:00:00.000Z",
                "completed_at": "2024-01-15T09:30:00.000Z",
                "created_at": "2026-10-02T10:00:00.000Z"
              }
            ]
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-connections/links")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ListClientBankConnectionLinksAsync(
            new ListClientBankConnectionLinksRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
