using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightFinancialDifficulty : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// True when any condition is met.
    /// </summary>
    [JsonPropertyName("raised")]
    public required bool Raised { get; set; }

    /// <summary>
    /// All three conditions.
    /// </summary>
    [JsonPropertyName("conditions")]
    public IEnumerable<BankInsightCondition> Conditions { get; set; } =
        new List<BankInsightCondition>();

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
