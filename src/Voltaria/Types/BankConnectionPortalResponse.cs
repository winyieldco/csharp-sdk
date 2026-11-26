using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

/// <summary>
/// A connection as partners and clients see it.
/// </summary>
[Serializable]
public record BankConnectionPortalResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Connection id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Client who connected the bank.
    /// </summary>
    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// The bank's id at the provider.
    /// </summary>
    [JsonPropertyName("institution_id")]
    public string? InstitutionId { get; set; }

    /// <summary>
    /// Bank name.
    /// </summary>
    [JsonPropertyName("institution_name")]
    public string? InstitutionName { get; set; }

    /// <summary>
    /// Connection state. One of the following: active, login_required, pending_expiration, revoked, removed, unsupported
    /// </summary>
    [JsonPropertyName("status")]
    public required BankConnectionStatusEnum Status { get; set; }

    /// <summary>
    /// Why the connection is not active. One of the following: reauth_required, bank_action_required, no_accounts, consent_expiring, revoked_by_user, gone_at_provider, institution_unsupported
    /// </summary>
    [JsonPropertyName("status_reason")]
    public BankConnectionStatusReasonEnum? StatusReason { get; set; }

    /// <summary>
    /// Data the client agreed to share on this connection.
    /// </summary>
    [JsonPropertyName("features")]
    public IEnumerable<BankConnectionFeatureEnum> Features { get; set; } =
        new List<BankConnectionFeatureEnum>();

    /// <summary>
    /// When the client's consent runs out unless they renew it.
    /// </summary>
    [JsonPropertyName("consent_expires_at")]
    public DateTime? ConsentExpiresAt { get; set; }

    /// <summary>
    /// When the transactions last finished syncing in full; null while the first sync is still getting the history, and always on a connection that does not share transactions.
    /// </summary>
    [JsonPropertyName("last_synced_at")]
    public DateTime? LastSyncedAt { get; set; }

    /// <summary>
    /// When removal at the provider was requested; the connection shares no more data from then on.
    /// </summary>
    [JsonPropertyName("removal_requested_at")]
    public DateTime? RemovalRequestedAt { get; set; }

    /// <summary>
    /// When the connection was removed at the provider.
    /// </summary>
    [JsonPropertyName("removed_at")]
    public DateTime? RemovedAt { get; set; }

    /// <summary>
    /// When the client connected the bank.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// Accounts shared on this connection, with their latest balances.
    /// </summary>
    [JsonPropertyName("accounts")]
    public IEnumerable<BankConnectionAccountResponseBase>? Accounts { get; set; }

    /// <summary>
    /// True when a refresh link can be created for this connection: its status is login_required, pending_expiration or revoked, or it does not share data the partner now collects (missing_features). Never for a removed or unsupported connection, or one whose removal was asked for.
    /// </summary>
    [JsonPropertyName("can_refresh")]
    public bool? CanRefresh { get; set; }

    /// <summary>
    /// Data the partner collects that this connection does not share yet; a refresh asks the client for it.
    /// </summary>
    [JsonPropertyName("missing_features")]
    public IEnumerable<BankConnectionFeatureEnum>? MissingFeatures { get; set; }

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
