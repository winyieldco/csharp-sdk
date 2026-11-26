using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(OnboardingLinkStepTypeEnum.OnboardingLinkStepTypeEnumSerializer))]
[Serializable]
public readonly record struct OnboardingLinkStepTypeEnum : IStringEnum
{
    public static readonly OnboardingLinkStepTypeEnum IdVerification = new(Values.IdVerification);

    public static readonly OnboardingLinkStepTypeEnum OpenBanking = new(Values.OpenBanking);

    public OnboardingLinkStepTypeEnum(string value)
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
    public static OnboardingLinkStepTypeEnum FromCustom(string value)
    {
        return new OnboardingLinkStepTypeEnum(value);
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

    public static bool operator ==(OnboardingLinkStepTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnboardingLinkStepTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnboardingLinkStepTypeEnum value) => value.Value;

    public static explicit operator OnboardingLinkStepTypeEnum(string value) => new(value);

    internal class OnboardingLinkStepTypeEnumSerializer : JsonConverter<OnboardingLinkStepTypeEnum>
    {
        public override OnboardingLinkStepTypeEnum Read(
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
            return new OnboardingLinkStepTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnboardingLinkStepTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnboardingLinkStepTypeEnum ReadAsPropertyName(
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
            return new OnboardingLinkStepTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnboardingLinkStepTypeEnum value,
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
        public const string IdVerification = "id_verification";

        public const string OpenBanking = "open_banking";
    }
}
