using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankInsightFrequencyEnum.BankInsightFrequencyEnumSerializer))]
[Serializable]
public readonly record struct BankInsightFrequencyEnum : IStringEnum
{
    public static readonly BankInsightFrequencyEnum Weekly = new(Values.Weekly);

    public static readonly BankInsightFrequencyEnum FourWeekly = new(Values.FourWeekly);

    public static readonly BankInsightFrequencyEnum Monthly = new(Values.Monthly);

    public static readonly BankInsightFrequencyEnum Irregular = new(Values.Irregular);

    public BankInsightFrequencyEnum(string value)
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
    public static BankInsightFrequencyEnum FromCustom(string value)
    {
        return new BankInsightFrequencyEnum(value);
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

    public static bool operator ==(BankInsightFrequencyEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankInsightFrequencyEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankInsightFrequencyEnum value) => value.Value;

    public static explicit operator BankInsightFrequencyEnum(string value) => new(value);

    internal class BankInsightFrequencyEnumSerializer : JsonConverter<BankInsightFrequencyEnum>
    {
        public override BankInsightFrequencyEnum Read(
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
            return new BankInsightFrequencyEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankInsightFrequencyEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankInsightFrequencyEnum ReadAsPropertyName(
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
            return new BankInsightFrequencyEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankInsightFrequencyEnum value,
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
        public const string Weekly = "weekly";

        public const string FourWeekly = "four_weekly";

        public const string Monthly = "monthly";

        public const string Irregular = "irregular";
    }
}
