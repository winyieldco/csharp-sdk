using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightCondition : IJsonOnDeserialized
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
    /// Condition checked.
    /// </summary>
    [JsonPropertyName("condition")]
    public required BankInsightConditionEnum Condition { get; set; }

    /// <summary>
    /// Whether it holds.
    /// </summary>
    [JsonPropertyName("met")]
    public required bool Met { get; set; }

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
