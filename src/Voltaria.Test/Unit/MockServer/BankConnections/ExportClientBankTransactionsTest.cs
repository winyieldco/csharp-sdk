using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;

namespace Voltaria.Test.Unit.MockServer.BankConnections;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ExportClientBankTransactionsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = "string";

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-transactions/export")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.ExportClientBankTransactionsAsync(
            new ExportClientBankTransactionsRequest { ClientId = "client_id" }
        );
        Assert.That(response, Is.EqualTo(mockResponse));
    }
}
