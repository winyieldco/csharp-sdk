using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankInsightMarkerEnum.BankInsightMarkerEnumSerializer))]
[Serializable]
public readonly record struct BankInsightMarkerEnum : IStringEnum
{
    public static readonly BankInsightMarkerEnum Gambling = new(Values.Gambling);

    public static readonly BankInsightMarkerEnum PaydayLoans = new(Values.PaydayLoans);

    public static readonly BankInsightMarkerEnum ReturnedDirectDebits = new(
        Values.ReturnedDirectDebits
    );

    public static readonly BankInsightMarkerEnum BankCharges = new(Values.BankCharges);

    public static readonly BankInsightMarkerEnum CashWithdrawals = new(Values.CashWithdrawals);

    public static readonly BankInsightMarkerEnum DebtCollection = new(Values.DebtCollection);

    public BankInsightMarkerEnum(string value)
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
    public static BankInsightMarkerEnum FromCustom(string value)
    {
        return new BankInsightMarkerEnum(value);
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

    public static bool operator ==(BankInsightMarkerEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankInsightMarkerEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankInsightMarkerEnum value) => value.Value;

    public static explicit operator BankInsightMarkerEnum(string value) => new(value);

    internal class BankInsightMarkerEnumSerializer : JsonConverter<BankInsightMarkerEnum>
    {
        public override BankInsightMarkerEnum Read(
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
            return new BankInsightMarkerEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankInsightMarkerEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankInsightMarkerEnum ReadAsPropertyName(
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
            return new BankInsightMarkerEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankInsightMarkerEnum value,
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
        public const string Gambling = "gambling";

        public const string PaydayLoans = "payday_loans";

        public const string ReturnedDirectDebits = "returned_direct_debits";

        public const string BankCharges = "bank_charges";

        public const string CashWithdrawals = "cash_withdrawals";

        public const string DebtCollection = "debt_collection";
    }
}
