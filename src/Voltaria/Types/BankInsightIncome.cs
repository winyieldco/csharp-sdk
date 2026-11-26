using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightIncome : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Key of this figure; its transactions are listed under this key.
    /// </summary>
    [JsonPropertyName("figure")]
    public required string Figure { get; set; }

    /// <summary>
    /// Money in from payers labelled as income or paying in 3 of the last 6 months, in the period.
    /// </summary>
    [JsonPropertyName("total")]
    public required string Total { get; set; }

    /// <summary>
    /// Income divided by the months of the period.
    /// </summary>
    [JsonPropertyName("average_monthly")]
    public required string AverageMonthly { get; set; }

    /// <summary>
    /// Income as a percentage of money in; null with no money in.
    /// </summary>
    [JsonPropertyName("share_of_money_in")]
    public string? ShareOfMoneyIn { get; set; }

    /// <summary>
    /// True when income is below 50% of money in.
    /// </summary>
    [JsonPropertyName("low_coverage")]
    public bool? LowCoverage { get; set; }

    /// <summary>
    /// Payers of income in 3 of the last 6 months, largest first.
    /// </summary>
    [JsonPropertyName("sources")]
    public IEnumerable<BankInsightIncomeSource> Sources { get; set; } =
        new List<BankInsightIncomeSource>();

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
