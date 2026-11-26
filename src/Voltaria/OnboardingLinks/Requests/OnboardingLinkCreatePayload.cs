using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[Serializable]
public record OnboardingLinkCreatePayload
{
    [JsonIgnore]
    public required string ClientId { get; set; }

    /// <summary>
    /// Whether `person_id` refers to a `contact` or a `client_user`. Required when `person_id` is given.
    /// </summary>
    [JsonPropertyName("person_type")]
    public OnboardingLinkPersonTypeEnum? PersonType { get; set; }

    /// <summary>
    /// ID of an existing contact or client portal user of this client. Mutually exclusive with `new_person`.
    /// </summary>
    [JsonPropertyName("person_id")]
    public string? PersonId { get; set; }

    /// <summary>
    /// Details of a new person to save as a contact of the client. Mutually exclusive with `person_id`.
    /// </summary>
    [JsonPropertyName("new_person")]
    public OnboardingLinkNewPersonPayload? NewPerson { get; set; }

    /// <summary>
    /// One or more steps to include on the link: `id_verification` and/or `open_banking`.
    /// </summary>
    [JsonPropertyName("steps")]
    public IEnumerable<OnboardingLinkStepTypeEnum> Steps { get; set; } =
        new List<OnboardingLinkStepTypeEnum>();

    /// <summary>
    /// How the link is shared: `email` or `copy_link`.
    /// </summary>
    [JsonPropertyName("share_method")]
    public OnboardingLinkShareMethodEnum? ShareMethod { get; set; }

    /// <summary>
    /// Language code (BCP 47 locale) from the partner's configured client portal languages. Defaults to the partner's default language when omitted.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Optional personal note shown at the top of the email.
    /// </summary>
    [JsonPropertyName("personal_note")]
    public string? PersonalNote { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
