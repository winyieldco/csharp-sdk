using NUnit.Framework;
using Voltaria;
using Voltaria.Test.Unit.MockServer;
using Voltaria.Test.Utils;

namespace Voltaria.Test.Unit.MockServer.BankConnections;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetClientBankInsightsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "client_id": "client_id",
              "calculated_at": "2024-01-15T09:30:00.000Z",
              "sharing": true,
              "as_of": "2023-01-15",
              "history_start": "2023-01-15",
              "history_days": 1,
              "insights_start": "2023-01-15",
              "ready": true,
              "period_start": "2023-01-15",
              "period_end": "2023-01-15",
              "currency": "eur",
              "fx_rate_date": "2023-01-15",
              "fx_rates": {
                "fx_rates": "fx_rates"
              },
              "unconverted_currencies": [
                "unconverted_currencies",
                "unconverted_currencies"
              ],
              "figures": {
                "month_count": "month_count",
                "money_in": {
                  "figure": "figure",
                  "total": "total",
                  "average_monthly": "average_monthly"
                },
                "income": {
                  "figure": "figure",
                  "total": "total",
                  "average_monthly": "average_monthly",
                  "share_of_money_in": "share_of_money_in",
                  "low_coverage": true,
                  "sources": [
                    {
                      "figure": "figure",
                      "name": "name",
                      "category": "category",
                      "average_monthly": "average_monthly",
                      "last_received": "2023-01-15",
                      "months_received": 1,
                      "months_total": 1,
                      "lowest_amount": "lowest_amount",
                      "highest_amount": "highest_amount"
                    },
                    {
                      "figure": "figure",
                      "name": "name",
                      "category": "category",
                      "average_monthly": "average_monthly",
                      "last_received": "2023-01-15",
                      "months_received": 1,
                      "months_total": 1,
                      "lowest_amount": "lowest_amount",
                      "highest_amount": "highest_amount"
                    }
                  ]
                },
                "other_money_in": {
                  "figure": "figure",
                  "total": "total",
                  "average_monthly": "average_monthly"
                },
                "outgoings": {
                  "average_monthly": "average_monthly",
                  "fixed": {
                    "figure": "figure",
                    "average_monthly": "average_monthly",
                    "categories": [
                      {
                        "figure": "figure",
                        "category": "category",
                        "average_monthly": "average_monthly"
                      },
                      {
                        "figure": "figure",
                        "category": "category",
                        "average_monthly": "average_monthly"
                      }
                    ]
                  },
                  "flexible": {
                    "figure": "figure",
                    "average_monthly": "average_monthly",
                    "categories": [
                      {
                        "figure": "figure",
                        "category": "category",
                        "average_monthly": "average_monthly"
                      },
                      {
                        "figure": "figure",
                        "category": "category",
                        "average_monthly": "average_monthly"
                      }
                    ]
                  }
                },
                "affordability": "affordability",
                "money_in_minus_out": "money_in_minus_out",
                "months": [
                  {
                    "figure": "figure",
                    "month": "month",
                    "start": "2023-01-15",
                    "end": "2023-01-15",
                    "partial": true,
                    "income": "income",
                    "fixed": "fixed",
                    "flexible": "flexible",
                    "affordability": "affordability",
                    "lowest_balance": {
                      "figure": "figure",
                      "amount": "amount",
                      "date": "2023-01-15"
                    }
                  },
                  {
                    "figure": "figure",
                    "month": "month",
                    "start": "2023-01-15",
                    "end": "2023-01-15",
                    "partial": true,
                    "income": "income",
                    "fixed": "fixed",
                    "flexible": "flexible",
                    "affordability": "affordability",
                    "lowest_balance": {
                      "figure": "figure",
                      "amount": "amount",
                      "date": "2023-01-15"
                    }
                  }
                ],
                "balance": {
                  "start": "2023-01-15",
                  "end": "2023-01-15",
                  "average": "average",
                  "lowest": {
                    "figure": "figure",
                    "amount": "amount",
                    "date": "2023-01-15"
                  },
                  "negative_days_30": {
                    "figure": "figure",
                    "count": 1
                  },
                  "negative_days_period": {
                    "figure": "figure",
                    "count": 1
                  },
                  "accounts_without_balance": [
                    "accounts_without_balance",
                    "accounts_without_balance"
                  ]
                },
                "debt": {
                  "figure": "figure",
                  "total_monthly": "total_monthly",
                  "lender_count": 1,
                  "lenders": [
                    {
                      "figure": "figure",
                      "name": "name",
                      "category": "category",
                      "average_monthly": "average_monthly",
                      "last_paid": "2023-01-15"
                    },
                    {
                      "figure": "figure",
                      "name": "name",
                      "category": "category",
                      "average_monthly": "average_monthly",
                      "last_paid": "2023-01-15"
                    }
                  ]
                },
                "risk_markers": [
                  {
                    "figure": "figure",
                    "marker": "gambling",
                    "count": 1,
                    "amount": "amount",
                    "income_share": "income_share"
                  },
                  {
                    "figure": "figure",
                    "marker": "gambling",
                    "count": 1,
                    "amount": "amount",
                    "income_share": "income_share"
                  }
                ],
                "recurring": {
                  "incoming": [
                    {
                      "figure": "figure",
                      "name": "name",
                      "frequency": "weekly",
                      "typical_amount": "typical_amount",
                      "last_date": "2023-01-15"
                    },
                    {
                      "figure": "figure",
                      "name": "name",
                      "frequency": "weekly",
                      "typical_amount": "typical_amount",
                      "last_date": "2023-01-15"
                    }
                  ],
                  "outgoing": [
                    {
                      "figure": "figure",
                      "name": "name",
                      "frequency": "weekly",
                      "typical_amount": "typical_amount",
                      "last_date": "2023-01-15"
                    },
                    {
                      "figure": "figure",
                      "name": "name",
                      "frequency": "weekly",
                      "typical_amount": "typical_amount",
                      "last_date": "2023-01-15"
                    }
                  ]
                },
                "financial_difficulty": {
                  "raised": true,
                  "conditions": [
                    {
                      "figure": "figure",
                      "condition": "returned_direct_debit",
                      "met": true
                    },
                    {
                      "figure": "figure",
                      "condition": "returned_direct_debit",
                      "met": true
                    }
                  ]
                },
                "accounts": [
                  {
                    "account_id": "account_id",
                    "institution_name": "institution_name",
                    "name": "name",
                    "mask": "mask",
                    "currency": "currency",
                    "history_start": "2023-01-15",
                    "last_synced": "2023-01-15",
                    "in_balance": true
                  },
                  {
                    "account_id": "account_id",
                    "institution_name": "institution_name",
                    "name": "name",
                    "mask": "mask",
                    "currency": "currency",
                    "history_start": "2023-01-15",
                    "last_synced": "2023-01-15",
                    "in_balance": true
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-insights")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.GetClientBankInsightsAsync(
            new GetClientBankInsightsRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "client_id": "client_66o6PEhcfI",
              "calculated_at": "2026-10-30T06:12:00.000Z",
              "sharing": true,
              "as_of": "2026-10-30",
              "history_start": "2024-11-02",
              "history_days": 728,
              "insights_start": "2024-12-02",
              "ready": true,
              "period_start": "2025-11-01",
              "period_end": "2026-10-30",
              "currency": "eur",
              "fx_rate_date": "2023-01-15",
              "fx_rates": {
                "key": "value"
              },
              "unconverted_currencies": [
                "CHF"
              ],
              "figures": {
                "month_count": "11.97",
                "money_in": {
                  "figure": "money_in",
                  "total": "44012.40",
                  "average_monthly": "3667.70"
                },
                "income": {
                  "figure": "income",
                  "total": "37070.40",
                  "average_monthly": "3089.20",
                  "share_of_money_in": "share_of_money_in",
                  "low_coverage": true,
                  "sources": [
                    {
                      "figure": "income.sources.acme_payroll",
                      "name": "ACME PAYROLL",
                      "average_monthly": "2980.00",
                      "last_received": "2026-10-30",
                      "months_received": 12,
                      "months_total": 12
                    }
                  ]
                },
                "other_money_in": {
                  "figure": "money_in",
                  "total": "44012.40",
                  "average_monthly": "3667.70"
                },
                "outgoings": {
                  "average_monthly": "2846.20",
                  "fixed": {
                    "figure": "outgoings.fixed",
                    "average_monthly": "1410.00",
                    "categories": [
                      {
                        "figure": "outgoings.fixed.rent_and_utilities",
                        "category": "rent_and_utilities",
                        "average_monthly": "1100.00"
                      }
                    ]
                  },
                  "flexible": {
                    "figure": "outgoings.fixed",
                    "average_monthly": "1410.00",
                    "categories": [
                      {
                        "figure": "outgoings.fixed.rent_and_utilities",
                        "category": "rent_and_utilities",
                        "average_monthly": "1100.00"
                      }
                    ]
                  }
                },
                "affordability": "243.00",
                "money_in_minus_out": "money_in_minus_out",
                "months": [
                  {
                    "figure": "months.2025-12",
                    "month": "2025-12",
                    "start": "2025-12-01",
                    "end": "2025-12-31",
                    "partial": false,
                    "income": "3080.80",
                    "fixed": "1410.00",
                    "flexible": "1890.00",
                    "affordability": "-219.20",
                    "lowest_balance": {
                      "figure": "balance.lowest",
                      "amount": "-120.50",
                      "date": "2026-03-12"
                    }
                  }
                ],
                "balance": {
                  "start": "2023-01-15",
                  "end": "2023-01-15",
                  "average": "average",
                  "lowest": {
                    "figure": "balance.lowest",
                    "amount": "-120.50",
                    "date": "2026-03-12"
                  },
                  "negative_days_30": {
                    "figure": "balance.negative_days_30",
                    "count": 3
                  },
                  "negative_days_period": {
                    "figure": "balance.negative_days_30",
                    "count": 3
                  },
                  "accounts_without_balance": [
                    "bc_acct_Pq7Rs2Tu9V"
                  ]
                },
                "debt": {
                  "figure": "debt",
                  "total_monthly": "720.00",
                  "lender_count": 2,
                  "lenders": [
                    {
                      "figure": "debt.lenders.barclaycard",
                      "name": "BARCLAYCARD",
                      "average_monthly": "400.00",
                      "last_paid": "2026-10-05"
                    }
                  ]
                },
                "risk_markers": [
                  {
                    "figure": "risk_markers.gambling",
                    "marker": "gambling",
                    "count": 7,
                    "amount": "210.00"
                  }
                ],
                "recurring": {
                  "incoming": [
                    {
                      "figure": "recurring.out.octopus_energy",
                      "name": "OCTOPUS ENERGY",
                      "frequency": "weekly",
                      "typical_amount": "96.40",
                      "last_date": "2026-10-12"
                    }
                  ],
                  "outgoing": [
                    {
                      "figure": "recurring.out.octopus_energy",
                      "name": "OCTOPUS ENERGY",
                      "frequency": "weekly",
                      "typical_amount": "96.40",
                      "last_date": "2026-10-12"
                    }
                  ]
                },
                "financial_difficulty": {
                  "raised": true,
                  "conditions": [
                    {
                      "figure": "financial_difficulty.returned_direct_debit",
                      "condition": "returned_direct_debit",
                      "met": true
                    }
                  ]
                },
                "accounts": [
                  {
                    "account_id": "bc_acct_Pq7Rs2Tu9V",
                    "in_balance": true
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/clients/client_id/bank-insights")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.BankConnections.GetClientBankInsightsAsync(
            new GetClientBankInsightsRequest { ClientId = "client_id" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
