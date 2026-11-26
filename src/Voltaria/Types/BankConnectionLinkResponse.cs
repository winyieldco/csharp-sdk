using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

/// <summary>
/// A link that starts a new bank connection or refreshes an existing one.
/// </summary>
[Serializable]
public record BankConnectionLinkResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Link id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Client the link is for.
    /// </summary>
    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// new starts a new connection, update refreshes connection_id. One of the following: new, update
    /// </summary>
    [JsonPropertyName("link_type")]
    public required BankConnectionLinkTypeEnum LinkType { get; set; }

    /// <summary>
    /// pending until the client finishes or leaves the flow, or the link expires. While the link is valid, exited and expired can still turn completed when the client comes back and connects. One of the following: pending, completed, exited, expired
    /// </summary>
    [JsonPropertyName("status")]
    public required BankConnectionLinkStatusEnum Status { get; set; }

    /// <summary>
    /// Page that runs the bank connection flow; open it in a new tab or window, never in an iframe. Only while the link is pending.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// For an update link, the connection it refreshes.
    /// </summary>
    [JsonPropertyName("connection_id")]
    public string? ConnectionId { get; set; }

    /// <summary>
    /// Set when the client connected the same bank accounts they had already connected: nothing new was kept, and this existing connection stays in use. Refresh it when its can_refresh is true.
    /// </summary>
    [JsonPropertyName("duplicate_connection_id")]
    public string? DuplicateConnectionId { get; set; }

    /// <summary>
    /// Data the client is asked to share.
    /// </summary>
    [JsonPropertyName("features")]
    public IEnumerable<BankConnectionFeatureEnum> Features { get; set; } =
        new List<BankConnectionFeatureEnum>();

    /// <summary>
    /// When the link stops working.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTime ExpiresAt { get; set; }

    /// <summary>
    /// When the client first finished the flow; a later session on the same link does not move it.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// When the link was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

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
