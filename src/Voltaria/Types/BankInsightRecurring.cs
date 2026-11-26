using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightRecurring : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Up to 5 income sources, largest typical amount first.
    /// </summary>
    [JsonPropertyName("incoming")]
    public IEnumerable<BankInsightRecurringPayment> Incoming { get; set; } =
        new List<BankInsightRecurringPayment>();

    /// <summary>
    /// Up to 5 recurring payments out, largest typical amount first.
    /// </summary>
    [JsonPropertyName("outgoing")]
    public IEnumerable<BankInsightRecurringPayment> Outgoing { get; set; } =
        new List<BankInsightRecurringPayment>();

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
