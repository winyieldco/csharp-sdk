using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightFigures : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Months the period covers; the divisor for monthly averages.
    /// </summary>
    [JsonPropertyName("month_count")]
    public required string MonthCount { get; set; }

    /// <summary>
    /// Money in on current and savings accounts, without transfers between the client's accounts.
    /// </summary>
    [JsonPropertyName("money_in")]
    public BankInsightMoneyIn? MoneyIn { get; set; }

    /// <summary>
    /// Income.
    /// </summary>
    [JsonPropertyName("income")]
    public required BankInsightIncome Income { get; set; }

    /// <summary>
    /// Money in that is not income.
    /// </summary>
    [JsonPropertyName("other_money_in")]
    public BankInsightMoneyIn? OtherMoneyIn { get; set; }

    /// <summary>
    /// Fixed and flexible costs.
    /// </summary>
    [JsonPropertyName("outgoings")]
    public required BankInsightOutgoings Outgoings { get; set; }

    /// <summary>
    /// Average monthly income minus fixed and flexible costs.
    /// </summary>
    [JsonPropertyName("affordability")]
    public required string Affordability { get; set; }

    /// <summary>
    /// Average monthly money in minus money out.
    /// </summary>
    [JsonPropertyName("money_in_minus_out")]
    public string? MoneyInMinusOut { get; set; }

    /// <summary>
    /// Each month of the period.
    /// </summary>
    [JsonPropertyName("months")]
    public IEnumerable<BankInsightMonth> Months { get; set; } = new List<BankInsightMonth>();

    /// <summary>
    /// Total balance figures.
    /// </summary>
    [JsonPropertyName("balance")]
    public required BankInsightBalance Balance { get; set; }

    /// <summary>
    /// Existing debt.
    /// </summary>
    [JsonPropertyName("debt")]
    public required BankInsightDebt Debt { get; set; }

    /// <summary>
    /// All six markers.
    /// </summary>
    [JsonPropertyName("risk_markers")]
    public IEnumerable<BankInsightRiskMarker> RiskMarkers { get; set; } =
        new List<BankInsightRiskMarker>();

    /// <summary>
    /// Top recurring payments.
    /// </summary>
    [JsonPropertyName("recurring")]
    public required BankInsightRecurring Recurring { get; set; }

    /// <summary>
    /// Individual clients only; null for companies.
    /// </summary>
    [JsonPropertyName("financial_difficulty")]
    public BankInsightFinancialDifficulty? FinancialDifficulty { get; set; }

    /// <summary>
    /// Accounts counted.
    /// </summary>
    [JsonPropertyName("accounts")]
    public IEnumerable<BankInsightAccount> Accounts { get; set; } = new List<BankInsightAccount>();

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
