using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(OnboardingLinkStepActionEnum.OnboardingLinkStepActionEnumSerializer))]
[Serializable]
public readonly record struct OnboardingLinkStepActionEnum : IStringEnum
{
    public static readonly OnboardingLinkStepActionEnum VerifyId = new(Values.VerifyId);

    public static readonly OnboardingLinkStepActionEnum ConnectBank = new(Values.ConnectBank);

    public static readonly OnboardingLinkStepActionEnum ReconnectBank = new(Values.ReconnectBank);

    public OnboardingLinkStepActionEnum(string value)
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
    public static OnboardingLinkStepActionEnum FromCustom(string value)
    {
        return new OnboardingLinkStepActionEnum(value);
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

    public static bool operator ==(OnboardingLinkStepActionEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnboardingLinkStepActionEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnboardingLinkStepActionEnum value) => value.Value;

    public static explicit operator OnboardingLinkStepActionEnum(string value) => new(value);

    internal class OnboardingLinkStepActionEnumSerializer
        : JsonConverter<OnboardingLinkStepActionEnum>
    {
        public override OnboardingLinkStepActionEnum Read(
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
            return new OnboardingLinkStepActionEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnboardingLinkStepActionEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnboardingLinkStepActionEnum ReadAsPropertyName(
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
            return new OnboardingLinkStepActionEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnboardingLinkStepActionEnum value,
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
        public const string VerifyId = "verify_id";

        public const string ConnectBank = "connect_bank";

        public const string ReconnectBank = "reconnect_bank";
    }
}
