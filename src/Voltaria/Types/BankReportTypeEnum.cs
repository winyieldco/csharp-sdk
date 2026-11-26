using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankReportTypeEnum.BankReportTypeEnumSerializer))]
[Serializable]
public readonly record struct BankReportTypeEnum : IStringEnum
{
    public static readonly BankReportTypeEnum AssetReport = new(Values.AssetReport);

    public BankReportTypeEnum(string value)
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
    public static BankReportTypeEnum FromCustom(string value)
    {
        return new BankReportTypeEnum(value);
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

    public static bool operator ==(BankReportTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankReportTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankReportTypeEnum value) => value.Value;

    public static explicit operator BankReportTypeEnum(string value) => new(value);

    internal class BankReportTypeEnumSerializer : JsonConverter<BankReportTypeEnum>
    {
        public override BankReportTypeEnum Read(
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
            return new BankReportTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankReportTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankReportTypeEnum ReadAsPropertyName(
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
            return new BankReportTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankReportTypeEnum value,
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
        public const string AssetReport = "asset_report";
    }
}
