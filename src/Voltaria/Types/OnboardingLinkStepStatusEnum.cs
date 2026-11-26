using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(OnboardingLinkStepStatusEnum.OnboardingLinkStepStatusEnumSerializer))]
[Serializable]
public readonly record struct OnboardingLinkStepStatusEnum : IStringEnum
{
    public static readonly OnboardingLinkStepStatusEnum Pending = new(Values.Pending);

    public static readonly OnboardingLinkStepStatusEnum InProgress = new(Values.InProgress);

    public static readonly OnboardingLinkStepStatusEnum Completed = new(Values.Completed);

    public static readonly OnboardingLinkStepStatusEnum Declined = new(Values.Declined);

    public OnboardingLinkStepStatusEnum(string value)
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
    public static OnboardingLinkStepStatusEnum FromCustom(string value)
    {
        return new OnboardingLinkStepStatusEnum(value);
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

    public static bool operator ==(OnboardingLinkStepStatusEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnboardingLinkStepStatusEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnboardingLinkStepStatusEnum value) => value.Value;

    public static explicit operator OnboardingLinkStepStatusEnum(string value) => new(value);

    internal class OnboardingLinkStepStatusEnumSerializer
        : JsonConverter<OnboardingLinkStepStatusEnum>
    {
        public override OnboardingLinkStepStatusEnum Read(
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
            return new OnboardingLinkStepStatusEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnboardingLinkStepStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnboardingLinkStepStatusEnum ReadAsPropertyName(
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
            return new OnboardingLinkStepStatusEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnboardingLinkStepStatusEnum value,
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
        public const string Pending = "pending";

        public const string InProgress = "in_progress";

        public const string Completed = "completed";

        public const string Declined = "declined";
    }
}
