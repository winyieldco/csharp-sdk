using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

/// <summary>
/// A daily balance reading as partners see it.
/// </summary>
[Serializable]
public record BankBalanceSnapshotPortalResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Snapshot id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Account the balance belongs to.
    /// </summary>
    [JsonPropertyName("account_id")]
    public required string AccountId { get; set; }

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
    /// ISO currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// When the balance was read at the bank.
    /// </summary>
    [JsonPropertyName("checked_at")]
    public required DateTime CheckedAt { get; set; }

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
