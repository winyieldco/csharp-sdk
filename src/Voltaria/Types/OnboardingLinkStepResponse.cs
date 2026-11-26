using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record OnboardingLinkStepResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Step ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Kind of step: `id_verification` or `open_banking`.
    /// </summary>
    [JsonPropertyName("step_type")]
    public required OnboardingLinkStepTypeEnum StepType { get; set; }

    /// <summary>
    /// Specific action for the step: `verify_id`, `connect_bank`, or `reconnect_bank`.
    /// </summary>
    [JsonPropertyName("action")]
    public required OnboardingLinkStepActionEnum Action { get; set; }

    /// <summary>
    /// Current step state: `pending`, `in_progress`, `completed`, or `declined`.
    /// </summary>
    [JsonPropertyName("status")]
    public required OnboardingLinkStepStatusEnum Status { get; set; }

    /// <summary>
    /// True when an open_banking step reconnects an existing bank.
    /// </summary>
    [JsonPropertyName("is_reconnect")]
    public bool? IsReconnect { get; set; }

    /// <summary>
    /// When the person first started this step.
    /// </summary>
    [JsonPropertyName("started_at")]
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// When this step finished.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// When an ID verification step was declined.
    /// </summary>
    [JsonPropertyName("declined_at")]
    public DateTime? DeclinedAt { get; set; }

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
