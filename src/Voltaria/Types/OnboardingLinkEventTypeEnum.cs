using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(OnboardingLinkEventTypeEnum.OnboardingLinkEventTypeEnumSerializer))]
[Serializable]
public readonly record struct OnboardingLinkEventTypeEnum : IStringEnum
{
    public static readonly OnboardingLinkEventTypeEnum Created = new(Values.Created);

    public static readonly OnboardingLinkEventTypeEnum EmailSent = new(Values.EmailSent);

    public static readonly OnboardingLinkEventTypeEnum ReminderSent = new(Values.ReminderSent);

    public static readonly OnboardingLinkEventTypeEnum FirstOpened = new(Values.FirstOpened);

    public static readonly OnboardingLinkEventTypeEnum StepStarted = new(Values.StepStarted);

    public static readonly OnboardingLinkEventTypeEnum StepCompleted = new(Values.StepCompleted);

    public static readonly OnboardingLinkEventTypeEnum IdDeclined = new(Values.IdDeclined);

    public static readonly OnboardingLinkEventTypeEnum Completed = new(Values.Completed);

    public static readonly OnboardingLinkEventTypeEnum Cancelled = new(Values.Cancelled);

    public static readonly OnboardingLinkEventTypeEnum Expired = new(Values.Expired);

    public OnboardingLinkEventTypeEnum(string value)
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
    public static OnboardingLinkEventTypeEnum FromCustom(string value)
    {
        return new OnboardingLinkEventTypeEnum(value);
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

    public static bool operator ==(OnboardingLinkEventTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnboardingLinkEventTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnboardingLinkEventTypeEnum value) => value.Value;

    public static explicit operator OnboardingLinkEventTypeEnum(string value) => new(value);

    internal class OnboardingLinkEventTypeEnumSerializer
        : JsonConverter<OnboardingLinkEventTypeEnum>
    {
        public override OnboardingLinkEventTypeEnum Read(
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
            return new OnboardingLinkEventTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnboardingLinkEventTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnboardingLinkEventTypeEnum ReadAsPropertyName(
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
            return new OnboardingLinkEventTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnboardingLinkEventTypeEnum value,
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
        public const string Created = "created";

        public const string EmailSent = "email_sent";

        public const string ReminderSent = "reminder_sent";

        public const string FirstOpened = "first_opened";

        public const string StepStarted = "step_started";

        public const string StepCompleted = "step_completed";

        public const string IdDeclined = "id_declined";

        public const string Completed = "completed";

        public const string Cancelled = "cancelled";

        public const string Expired = "expired";
    }
}
