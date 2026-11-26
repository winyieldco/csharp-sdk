using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(OnboardingLinkStateFilterEnum.OnboardingLinkStateFilterEnumSerializer))]
[Serializable]
public readonly record struct OnboardingLinkStateFilterEnum : IStringEnum
{
    public static readonly OnboardingLinkStateFilterEnum Open = new(Values.Open);

    public static readonly OnboardingLinkStateFilterEnum Completed = new(Values.Completed);

    public static readonly OnboardingLinkStateFilterEnum Expired = new(Values.Expired);

    public static readonly OnboardingLinkStateFilterEnum Cancelled = new(Values.Cancelled);

    public OnboardingLinkStateFilterEnum(string value)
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
    public static OnboardingLinkStateFilterEnum FromCustom(string value)
    {
        return new OnboardingLinkStateFilterEnum(value);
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

    public static bool operator ==(OnboardingLinkStateFilterEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnboardingLinkStateFilterEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnboardingLinkStateFilterEnum value) => value.Value;

    public static explicit operator OnboardingLinkStateFilterEnum(string value) => new(value);

    internal class OnboardingLinkStateFilterEnumSerializer
        : JsonConverter<OnboardingLinkStateFilterEnum>
    {
        public override OnboardingLinkStateFilterEnum Read(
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
            return new OnboardingLinkStateFilterEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnboardingLinkStateFilterEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnboardingLinkStateFilterEnum ReadAsPropertyName(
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
            return new OnboardingLinkStateFilterEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnboardingLinkStateFilterEnum value,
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
        public const string Open = "open";

        public const string Completed = "completed";

        public const string Expired = "expired";

        public const string Cancelled = "cancelled";
    }
}
