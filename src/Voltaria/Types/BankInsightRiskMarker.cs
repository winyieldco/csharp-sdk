using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightRiskMarker : IJsonOnDeserialized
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
    /// Risk marker.
    /// </summary>
    [JsonPropertyName("marker")]
    public required BankInsightMarkerEnum Marker { get; set; }

    /// <summary>
    /// Transactions.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; set; }

    /// <summary>
    /// Their total, as a positive amount.
    /// </summary>
    [JsonPropertyName("amount")]
    public required string Amount { get; set; }

    /// <summary>
    /// Amount as a percentage of income; null with no income.
    /// </summary>
    [JsonPropertyName("income_share")]
    public string? IncomeShare { get; set; }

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
