using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Voltaria.Core;

namespace Voltaria;

[JsonConverter(typeof(BankConnectionLinkTypeEnum.BankConnectionLinkTypeEnumSerializer))]
[Serializable]
public readonly record struct BankConnectionLinkTypeEnum : IStringEnum
{
    public static readonly BankConnectionLinkTypeEnum New = new(Values.New);

    public static readonly BankConnectionLinkTypeEnum Update = new(Values.Update);

    public BankConnectionLinkTypeEnum(string value)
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
    public static BankConnectionLinkTypeEnum FromCustom(string value)
    {
        return new BankConnectionLinkTypeEnum(value);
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

    public static bool operator ==(BankConnectionLinkTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BankConnectionLinkTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BankConnectionLinkTypeEnum value) => value.Value;

    public static explicit operator BankConnectionLinkTypeEnum(string value) => new(value);

    internal class BankConnectionLinkTypeEnumSerializer : JsonConverter<BankConnectionLinkTypeEnum>
    {
        public override BankConnectionLinkTypeEnum Read(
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
            return new BankConnectionLinkTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BankConnectionLinkTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BankConnectionLinkTypeEnum ReadAsPropertyName(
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
            return new BankConnectionLinkTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BankConnectionLinkTypeEnum value,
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
        public const string New = "new";

        public const string Update = "update";
    }
}
