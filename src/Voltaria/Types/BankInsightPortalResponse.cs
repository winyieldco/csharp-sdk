using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

/// <summary>
/// Bank insights as the partner sees them.
/// </summary>
[Serializable]
public record BankInsightPortalResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Client id.
    /// </summary>
    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// When the insights were last calculated.
    /// </summary>
    [JsonPropertyName("calculated_at")]
    public required DateTime CalculatedAt { get; set; }

    /// <summary>
    /// Whether any connection still shares data.
    /// </summary>
    [JsonPropertyName("sharing")]
    public required bool Sharing { get; set; }

    /// <summary>
    /// Date the figures are as of: the last sync when nothing shares.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required DateOnly AsOf { get; set; }

    /// <summary>
    /// Date of the earliest transaction.
    /// </summary>
    [JsonPropertyName("history_start")]
    public required DateOnly HistoryStart { get; set; }

    /// <summary>
    /// Days of history up to the calculation.
    /// </summary>
    [JsonPropertyName("history_days")]
    public required int HistoryDays { get; set; }

    /// <summary>
    /// Date from which there is enough history.
    /// </summary>
    [JsonPropertyName("insights_start")]
    public required DateOnly InsightsStart { get; set; }

    /// <summary>
    /// False until there are 30 days of history.
    /// </summary>
    [JsonPropertyName("ready")]
    public required bool Ready { get; set; }

    /// <summary>
    /// First day of the period.
    /// </summary>
    [JsonPropertyName("period_start")]
    public required DateOnly PeriodStart { get; set; }

    /// <summary>
    /// Last day of the period.
    /// </summary>
    [JsonPropertyName("period_end")]
    public required DateOnly PeriodEnd { get; set; }

    /// <summary>
    /// Currency of every amount.
    /// </summary>
    [JsonPropertyName("currency")]
    public required CurrencyEnum Currency { get; set; }

    /// <summary>
    /// Date of the exchange rates used; null when nothing was converted.
    /// </summary>
    [JsonPropertyName("fx_rate_date")]
    public DateOnly? FxRateDate { get; set; }

    /// <summary>
    /// Rate used per converted currency.
    /// </summary>
    [JsonPropertyName("fx_rates")]
    public Dictionary<string, string> FxRates { get; set; } = new Dictionary<string, string>();

    /// <summary>
    /// Currencies left out of the figures: no exchange rate.
    /// </summary>
    [JsonPropertyName("unconverted_currencies")]
    public IEnumerable<string> UnconvertedCurrencies { get; set; } = new List<string>();

    /// <summary>
    /// The insights; null until ready.
    /// </summary>
    [JsonPropertyName("figures")]
    public BankInsightFigures? Figures { get; set; }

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
