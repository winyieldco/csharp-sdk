using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record BankConnectionAccountResponseBase : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Account id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Account name as the bank shows it.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The bank's formal name for the account.
    /// </summary>
    [JsonPropertyName("official_name")]
    public string? OfficialName { get; set; }

    /// <summary>
    /// Last characters of the account number; not always the last four digits.
    /// </summary>
    [JsonPropertyName("mask")]
    public string? Mask { get; set; }

    /// <summary>
    /// Account type, such as depository or credit.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// Account subtype, such as checking or savings.
    /// </summary>
    [JsonPropertyName("subtype")]
    public string? Subtype { get; set; }

    /// <summary>
    /// ISO currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Posted balance as last reported by the bank; pending transactions are not included.
    /// </summary>
    [JsonPropertyName("current_balance")]
    public string? CurrentBalance { get; set; }

    /// <summary>
    /// Amount available to spend.
    /// </summary>
    [JsonPropertyName("available_balance")]
    public string? AvailableBalance { get; set; }

    /// <summary>
    /// When the balance was last read at the bank.
    /// </summary>
    [JsonPropertyName("balance_updated_at")]
    public DateTime? BalanceUpdatedAt { get; set; }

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
