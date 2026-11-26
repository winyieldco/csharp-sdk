using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightOutgoings : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Fixed plus flexible costs per month.
    /// </summary>
    [JsonPropertyName("average_monthly")]
    public required string AverageMonthly { get; set; }

    /// <summary>
    /// Rent or mortgage, utilities, tax, insurance, loan and card payments.
    /// </summary>
    [JsonPropertyName("fixed")]
    public required BankInsightCosts Fixed { get; set; }

    /// <summary>
    /// All other money out.
    /// </summary>
    [JsonPropertyName("flexible")]
    public required BankInsightCosts Flexible { get; set; }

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
