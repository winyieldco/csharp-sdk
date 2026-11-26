using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record OnboardingLinkCreateResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Onboarding link ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// ID of the client this link belongs to.
    /// </summary>
    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// Whether the person is a `contact` or `client_user`.
    /// </summary>
    [JsonPropertyName("person_type")]
    public required OnboardingLinkPersonTypeEnum PersonType { get; set; }

    /// <summary>
    /// ID of the contact or client portal user.
    /// </summary>
    [JsonPropertyName("person_id")]
    public required string PersonId { get; set; }

    /// <summary>
    /// Full name of the person.
    /// </summary>
    [JsonPropertyName("person_name")]
    public required string PersonName { get; set; }

    /// <summary>
    /// First name of the person.
    /// </summary>
    [JsonPropertyName("person_first_name")]
    public required string PersonFirstName { get; set; }

    /// <summary>
    /// Last name of the person.
    /// </summary>
    [JsonPropertyName("person_last_name")]
    public string? PersonLastName { get; set; }

    /// <summary>
    /// Email address of the person.
    /// </summary>
    [JsonPropertyName("person_email")]
    public string? PersonEmail { get; set; }

    /// <summary>
    /// Phone number of the person.
    /// </summary>
    [JsonPropertyName("person_phone")]
    public string? PersonPhone { get; set; }

    /// <summary>
    /// Current link state: `sent`, `in_progress`, `completed`, `cancelled`, or `expired`.
    /// </summary>
    [JsonPropertyName("status")]
    public required OnboardingLinkStatusEnum Status { get; set; }

    /// <summary>
    /// How the link was shared: `email` or `copy_link`.
    /// </summary>
    [JsonPropertyName("share_method")]
    public required OnboardingLinkShareMethodEnum ShareMethod { get; set; }

    /// <summary>
    /// Language (BCP 47 locale) selected for the email and link page.
    /// </summary>
    [JsonPropertyName("language")]
    public required string Language { get; set; }

    /// <summary>
    /// Where the link was created: `console`, `partner_portal`, or `partner_api`.
    /// </summary>
    [JsonPropertyName("created_via")]
    public required OnboardingLinkSourceEnum CreatedVia { get; set; }

    /// <summary>
    /// Display name of the user who created the link, when available.
    /// </summary>
    [JsonPropertyName("created_by_name")]
    public string? CreatedByName { get; set; }

    /// <summary>
    /// When the link was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the link expires (30 days from creation).
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTime ExpiresAt { get; set; }

    /// <summary>
    /// When the person first opened the link.
    /// </summary>
    [JsonPropertyName("first_opened_at")]
    public DateTime? FirstOpenedAt { get; set; }

    /// <summary>
    /// When all steps on the link completed.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// When the link was marked expired.
    /// </summary>
    [JsonPropertyName("expired_at")]
    public DateTime? ExpiredAt { get; set; }

    /// <summary>
    /// When the link was cancelled or replaced.
    /// </summary>
    [JsonPropertyName("cancelled_at")]
    public DateTime? CancelledAt { get; set; }

    /// <summary>
    /// Why a cancelled link was cancelled (`manual` or `replaced`).
    /// </summary>
    [JsonPropertyName("cancel_reason")]
    public OnboardingLinkCancelReasonEnum? CancelReason { get; set; }

    /// <summary>
    /// Number of reminder emails sent for this link.
    /// </summary>
    [JsonPropertyName("reminders_sent_count")]
    public int? RemindersSentCount { get; set; }

    /// <summary>
    /// When the most recent reminder email was sent.
    /// </summary>
    [JsonPropertyName("last_reminded_at")]
    public DateTime? LastRemindedAt { get; set; }

    /// <summary>
    /// Steps included on this link with their current states.
    /// </summary>
    [JsonPropertyName("steps")]
    public IEnumerable<OnboardingLinkStepResponse>? Steps { get; set; }

    /// <summary>
    /// Most recent activity entry on this link.
    /// </summary>
    [JsonPropertyName("latest_activity")]
    public OnboardingLinkActivityResponse? LatestActivity { get; set; }

    /// <summary>
    /// Full no-login link address on the partner's client portal.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>
    /// Optional personal note included when the link was emailed.
    /// </summary>
    [JsonPropertyName("personal_note")]
    public string? PersonalNote { get; set; }

    /// <summary>
    /// Earlier open link for this person replaced by this link, if any.
    /// </summary>
    [JsonPropertyName("replaces_link_id")]
    public string? ReplacesLinkId { get; set; }

    /// <summary>
    /// Activity history for this link, newest first.
    /// </summary>
    [JsonPropertyName("activities")]
    public IEnumerable<OnboardingLinkActivityResponse>? Activities { get; set; }

    /// <summary>
    /// ID of an earlier open link for the same person that was cancelled when this link was created, or null when none existed.
    /// </summary>
    [JsonPropertyName("cancelled_link_id")]
    public string? CancelledLinkId { get; set; }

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
