using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankConnectionFeatureEnum.BankConnectionFeatureEnumSerializer))]
[Serializable]
public readonly record struct BankConnectionFeatureEnum : IStringEnum
{
    public static readonly BankConnectionFeatureEnum Transactions = new(Values.Transactions);

    public static readonly BankConnectionFeatureEnum Balance = new(Values.Balance);

    public static readonly BankConnectionFeatureEnum Assets = new(Values.Assets);

    public BankConnectionFeatureEnum(string value)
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
    public static BankConnectionFeatureEnum FromCustom(string value)
    {
        return new BankConnectionFeatureEnum(value);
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

    public static bool operator ==(BankConnectionFeatureEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankConnectionFeatureEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankConnectionFeatureEnum value) => value.Value;

    public static explicit operator BankConnectionFeatureEnum(string value) => new(value);

    internal class BankConnectionFeatureEnumSerializer : JsonConverter<BankConnectionFeatureEnum>
    {
        public override BankConnectionFeatureEnum Read(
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
            return new BankConnectionFeatureEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankConnectionFeatureEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankConnectionFeatureEnum ReadAsPropertyName(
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
            return new BankConnectionFeatureEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankConnectionFeatureEnum value,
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
        public const string Transactions = "transactions";

        public const string Balance = "balance";

        public const string Assets = "assets";
    }
}
