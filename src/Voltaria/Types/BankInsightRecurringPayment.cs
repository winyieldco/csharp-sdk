using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightRecurringPayment : IJsonOnDeserialized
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
    /// Payer or payee, as the bank names it.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// How often it comes.
    /// </summary>
    [JsonPropertyName("frequency")]
    public required BankInsightFrequencyEnum Frequency { get; set; }

    /// <summary>
    /// Median amount, positive.
    /// </summary>
    [JsonPropertyName("typical_amount")]
    public required string TypicalAmount { get; set; }

    /// <summary>
    /// Date of the latest one.
    /// </summary>
    [JsonPropertyName("last_date")]
    public required DateOnly LastDate { get; set; }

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
