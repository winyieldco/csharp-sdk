using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(OnboardingLinkShareMethodEnum.OnboardingLinkShareMethodEnumSerializer))]
[Serializable]
public readonly record struct OnboardingLinkShareMethodEnum : IStringEnum
{
    public static readonly OnboardingLinkShareMethodEnum Email = new(Values.Email);

    public static readonly OnboardingLinkShareMethodEnum CopyLink = new(Values.CopyLink);

    public OnboardingLinkShareMethodEnum(string value)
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
    public static OnboardingLinkShareMethodEnum FromCustom(string value)
    {
        return new OnboardingLinkShareMethodEnum(value);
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

    public static bool operator ==(OnboardingLinkShareMethodEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnboardingLinkShareMethodEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnboardingLinkShareMethodEnum value) => value.Value;

    public static explicit operator OnboardingLinkShareMethodEnum(string value) => new(value);

    internal class OnboardingLinkShareMethodEnumSerializer
        : JsonConverter<OnboardingLinkShareMethodEnum>
    {
        public override OnboardingLinkShareMethodEnum Read(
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
            return new OnboardingLinkShareMethodEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnboardingLinkShareMethodEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnboardingLinkShareMethodEnum ReadAsPropertyName(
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
            return new OnboardingLinkShareMethodEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnboardingLinkShareMethodEnum value,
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
        public const string Email = "email";

        public const string CopyLink = "copy_link";
    }
}
