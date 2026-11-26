using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightDebt : IJsonOnDeserialized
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
    /// Sum of the lenders' monthly payments.
    /// </summary>
    [JsonPropertyName("total_monthly")]
    public required string TotalMonthly { get; set; }

    /// <summary>
    /// Lenders paid.
    /// </summary>
    [JsonPropertyName("lender_count")]
    public required int LenderCount { get; set; }

    /// <summary>
    /// Largest first.
    /// </summary>
    [JsonPropertyName("lenders")]
    public IEnumerable<BankInsightLender> Lenders { get; set; } = new List<BankInsightLender>();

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
