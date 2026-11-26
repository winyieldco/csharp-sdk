using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightBalance : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// First day every summed account covers; null when there is none.
    /// </summary>
    [JsonPropertyName("start")]
    public DateOnly? Start { get; set; }

    /// <summary>
    /// Last day; before the period end when a bank stopped sharing.
    /// </summary>
    [JsonPropertyName("end")]
    public DateOnly? End { get; set; }

    /// <summary>
    /// Average daily total balance of current and savings accounts.
    /// </summary>
    [JsonPropertyName("average")]
    public string? Average { get; set; }

    /// <summary>
    /// Lowest day.
    /// </summary>
    [JsonPropertyName("lowest")]
    public BankInsightLowestBalance? Lowest { get; set; }

    /// <summary>
    /// Negative days in the 30 days up to the end.
    /// </summary>
    [JsonPropertyName("negative_days_30")]
    public required BankInsightDayCount NegativeDays30 { get; set; }

    /// <summary>
    /// Negative days from start to end.
    /// </summary>
    [JsonPropertyName("negative_days_period")]
    public required BankInsightDayCount NegativeDaysPeriod { get; set; }

    /// <summary>
    /// Current or savings accounts left out: no dated balance read.
    /// </summary>
    [JsonPropertyName("accounts_without_balance")]
    public IEnumerable<string> AccountsWithoutBalance { get; set; } = new List<string>();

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
