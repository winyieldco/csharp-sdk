using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record OnboardingLinkActivityResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Activity event ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Step ID when this event pertains to a specific step.
    /// </summary>
    [JsonPropertyName("step_id")]
    public string? StepId { get; set; }

    /// <summary>
    /// Activity event type.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required OnboardingLinkEventTypeEnum EventType { get; set; }

    /// <summary>
    /// Who triggered this event: `ops`, `partner_user`, `partner_api`, `recipient`, or `system`.
    /// </summary>
    [JsonPropertyName("actor_type")]
    public required OnboardingLinkActorTypeEnum ActorType { get; set; }

    /// <summary>
    /// Display name of the person who performed the action, when applicable.
    /// </summary>
    [JsonPropertyName("actor_name")]
    public string? ActorName { get; set; }

    /// <summary>
    /// Event-specific metadata such as device type or step type.
    /// </summary>
    [JsonPropertyName("details")]
    public Dictionary<string, object?>? Details { get; set; }

    /// <summary>
    /// When this activity occurred.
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
