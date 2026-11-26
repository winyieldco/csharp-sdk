using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankInsightConditionEnum.BankInsightConditionEnumSerializer))]
[Serializable]
public readonly record struct BankInsightConditionEnum : IStringEnum
{
    public static readonly BankInsightConditionEnum ReturnedDirectDebit = new(
        Values.ReturnedDirectDebit
    );

    public static readonly BankInsightConditionEnum DebtCollection = new(Values.DebtCollection);

    public static readonly BankInsightConditionEnum NegativeBalance = new(Values.NegativeBalance);

    public BankInsightConditionEnum(string value)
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
    public static BankInsightConditionEnum FromCustom(string value)
    {
        return new BankInsightConditionEnum(value);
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

    public static bool operator ==(BankInsightConditionEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankInsightConditionEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankInsightConditionEnum value) => value.Value;

    public static explicit operator BankInsightConditionEnum(string value) => new(value);

    internal class BankInsightConditionEnumSerializer : JsonConverter<BankInsightConditionEnum>
    {
        public override BankInsightConditionEnum Read(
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
            return new BankInsightConditionEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankInsightConditionEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankInsightConditionEnum ReadAsPropertyName(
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
            return new BankInsightConditionEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankInsightConditionEnum value,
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
        public const string ReturnedDirectDebit = "returned_direct_debit";

        public const string DebtCollection = "debt_collection";

        public const string NegativeBalance = "negative_balance";
    }
}
