using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankInsightAccount : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Account id.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; set; }

    /// <summary>
    /// Bank name.
    /// </summary>
    [JsonPropertyName("institution_name")]
    public string? InstitutionName { get; set; }

    /// <summary>
    /// Account name as the bank shows it.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Last characters of the account number.
    /// </summary>
    [JsonPropertyName("mask")]
    public string? Mask { get; set; }

    /// <summary>
    /// ISO currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Date of its earliest transaction; null with none.
    /// </summary>
    [JsonPropertyName("history_start")]
    public DateOnly? HistoryStart { get; set; }

    /// <summary>
    /// Last day its transactions were synced.
    /// </summary>
    [JsonPropertyName("last_synced")]
    public DateOnly? LastSynced { get; set; }

    /// <summary>
    /// Counted in the balance figures.
    /// </summary>
    [JsonPropertyName("in_balance")]
    public required bool InBalance { get; set; }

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
