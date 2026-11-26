using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;
using Voltaria.Test.Utils;

namespace Voltaria.Test.Unit.MockServer.OnboardingLinks;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class PartnerCreateClientOnboardingLinkTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "steps": [
                "id_verification",
                "id_verification"
              ]
            }
            """;

        const string mockResponse = """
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
              },
              "url": "url",
              "personal_note": "personal_note",
              "replaces_link_id": "replaces_link_id",
              "activities": [
                {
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
                },
                {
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
              ],
              "cancelled_link_id": "cancelled_link_id"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/onboarding-links")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.OnboardingLinks.PartnerCreateClientOnboardingLinkAsync(
            new OnboardingLinkCreatePayload
            {
                ClientId = "client_id",
                PersonType = null,
                PersonId = null,
                NewPerson = null,
                Steps = new List<OnboardingLinkStepTypeEnum>()
                {
                    OnboardingLinkStepTypeEnum.IdVerification,
                    OnboardingLinkStepTypeEnum.IdVerification,
                },
                ShareMethod = null,
                Language = null,
                PersonalNote = null,
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "steps": [
                "id_verification",
                "open_banking"
              ]
            }
            """;

        const string mockResponse = """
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
                  "is_reconnect": false,
                  "started_at": "2024-01-15T09:30:00.000Z",
                  "completed_at": "2024-01-15T09:30:00.000Z",
                  "declined_at": "2024-01-15T09:30:00.000Z"
                }
              ],
              "latest_activity": {
                "id": "onb_evt_As2fD1gaX2",
                "step_id": "step_id",
                "event_type": "created",
                "actor_type": "ops",
                "actor_name": "actor_name",
                "details": {
                  "key": "value"
                },
                "created_at": "2026-11-20T10:00:00.000Z"
              },
              "url": "https://portal.renofund.com/o/AbCdEfGhIjKlMnOpQrStUv",
              "personal_note": "personal_note",
              "replaces_link_id": "replaces_link_id",
              "activities": [
                {
                  "id": "onb_evt_As2fD1gaX2",
                  "step_id": "step_id",
                  "event_type": "created",
                  "actor_type": "ops",
                  "actor_name": "actor_name",
                  "details": {
                    "key": "value"
                  },
                  "created_at": "2026-11-20T10:00:00.000Z"
                }
              ],
              "cancelled_link_id": "cancelled_link_id"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/onboarding-links")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.OnboardingLinks.PartnerCreateClientOnboardingLinkAsync(
            new OnboardingLinkCreatePayload
            {
                ClientId = "client_id",
                Steps = new List<OnboardingLinkStepTypeEnum>()
                {
                    OnboardingLinkStepTypeEnum.IdVerification,
                    OnboardingLinkStepTypeEnum.OpenBanking,
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
