using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightMonth : IJsonOnDeserialized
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
    /// Calendar month.
    /// </summary>
    [JsonPropertyName("month")]
    public required string Month { get; set; }

    /// <summary>
    /// First day counted.
    /// </summary>
    [JsonPropertyName("start")]
    public required DateOnly Start { get; set; }

    /// <summary>
    /// Last day counted.
    /// </summary>
    [JsonPropertyName("end")]
    public required DateOnly End { get; set; }

    /// <summary>
    /// True when the period covers only part of the month.
    /// </summary>
    [JsonPropertyName("partial")]
    public required bool Partial { get; set; }

    /// <summary>
    /// Income.
    /// </summary>
    [JsonPropertyName("income")]
    public required string Income { get; set; }

    /// <summary>
    /// Fixed costs.
    /// </summary>
    [JsonPropertyName("fixed")]
    public required string Fixed { get; set; }

    /// <summary>
    /// Flexible costs.
    /// </summary>
    [JsonPropertyName("flexible")]
    public required string Flexible { get; set; }

    /// <summary>
    /// Income minus fixed and flexible costs.
    /// </summary>
    [JsonPropertyName("affordability")]
    public required string Affordability { get; set; }

    /// <summary>
    /// Lowest total balance; null outside the balance window.
    /// </summary>
    [JsonPropertyName("lowest_balance")]
    public BankInsightLowestBalance? LowestBalance { get; set; }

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
