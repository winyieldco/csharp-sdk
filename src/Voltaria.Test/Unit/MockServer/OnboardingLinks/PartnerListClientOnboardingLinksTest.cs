using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;
using Voltaria.Test.Utils;

namespace Voltaria.Test.Unit.MockServer.OnboardingLinks;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class PartnerListClientOnboardingLinksTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "items": [
                {
                  "id": "id",
                  "client_id": "client_id",
                  "person_type": "contact",
                  "person_id": "person_id",
                  "person_name": "person_name",
                  "person_first_name": "person_first_name",
                  "person_last_name": "person_last_name",
                  "person_email": "person_email",
                  "person_phone": "person_phone",
                  "status": "sent",
                  "share_method": "email",
                  "language": "language",
                  "created_via": "console",
                  "created_by_name": "created_by_name",
                  "created_at": "2024-01-15T09:30:00.000Z",
                  "expires_at": "2024-01-15T09:30:00.000Z",
                  "first_opened_at": "2024-01-15T09:30:00.000Z",
                  "completed_at": "2024-01-15T09:30:00.000Z",
                  "expired_at": "2024-01-15T09:30:00.000Z",
                  "cancelled_at": "2024-01-15T09:30:00.000Z",
                  "cancel_reason": "manual",
                  "reminders_sent_count": 1,
                  "last_reminded_at": "2024-01-15T09:30:00.000Z",
                  "steps": [
                    {
                      "id": "id",
                      "step_type": "id_verification",
                      "action": "verify_id",
                      "status": "pending",
                      "is_reconnect": true,
                      "started_at": "2024-01-15T09:30:00.000Z",
                      "completed_at": "2024-01-15T09:30:00.000Z",
                      "declined_at": "2024-01-15T09:30:00.000Z"
                    },
                    {
                      "id": "id",
                      "step_type": "id_verification",
                      "action": "verify_id",
                      "status": "pending",
                      "is_reconnect": true,
                      "started_at": "2024-01-15T09:30:00.000Z",
                      "completed_at": "2024-01-15T09:30:00.000Z",
                      "declined_at": "2024-01-15T09:30:00.000Z"
                    }
                  ],
                  "latest_activity": {
                    "id": "id",
                    "step_id": "step_id",
                    "event_type": "created",
                    "actor_type": "ops",
                    "actor_name": "actor_name",
                    "details": {
                      "details": {
                        "key": "value"
                      }
                    },
                    "created_at": "2024-01-15T09:30:00.000Z"
                  }
                },
                {
                  "id": "id",
                  "client_id": "client_id",
                  "person_type": "contact",
                  "person_id": "person_id",
                  "person_name": "person_name",
                  "person_first_name": "person_first_name",
                  "person_last_name": "person_last_name",
                  "person_email": "person_email",
                  "person_phone": "person_phone",
                  "status": "sent",
                  "share_method": "email",
                  "language": "language",
                  "created_via": "console",
                  "created_by_name": "created_by_name",
                  "created_at": "2024-01-15T09:30:00.000Z",
                  "expires_at": "2024-01-15T09:30:00.000Z",
                  "first_opened_at": "2024-01-15T09:30:00.000Z",
                  "completed_at": "2024-01-15T09:30:00.000Z",
                  "expired_at": "2024-01-15T09:30:00.000Z",
                  "cancelled_at": "2024-01-15T09:30:00.000Z",
                  "cancel_reason": "manual",
                  "reminders_sent_count": 1,
                  "last_reminded_at": "2024-01-15T09:30:00.000Z",
                  "steps": [
                    {
                      "id": "id",
                      "step_type": "id_verification",
                      "action": "verify_id",
                      "status": "pending",
                      "is_reconnect": true,
                      "started_at": "2024-01-15T09:30:00.000Z",
                      "completed_at": "2024-01-15T09:30:00.000Z",
                      "declined_at": "2024-01-15T09:30:00.000Z"
                    },
                    {
                      "id": "id",
                      "step_type": "id_verification",
                      "action": "verify_id",
                      "status": "pending",
                      "is_reconnect": true,
                      "started_at": "2024-01-15T09:30:00.000Z",
                      "completed_at": "2024-01-15T09:30:00.000Z",
                      "declined_at": "2024-01-15T09:30:00.000Z"
                    }
                  ],
                  "latest_activity": {
                    "id": "id",
                    "step_id": "step_id",
                    "event_type": "created",
                    "actor_type": "ops",
                    "actor_name": "actor_name",
                    "details": {
                      "details": {
                        "key": "value"
                      }
                    },
                    "created_at": "2024-01-15T09:30:00.000Z"
                  }
                }
              ],
              "page": 1,
              "page_size": 1,
              "items_in_page": 1,
              "total_items": 1,
              "total_pages": 1,
              "has_next": true,
              "has_previous": true,
              "counts": {
                "counts": 1
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/onboarding-links")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.OnboardingLinks.PartnerListClientOnboardingLinksAsync(
            new PartnerListClientOnboardingLinksRequest { ClientId = "client_id" }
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
                  "id": "onb_link_As2fD1gaX2",
                  "client_id": "client_As2fD1gaX2",
                  "person_type": "contact",
                  "person_id": "contact_As2fD1gaX2",
                  "person_name": "Claire Martin",
                  "person_first_name": "Claire",
                  "person_last_name": "person_last_name",
                  "person_email": "person_email",
                  "person_phone": "person_phone",
                  "status": "sent",
                  "share_method": "email",
                  "language": "en",
                  "created_via": "console",
                  "created_by_name": "created_by_name",
                  "created_at": "2026-11-20T10:00:00.000Z",
                  "expires_at": "2026-12-20T10:00:00.000Z",
                  "first_opened_at": "2024-01-15T09:30:00.000Z",
                  "completed_at": "2024-01-15T09:30:00.000Z",
                  "expired_at": "2024-01-15T09:30:00.000Z",
                  "cancelled_at": "2024-01-15T09:30:00.000Z",
                  "cancel_reason": "manual",
                  "reminders_sent_count": 1,
                  "last_reminded_at": "2024-01-15T09:30:00.000Z",
                  "steps": [
                    {
                      "id": "onb_step_As2fD1gaX2",
                      "step_type": "id_verification",
                      "action": "verify_id",
                      "status": "pending",
                      "is_reconnect": false
                    }
                  ],
                  "latest_activity": {
                    "id": "onb_evt_As2fD1gaX2",
                    "event_type": "created",
                    "actor_type": "ops",
                    "created_at": "2026-11-20T10:00:00.000Z"
                  }
                }
              ],
              "page": 1,
              "page_size": 1,
              "items_in_page": 1,
              "total_items": 1,
              "total_pages": 1,
              "has_next": true,
              "has_previous": true,
              "counts": {
                "key": 1
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/onboarding-links")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.OnboardingLinks.PartnerListClientOnboardingLinksAsync(
            new PartnerListClientOnboardingLinksRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
