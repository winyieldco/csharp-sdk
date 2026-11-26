using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightMoneyIn : IJsonOnDeserialized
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
    /// Total in the period.
    /// </summary>
    [JsonPropertyName("total")]
    public required string Total { get; set; }

    /// <summary>
    /// Total divided by the months of the period.
    /// </summary>
    [JsonPropertyName("average_monthly")]
    public required string AverageMonthly { get; set; }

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
