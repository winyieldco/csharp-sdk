using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightIncomeSource : IJsonOnDeserialized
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
    /// Payer, as the bank names it.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Plaid's detailed category of the latest payment.
    /// </summary>
    [JsonPropertyName("category")]
    public string? Category { get; set; }

    /// <summary>
    /// Total from this payer divided by the months of the period.
    /// </summary>
    [JsonPropertyName("average_monthly")]
    public required string AverageMonthly { get; set; }

    /// <summary>
    /// Date of the latest payment.
    /// </summary>
    [JsonPropertyName("last_received")]
    public required DateOnly LastReceived { get; set; }

    /// <summary>
    /// Months of the period with at least one payment.
    /// </summary>
    [JsonPropertyName("months_received")]
    public required int MonthsReceived { get; set; }

    /// <summary>
    /// Months in the period.
    /// </summary>
    [JsonPropertyName("months_total")]
    public required int MonthsTotal { get; set; }

    /// <summary>
    /// Smallest payment in the period.
    /// </summary>
    [JsonPropertyName("lowest_amount")]
    public string? LowestAmount { get; set; }

    /// <summary>
    /// Largest payment in the period.
    /// </summary>
    [JsonPropertyName("highest_amount")]
    public string? HighestAmount { get; set; }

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
