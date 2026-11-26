using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(OnboardingLinkActorTypeEnum.OnboardingLinkActorTypeEnumSerializer))]
[Serializable]
public readonly record struct OnboardingLinkActorTypeEnum : IStringEnum
{
    public static readonly OnboardingLinkActorTypeEnum Ops = new(Values.Ops);

    public static readonly OnboardingLinkActorTypeEnum PartnerUser = new(Values.PartnerUser);

    public static readonly OnboardingLinkActorTypeEnum PartnerApi = new(Values.PartnerApi);

    public static readonly OnboardingLinkActorTypeEnum Recipient = new(Values.Recipient);

    public static readonly OnboardingLinkActorTypeEnum System = new(Values.System);

    public OnboardingLinkActorTypeEnum(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static OnboardingLinkActorTypeEnum FromCustom(string value)
    {
        return new OnboardingLinkActorTypeEnum(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(OnboardingLinkActorTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnboardingLinkActorTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnboardingLinkActorTypeEnum value) => value.Value;

    public static explicit operator OnboardingLinkActorTypeEnum(string value) => new(value);

    internal class OnboardingLinkActorTypeEnumSerializer
        : JsonConverter<OnboardingLinkActorTypeEnum>
    {
        public override OnboardingLinkActorTypeEnum Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new OnboardingLinkActorTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnboardingLinkActorTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnboardingLinkActorTypeEnum ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new OnboardingLinkActorTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnboardingLinkActorTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Ops = "ops";

        public const string PartnerUser = "partner_user";

        public const string PartnerApi = "partner_api";

        public const string Recipient = "recipient";

        public const string System = "system";
    }
}
